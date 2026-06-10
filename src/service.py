"""Business logic for LED name tag control."""

from enum import Enum

from pydantic import BaseModel, Field

from .driver import BaseDriver, EmulatorDriver, USBDriver
from .profiles import DeviceProfile, get_profile_by_device, load_profile


class DisplayMode(str, Enum):
    """Display animation modes."""

    SCROLL_LEFT = "scroll_left"
    SCROLL_RIGHT = "scroll_right"
    SCROLL_UP = "scroll_up"
    SCROLL_DOWN = "scroll_down"
    STATIC = "static"
    FLASH = "flash"
    SNOWFLAKE = "snowflake"
    CURTAIN = "curtain"


class Message(BaseModel):
    """A message to display on the badge."""

    text: str = ""
    bitmap: list[list[bool]] | None = None
    mode: DisplayMode = DisplayMode.SCROLL_LEFT
    speed: int = Field(default=4, ge=1, le=8)
    brightness: int = Field(default=3, ge=0, le=3)
    slot: int = Field(default=0, ge=0, le=7)


class DeviceStatus(BaseModel):
    """Current device status."""

    connected: bool = False
    profile_name: str = ""
    vid: int = 0
    pid: int = 0
    width: int = 0
    height: int = 0


class LEDNameTagService:
    """Service for controlling LED name tags."""

    def __init__(
        self,
        profile_name: str = "44x11",
        use_emulator: bool = False,
    ) -> None:
        self._profile: DeviceProfile = load_profile(profile_name)
        self._profile_name = profile_name
        self._driver: BaseDriver

        if use_emulator:
            self._driver = EmulatorDriver(self._profile)
        else:
            self._driver = USBDriver(self._profile)

    @property
    def profile(self) -> DeviceProfile:
        """Get current device profile."""
        return self._profile

    @property
    def driver(self) -> BaseDriver:
        """Get current driver."""
        return self._driver

    def connect(self) -> bool:
        """Connect to the device."""
        return self._driver.connect()

    def disconnect(self) -> None:
        """Disconnect from the device."""
        self._driver.disconnect()

    def get_status(self) -> DeviceStatus:
        """Get current device status."""
        return DeviceStatus(
            connected=self._driver.is_connected(),
            profile_name=self._profile_name,
            vid=self._profile.device.vid,
            pid=self._profile.device.pid,
            width=self._profile.display.width,
            height=self._profile.display.height,
        )

    def send_message(self, message: Message) -> bool:
        """Send a message to the device."""
        if not self._driver.is_connected():
            raise ConnectionError("Device not connected")

        # TODO: Implement protocol encoding after capture analysis
        # This is a placeholder for the actual protocol implementation
        packets = self._encode_message(message)

        for packet in packets:
            self._driver.write(packet)

        return True

    def _encode_message(self, message: Message) -> list[bytes]:
        """Encode message to protocol packets.

        TODO: Implement actual protocol after USB capture analysis.
        """
        packets = []

        # Placeholder header packet
        header = bytearray(self._profile.protocol.packet_size)
        header[0] = 0x00  # TODO: Command byte
        header[1] = message.slot
        header[2] = list(DisplayMode).index(message.mode)
        header[3] = message.speed
        header[4] = message.brightness
        packets.append(bytes(header))

        # Convert text to bitmap if no bitmap provided
        if message.bitmap is None and message.text:
            bitmap = self._text_to_bitmap(message.text)
        else:
            bitmap = message.bitmap or []

        # Encode bitmap to packets
        # TODO: Implement actual bitmap encoding
        if bitmap:
            bitmap_packets = self._encode_bitmap(bitmap)
            packets.extend(bitmap_packets)

        return packets

    def _text_to_bitmap(self, text: str) -> list[list[bool]]:
        """Convert text to bitmap using built-in font.

        TODO: Implement font rendering.
        """
        # Placeholder: return empty bitmap
        height = self._profile.display.height
        width = len(text) * 6  # Assume 6px wide chars
        return [[False] * width for _ in range(height)]

    def _encode_bitmap(self, bitmap: list[list[bool]]) -> list[bytes]:
        """Encode bitmap to protocol packets.

        TODO: Implement actual encoding after capture analysis.
        """
        packets = []
        packet_size = self._profile.protocol.packet_size

        # Placeholder: pack bits row by row
        bits = []
        for row in bitmap:
            for pixel in row:
                bits.append(1 if pixel else 0)

        # Pack into bytes
        data = bytearray()
        for i in range(0, len(bits), 8):
            byte = 0
            for j, bit in enumerate(bits[i : i + 8]):
                byte |= bit << (7 - j)
            data.append(byte)

        # Split into packets
        for i in range(0, len(data), packet_size):
            packet = bytes(data[i : i + packet_size])
            if len(packet) < packet_size:
                packet = packet + b"\x00" * (packet_size - len(packet))
            packets.append(packet)

        return packets

    def set_brightness(self, level: int) -> bool:
        """Set display brightness (0-3)."""
        if not 0 <= level <= 3:
            raise ValueError("Brightness must be 0-3")
        # TODO: Implement after protocol analysis
        return True

    def clear(self) -> bool:
        """Clear the display."""
        # TODO: Implement after protocol analysis
        return True
