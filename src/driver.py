"""Low-level USB/HID communication with LED name tags."""

from abc import ABC, abstractmethod

import usb.core
import usb.util

from .profiles import DeviceProfile


class BaseDriver(ABC):
    """Abstract base driver for LED name tags."""

    def __init__(self, profile: DeviceProfile) -> None:
        self.profile = profile

    @abstractmethod
    def connect(self) -> bool:
        """Connect to device."""
        ...

    @abstractmethod
    def disconnect(self) -> None:
        """Disconnect from device."""
        ...

    @abstractmethod
    def write(self, data: bytes) -> int:
        """Write data to device."""
        ...

    @abstractmethod
    def read(self, length: int, timeout: int = 1000) -> bytes:
        """Read data from device."""
        ...

    @abstractmethod
    def is_connected(self) -> bool:
        """Check if device is connected."""
        ...


class USBDriver(BaseDriver):
    """USB/HID driver using pyusb."""

    def __init__(self, profile: DeviceProfile) -> None:
        super().__init__(profile)
        self._device: usb.core.Device | None = None
        self._endpoint_out = None
        self._endpoint_in = None

    def connect(self) -> bool:
        """Connect to USB device."""
        self._device = usb.core.find(
            idVendor=self.profile.device.vid,
            idProduct=self.profile.device.pid,
        )

        if self._device is None:
            return False

        # Detach kernel driver if attached
        if self._device.is_kernel_driver_active(0):
            self._device.detach_kernel_driver(0)

        # Set configuration
        self._device.set_configuration()

        # Get endpoints
        cfg = self._device.get_active_configuration()
        intf = cfg[(0, 0)]

        self._endpoint_out = usb.util.find_descriptor(
            intf,
            custom_match=lambda e: usb.util.endpoint_direction(e.bEndpointAddress)
            == usb.util.ENDPOINT_OUT,
        )

        self._endpoint_in = usb.util.find_descriptor(
            intf,
            custom_match=lambda e: usb.util.endpoint_direction(e.bEndpointAddress)
            == usb.util.ENDPOINT_IN,
        )

        return True

    def disconnect(self) -> None:
        """Disconnect from device."""
        if self._device is not None:
            usb.util.dispose_resources(self._device)
            self._device = None
            self._endpoint_out = None
            self._endpoint_in = None

    def write(self, data: bytes) -> int:
        """Write data to OUT endpoint."""
        if not self.is_connected() or self._endpoint_out is None:
            raise ConnectionError("Device not connected")

        # Pad to packet size
        packet_size = self.profile.protocol.packet_size
        if len(data) < packet_size:
            data = data + b"\x00" * (packet_size - len(data))

        return self._endpoint_out.write(data)

    def read(self, length: int, timeout: int = 1000) -> bytes:
        """Read data from IN endpoint."""
        if not self.is_connected() or self._endpoint_in is None:
            raise ConnectionError("Device not connected")

        return bytes(self._endpoint_in.read(length, timeout))

    def is_connected(self) -> bool:
        """Check if device is connected."""
        return self._device is not None


class EmulatorDriver(BaseDriver):
    """Emulator driver for testing without hardware."""

    def __init__(self, profile: DeviceProfile) -> None:
        super().__init__(profile)
        self._connected = False
        self._buffer: list[bytes] = []
        self._display: list[list[bool]] = []
        self._reset_display()

    def _reset_display(self) -> None:
        """Reset display buffer."""
        w = self.profile.display.width
        h = self.profile.display.height
        self._display = [[False] * w for _ in range(h)]

    def connect(self) -> bool:
        """Simulate connection."""
        self._connected = True
        self._reset_display()
        return True

    def disconnect(self) -> None:
        """Simulate disconnection."""
        self._connected = False

    def write(self, data: bytes) -> int:
        """Store written data for inspection."""
        self._buffer.append(data)
        return len(data)

    def read(self, length: int, timeout: int = 1000) -> bytes:
        """Return empty response (typical for these devices)."""
        return b"\x00" * length

    def is_connected(self) -> bool:
        """Check emulated connection state."""
        return self._connected

    @property
    def written_packets(self) -> list[bytes]:
        """Get all written packets (for testing/debugging)."""
        return self._buffer.copy()

    @property
    def display_state(self) -> list[list[bool]]:
        """Get current display state."""
        return self._display

    def clear_buffer(self) -> None:
        """Clear the write buffer."""
        self._buffer.clear()
