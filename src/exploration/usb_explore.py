#!/usr/bin/env python3
"""Explore USB device capabilities.

Usage:
    uv run python src/exploration/usb_explore.py
    uv run python src/exploration/usb_explore.py --vid 0416 --pid 5020
"""

import argparse

import usb.core
import usb.util


def explore_device(vid: int | None = None, pid: int | None = None) -> None:
    """Explore USB device(s) and print their capabilities."""
    if vid and pid:
        devices = [usb.core.find(idVendor=vid, idProduct=pid)]
        if devices[0] is None:
            print(f"Device {vid:04x}:{pid:04x} not found")
            return
    else:
        devices = list(usb.core.find(find_all=True))

    for dev in devices:
        print("=" * 60)
        print(f"Device: {dev.idVendor:04x}:{dev.idProduct:04x}")
        print(f"  Bus: {dev.bus}, Address: {dev.address}")
        print(f"  Device Class: {dev.bDeviceClass} ({_class_name(dev.bDeviceClass)})")
        print(f"  Device Subclass: {dev.bDeviceSubClass}")
        print(f"  Device Protocol: {dev.bDeviceProtocol}")
        print(f"  Max Packet Size: {dev.bMaxPacketSize0}")
        print(f"  USB Version: {_bcd_to_str(dev.bcdUSB)}")
        print(f"  Device Version: {_bcd_to_str(dev.bcdDevice)}")

        try:
            manufacturer = usb.util.get_string(dev, dev.iManufacturer)
            print(f"  Manufacturer: {manufacturer}")
        except (usb.core.USBError, ValueError):
            print("  Manufacturer: (unable to read)")

        try:
            product = usb.util.get_string(dev, dev.iProduct)
            print(f"  Product: {product}")
        except (usb.core.USBError, ValueError):
            print("  Product: (unable to read)")

        try:
            serial = usb.util.get_string(dev, dev.iSerialNumber)
            print(f"  Serial: {serial}")
        except (usb.core.USBError, ValueError):
            print("  Serial: (unable to read)")

        print(f"\n  Configurations: {dev.bNumConfigurations}")

        for cfg in dev:
            print(f"\n  Configuration {cfg.bConfigurationValue}:")
            print(f"    Max Power: {cfg.bMaxPower * 2} mA")
            print(f"    Self Powered: {bool(cfg.bmAttributes & 0x40)}")
            print(f"    Remote Wakeup: {bool(cfg.bmAttributes & 0x20)}")

            for intf in cfg:
                print(f"\n    Interface {intf.bInterfaceNumber} (alt {intf.bAlternateSetting}):")
                print(f"      Class: {intf.bInterfaceClass} ({_class_name(intf.bInterfaceClass)})")
                print(f"      Subclass: {intf.bInterfaceSubClass}")
                print(f"      Protocol: {intf.bInterfaceProtocol}")
                print(f"      Endpoints: {intf.bNumEndpoints}")

                for ep in intf:
                    direction = "IN" if usb.util.endpoint_direction(ep.bEndpointAddress) == usb.util.ENDPOINT_IN else "OUT"
                    ep_type = _endpoint_type(ep.bmAttributes)
                    print(f"\n      Endpoint {ep.bEndpointAddress:#04x} ({direction}):")
                    print(f"        Type: {ep_type}")
                    print(f"        Max Packet Size: {ep.wMaxPacketSize}")
                    if ep_type == "Interrupt":
                        print(f"        Interval: {ep.bInterval} ms")

        print()


def _class_name(class_code: int) -> str:
    """Return human-readable USB class name."""
    classes = {
        0x00: "Defined at Interface",
        0x01: "Audio",
        0x02: "CDC (Communications)",
        0x03: "HID (Human Interface)",
        0x05: "Physical",
        0x06: "Image",
        0x07: "Printer",
        0x08: "Mass Storage",
        0x09: "Hub",
        0x0A: "CDC-Data",
        0x0B: "Smart Card",
        0x0D: "Content Security",
        0x0E: "Video",
        0x0F: "Personal Healthcare",
        0x10: "Audio/Video",
        0xDC: "Diagnostic",
        0xE0: "Wireless Controller",
        0xEF: "Miscellaneous",
        0xFE: "Application Specific",
        0xFF: "Vendor Specific",
    }
    return classes.get(class_code, "Unknown")


def _endpoint_type(bm_attributes: int) -> str:
    """Return human-readable endpoint type."""
    types = {
        0x00: "Control",
        0x01: "Isochronous",
        0x02: "Bulk",
        0x03: "Interrupt",
    }
    return types.get(bm_attributes & 0x03, "Unknown")


def _bcd_to_str(bcd: int) -> str:
    """Convert BCD version to string."""
    major = (bcd >> 8) & 0xFF
    minor = (bcd >> 4) & 0x0F
    patch = bcd & 0x0F
    return f"{major}.{minor}.{patch}"


def main() -> None:
    parser = argparse.ArgumentParser(description="Explore USB device capabilities")
    parser.add_argument("--vid", type=lambda x: int(x, 16), help="Vendor ID (hex, e.g., 0416)")
    parser.add_argument("--pid", type=lambda x: int(x, 16), help="Product ID (hex, e.g., 5020)")
    args = parser.parse_args()

    explore_device(args.vid, args.pid)


if __name__ == "__main__":
    main()
