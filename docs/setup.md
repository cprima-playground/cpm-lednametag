# USB Passthrough Setup for WSL2

This guide explains how to forward USB devices from a Windows 11 host to WSL2, enabling native Linux USB access.

## Prerequisites

- Windows 11 (or Windows 10 21H2+)
- WSL2 with a Linux distribution installed
- Administrator access on Windows

## Windows Host Setup

### Install usbipd-win

Open PowerShell as Administrator:

```powershell
winget install usbipd
```

Alternatively, download from [usbipd-win releases](https://github.com/dorssel/usbipd-win/releases).

## WSL2 Setup

### Install USB/IP tools

```bash
sudo apt update
sudo apt install linux-tools-generic hwdata
```

### Configure usbip path

```bash
sudo update-alternatives --install /usr/local/bin/usbip usbip /usr/lib/linux-tools/*/usbip 20
```

## Attaching USB Devices

### 1. List available USB devices (Windows PowerShell as Admin)

```powershell
usbipd list
```

Example output:

```
BUSID  VID:PID    DEVICE                         STATE
2-3    1234:5678  USB Device Name                Not shared
```

### 2. Bind the device (one-time per device)

By BUSID:
```powershell
usbipd bind --busid 1-7
```

Or by VID:PID (more portable - doesn't change with USB port):
```powershell
usbipd bind --hardware-id 0416:5020
```

### 3. Attach to WSL

By BUSID:
```powershell
usbipd attach --wsl --busid 1-7
```

Or by VID:PID:
```powershell
usbipd attach --wsl --hardware-id 0416:5020
```

### 4. Verify in WSL

```bash
lsusb
```

## Detaching USB Devices

From Windows PowerShell:

```powershell
usbipd detach --busid 2-3
```

Or simply unplug the device.

## Python USB Enumeration

Once a device is attached to WSL, you can enumerate it with Python:

### Install pyusb

```bash
pip install pyusb
```

### Enumerate devices

```python
import usb.core

for dev in usb.core.find(find_all=True):
    print(f"ID {dev.idVendor:04x}:{dev.idProduct:04x} - Bus {dev.bus} Device {dev.address}")
```

## Troubleshooting

### "Access denied" when binding

Ensure you're running PowerShell as Administrator.

### Device not visible in WSL after attach

1. Check usbipd service is running:
   ```powershell
   Get-Service usbipd
   ```

2. Verify WSL2 (not WSL1):
   ```powershell
   wsl --list --verbose
   ```

3. Try restarting WSL:
   ```powershell
   wsl --shutdown
   ```

### Permission denied in Python

Add udev rules for your device or run with sudo:

```bash
sudo python your_script.py
```

For permanent access, create a udev rule:

```bash
echo 'SUBSYSTEM=="usb", ATTR{idVendor}=="1234", ATTR{idProduct}=="5678", MODE="0666"' | \
  sudo tee /etc/udev/rules.d/99-usb-device.rules
sudo udevadm control --reload-rules
```

## References

- [usbipd-win GitHub](https://github.com/dorssel/usbipd-win)
- [Microsoft WSL USB Documentation](https://learn.microsoft.com/en-us/windows/wsl/connect-usb)
- [PyUSB Documentation](https://github.com/pyusb/pyusb)
