"""FastAPI REST API router for LED name tag control."""

from fastapi import APIRouter, HTTPException
from pydantic import BaseModel, Field

from .profiles import list_profiles, load_profile
from .service import DeviceStatus, DisplayMode, LEDNameTagService, Message

router = APIRouter(prefix="/api", tags=["api"])

# Global service instance (initialized by app.py)
_service: LEDNameTagService | None = None


def get_service() -> LEDNameTagService:
    """Get the global service instance."""
    if _service is None:
        raise HTTPException(status_code=503, detail="Service not initialized")
    return _service


def set_service(service: LEDNameTagService) -> None:
    """Set the global service instance."""
    global _service
    _service = service


class SendMessageRequest(BaseModel):
    """Request to send a message."""

    text: str = ""
    slot: int = Field(default=0, ge=0, le=7)
    mode: DisplayMode = DisplayMode.SCROLL_LEFT
    speed: int = Field(default=4, ge=1, le=8)
    brightness: int = Field(default=3, ge=0, le=3)


class SendMessageResponse(BaseModel):
    """Response after sending a message."""

    success: bool
    message: str


class ProfileInfo(BaseModel):
    """Profile summary info."""

    name: str
    device_name: str
    width: int
    height: int
    vid: int
    pid: int


class ProfileListResponse(BaseModel):
    """Response with list of profiles."""

    profiles: list[ProfileInfo]


class EmulatorState(BaseModel):
    """Current emulator display state."""

    width: int
    height: int
    pixels: list[list[bool]]
    packets: list[str]  # Hex-encoded packets


@router.get("/status", response_model=DeviceStatus)
async def get_status() -> DeviceStatus:
    """Get current device status."""
    service = get_service()
    return service.get_status()


@router.post("/connect")
async def connect() -> dict:
    """Connect to the device."""
    service = get_service()
    success = service.connect()
    if not success:
        raise HTTPException(status_code=503, detail="Failed to connect to device")
    return {"success": True, "message": "Connected"}


@router.post("/disconnect")
async def disconnect() -> dict:
    """Disconnect from the device."""
    service = get_service()
    service.disconnect()
    return {"success": True, "message": "Disconnected"}


@router.post("/send", response_model=SendMessageResponse)
async def send_message(request: SendMessageRequest) -> SendMessageResponse:
    """Send a message to the badge."""
    service = get_service()

    if not service.driver.is_connected():
        raise HTTPException(status_code=503, detail="Device not connected")

    try:
        message = Message(
            text=request.text,
            slot=request.slot,
            mode=request.mode,
            speed=request.speed,
            brightness=request.brightness,
        )
        service.send_message(message)
        return SendMessageResponse(success=True, message=f"Sent: {request.text}")
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@router.get("/profiles", response_model=ProfileListResponse)
async def get_profiles() -> ProfileListResponse:
    """List available device profiles."""
    profiles = []
    for name in list_profiles():
        profile = load_profile(name)
        profiles.append(
            ProfileInfo(
                name=name,
                device_name=profile.device.name,
                width=profile.display.width,
                height=profile.display.height,
                vid=profile.device.vid,
                pid=profile.device.pid,
            )
        )
    return ProfileListResponse(profiles=profiles)


@router.get("/profiles/{name}")
async def get_profile(name: str) -> dict:
    """Get details of a specific profile."""
    try:
        profile = load_profile(name)
        return profile.model_dump()
    except FileNotFoundError:
        raise HTTPException(status_code=404, detail=f"Profile '{name}' not found")


@router.get("/emulator/state", response_model=EmulatorState)
async def get_emulator_state() -> EmulatorState:
    """Get current emulator display state."""
    service = get_service()

    from .driver import EmulatorDriver

    if not isinstance(service.driver, EmulatorDriver):
        raise HTTPException(status_code=400, detail="Not using emulator driver")

    driver: EmulatorDriver = service.driver
    return EmulatorState(
        width=service.profile.display.width,
        height=service.profile.display.height,
        pixels=driver.display_state,
        packets=[p.hex() for p in driver.written_packets],
    )


@router.post("/emulator/clear")
async def clear_emulator() -> dict:
    """Clear emulator buffer and display."""
    service = get_service()

    from .driver import EmulatorDriver

    if not isinstance(service.driver, EmulatorDriver):
        raise HTTPException(status_code=400, detail="Not using emulator driver")

    driver: EmulatorDriver = service.driver
    driver.clear_buffer()
    driver._reset_display()
    return {"success": True, "message": "Emulator cleared"}
