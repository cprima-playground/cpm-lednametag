"""HID transport via libusb/WinUSB (all platforms, no elevation required).

Windows setup (one time): install WinUSB driver for VID 0416 PID 5020 via Zadig.
Linux/macOS: uses system libusb or bundled libusb pip package.

The device requires the IN endpoint to be polled concurrently during writes —
matching the vendor app which always runs a ReceiveThread alongside WriteDevice.
"""

import sys
import threading

from .protocol import PACKET_SIZE, VID, PID
from .transport import BaseTransport


def _get_backend():
    import usb.backend.libusb1
    if sys.platform == "win32":
        from libusb._platform import DLL_PATH
        return usb.backend.libusb1.get_backend(find_library=lambda x: DLL_PATH)
    return usb.backend.libusb1.get_backend()


class HIDTransport(BaseTransport):

    def __init__(self, vid: int = VID, pid: int = PID) -> None:
        self._vid = vid
        self._pid = pid
        self._ep_out = None
        self._ep_in = None
        self._usbdev = None
        self._poll_stop: threading.Event | None = None
        self._poll_thread: threading.Thread | None = None

    def open(self) -> bool:
        if self._ep_out is not None:
            return True  # already open

        import usb.core
        import usb.util

        dev = usb.core.find(idVendor=self._vid, idProduct=self._pid, backend=_get_backend())
        if dev is None:
            return False

        if sys.platform != "win32" and dev.is_kernel_driver_active(0):
            dev.detach_kernel_driver(0)

        dev.set_configuration()
        cfg = dev.get_active_configuration()
        intf = cfg[(0, 0)]

        ep_out = usb.util.find_descriptor(
            intf,
            custom_match=lambda e: usb.util.endpoint_direction(e.bEndpointAddress)
            == usb.util.ENDPOINT_OUT,
        )
        ep_in = usb.util.find_descriptor(
            intf,
            custom_match=lambda e: usb.util.endpoint_direction(e.bEndpointAddress)
            == usb.util.ENDPOINT_IN,
        )
        if ep_out is None:
            return False

        self._usbdev = dev
        self._ep_out = ep_out
        self._ep_in = ep_in
        self._start_in_poll()
        return True

    def _start_in_poll(self) -> None:
        if self._ep_in is None:
            return
        self._poll_stop = threading.Event()
        ep = self._ep_in
        stop = self._poll_stop

        def _poll():
            while not stop.is_set():
                try:
                    ep.read(64, timeout=50)
                except Exception:
                    pass

        self._poll_thread = threading.Thread(target=_poll, daemon=True)
        self._poll_thread.start()

    def _stop_in_poll(self) -> None:
        if self._poll_stop is not None:
            self._poll_stop.set()
        if self._poll_thread is not None:
            self._poll_thread.join(timeout=0.5)
        self._poll_stop = None
        self._poll_thread = None

    def close(self) -> None:
        if self._usbdev is None:
            return
        self._stop_in_poll()
        import usb.util
        usb.util.dispose_resources(self._usbdev)
        self._usbdev = None
        self._ep_out = None
        self._ep_in = None

    def write(self, data: bytes) -> int:
        if not self.is_open():
            raise ConnectionError("Device not open")
        padded = (data + b"\x00" * PACKET_SIZE)[:PACKET_SIZE]
        return self._ep_out.write(padded, timeout=2000)

    def is_open(self) -> bool:
        return self._ep_out is not None


class EmulatorTransport(BaseTransport):

    def __init__(self) -> None:
        self._open = False
        self._packets: list[bytes] = []

    def open(self) -> bool:
        self._open = True
        return True

    def close(self) -> None:
        self._open = False

    def write(self, data: bytes) -> int:
        self._packets.append(data)
        return len(data)

    def is_open(self) -> bool:
        return self._open

    @property
    def packets(self) -> list[bytes]:
        return self._packets.copy()

    def clear(self) -> None:
        self._packets.clear()
