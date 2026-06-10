"""Device profiles loaded from profiles.d directory."""

from pathlib import Path

import tomllib
from pydantic import BaseModel


class DeviceInfo(BaseModel):
    """Device identification."""

    name: str
    vid: int
    pid: int
    chip: str = ""


class DisplayInfo(BaseModel):
    """Display characteristics."""

    width: int
    height: int
    colors: int = 1


class ProtocolInfo(BaseModel):
    """Protocol details."""

    packet_size: int = 64
    endpoint_out: int = 0x02
    endpoint_in: int = 0x82
    message_slots: int = 8


class CapabilitiesInfo(BaseModel):
    """Device capabilities."""

    brightness_levels: int = 4
    speed_levels: int = 8
    modes: list[str] = []


class DeviceProfile(BaseModel):
    """Complete device profile."""

    device: DeviceInfo
    display: DisplayInfo
    protocol: ProtocolInfo = ProtocolInfo()
    capabilities: CapabilitiesInfo = CapabilitiesInfo()


PROFILES_DIR = Path(__file__).parent / "profiles.d"


def load_profile(name: str) -> DeviceProfile:
    """Load a device profile by name."""
    profile_path = PROFILES_DIR / f"{name}.toml"
    if not profile_path.exists():
        raise FileNotFoundError(f"Profile '{name}' not found at {profile_path}")

    with open(profile_path, "rb") as f:
        data = tomllib.load(f)

    return DeviceProfile(**data)


def list_profiles() -> list[str]:
    """List available profile names."""
    if not PROFILES_DIR.exists():
        return []
    return [p.stem for p in PROFILES_DIR.glob("*.toml")]


def get_profile_by_device(vid: int, pid: int) -> DeviceProfile | None:
    """Find profile matching VID:PID."""
    for name in list_profiles():
        profile = load_profile(name)
        if profile.device.vid == vid and profile.device.pid == pid:
            return profile
    return None
