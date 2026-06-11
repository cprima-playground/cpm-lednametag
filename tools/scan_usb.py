#!/usr/bin/env python3
"""Enumerate USB devices and print descriptors.

Usage:
    uv run python tools/scan_usb.py
    uv run python tools/scan_usb.py --vid 0416 --pid 5020
"""

import argparse
import sys

import usb.backend.libusb1
import usb.core
import usb.util

if sys.platform == "win32":
    from libusb._platform import DLL_PATH as _LIBUSB_DLL_PATH
    _BACKEND = usb.backend.libusb1.get_backend(find_library=lambda x: _LIBUSB_DLL_PATH)
else:
    _BACKEND = None


def explore_device(vid: int | None = None, pid: int | None = None) -> None:
    if vid and pid:
        devices = [usb.core.find(idVendor=vid, idProduct=pid, backend=_BACKEND)]
        if devices[0] is None:
            print(f"Device {vid:04x}:{pid:04x} not found")
            return
    else:
        devices = list(usb.core.find(find_all=True, backend=_BACKEND))

    for dev in devices:
        print("=" * 60)
        print(f"Device: {dev.idVendor:04x}:{dev.idProduct:04x}")
        print(f"  Bus: {dev.bus}, Address: {dev.address}")
        print(f"  Class: {dev.bDeviceClass} ({_class_name(dev.bDeviceClass)})")
        print(f"  USB: {_bcd(dev.bcdUSB)}  Device: {_bcd(dev.bcdDevice)}")
        for attr in ("iManufacturer", "iProduct", "iSerialNumber"):
            label = attr[1:]
            try:
                val = usb.util.get_string(dev, getattr(dev, attr))
                print(f"  {label}: {val}")
            except (usb.core.USBError, ValueError, NotImplementedError):
                print(f"  {label}: (unable to read)")
        for cfg in dev:
            print(f"\n  Config {cfg.bConfigurationValue}: {cfg.bMaxPower * 2} mA")
            for intf in cfg:
                print(f"    Interface {intf.bInterfaceNumber}: class {intf.bInterfaceClass} ({_class_name(intf.bInterfaceClass)})")
                for ep in intf:
                    direction = "IN" if usb.util.endpoint_direction(ep.bEndpointAddress) == usb.util.ENDPOINT_IN else "OUT"
                    ep_type = _ep_type(ep.bmAttributes)
                    interval = f"  interval={ep.bInterval}ms" if ep_type == "Interrupt" else ""
                    print(f"      EP {ep.bEndpointAddress:#04x} {direction} {ep_type} {ep.wMaxPacketSize}B{interval}")
        print()


def _class_name(code: int) -> str:
    return {0x00: "Interface-defined", 0x03: "HID", 0x09: "Hub", 0xFF: "Vendor"}.get(code, f"{code:#04x}")


def _ep_type(bm: int) -> str:
    return {0: "Control", 1: "Isochronous", 2: "Bulk", 3: "Interrupt"}.get(bm & 0x03, "Unknown")


def _bcd(val: int) -> str:
    return f"{(val >> 8) & 0xFF}.{(val >> 4) & 0x0F}.{val & 0x0F}"


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--vid", type=lambda x: int(x, 16))
    parser.add_argument("--pid", type=lambda x: int(x, 16))
    args = parser.parse_args()
    explore_device(args.vid, args.pid)
