# Captures

## Capture Guide

### Prerequisites

- Windows 11 host (for running official LED name tag software)
- Wireshark with USBPcap installed
- Official LED name tag software installed
- Device NOT attached to WSL during capture

### Installing Wireshark with USBPcap

```powershell
winget install WiresharkFoundation.Wireshark
```

During installation, ensure "USBPcap" component is selected.

Alternatively, install USBPcap separately from: https://desowin.org/usbpcap/

### Capture Procedure

1. **Detach from WSL** (if currently attached):
   ```powershell
   usbipd detach --hardware-id 0416:5020
   ```

2. **Identify USB root hub**:
   - Open Device Manager
   - Find "USB Input Device" under "Human Interface Devices"
   - Note which USB Root Hub it's connected to

3. **Start Wireshark**:
   - Run as Administrator
   - Select the USBPcap interface for your root hub (e.g., `USBPcap1`, `USBPcap2`)
   - Start capture

4. **Generate traffic**:
   - Open official LED name tag software
   - Configure a simple test message (e.g., "TEST")
   - Set known parameters (speed, brightness, mode)
   - Send to device

5. **Stop capture** in Wireshark

6. **Filter relevant packets**:
   ```
   usb.idVendor == 0x0416 && usb.idProduct == 0x5020
   ```

   Or filter by transfer type:
   ```
   usb.transfer_type == 0x01
   ```
   (0x01 = Interrupt transfer)

7. **Save capture**:
   - File → Save As → `capture_YYYYMMDD_description.pcapng`
   - Store in `docs/reverse-engineering/captures/` directory

### Useful Wireshark Filters

| Filter | Description |
|--------|-------------|
| `usb.idVendor == 0x0416` | All traffic to/from Winbond devices |
| `usb.endpoint_address == 0x02` | OUT endpoint (host → device) |
| `usb.endpoint_address == 0x82` | IN endpoint (device → host) |
| `usb.transfer_type == 0x01` | Interrupt transfers |
| `usb.data_len > 0` | Only packets with payload |
| `frame.len > 64` | Packets with substantial data |

### Exporting Data for Analysis

**Export as hex dump:**
1. Select packet
2. Right-click on "USB URB" or data section
3. Copy → As Hex Dump

**Export packet bytes:**
1. File → Export Packet Dissections → As JSON
2. Or: File → Export Packet Bytes (for single packet)

**Bulk export with tshark:**
```powershell
# Export all USB data payloads as hex
tshark -r capture.pcapng -T fields -e usb.capdata -Y "usb.endpoint_address == 0x02" > out_packets.txt
```

### Test Scenarios to Capture

Capture separate sessions for each to isolate behavior:

| Test | Parameters | Filename |
|------|------------|----------|
| Simple text | "A", default settings | `capture_single_char.pcapng` |
| Longer text | "HELLO WORLD", default | `capture_text.pcapng` |
| Different speeds | Same text, vary speed 1-8 | `capture_speeds.pcapng` |
| Different brightness | Same text, vary brightness | `capture_brightness.pcapng` |
| Different modes | Same text, each display mode | `capture_modes.pcapng` |
| Multiple messages | Text in slots 1-4 | `capture_multislot.pcapng` |
| Bitmap/image | If software supports | `capture_bitmap.pcapng` |

### Alternative: USB Monitoring Tools

**USBlyzer** (Windows, commercial with trial):
- Easier GUI for HID analysis
- Better decoding of HID reports
- https://www.usblyzer.com/

**USBMonitor** (Windows, free):
- Lightweight alternative
- https://www.hhdsoftware.com/usb-monitor

**Device Monitoring Studio** (Windows):
- Comprehensive protocol analysis
- https://www.hhdsoftware.com/device-monitoring-studio

## Logic Analyzer

For hardware-level analysis (SPI/I2C to LED driver chip):

- Requires opening the device
- Connect to data lines between MCU and LED matrix
- Tools: Saleae Logic, sigrok/PulseView

## Oscilloscope

For timing analysis and signal integrity.

## Annotations

Store annotated captures and notes in subdirectories:

```
docs/reverse-engineering/captures/
├── raw/                    # Original .pcapng files
├── annotated/              # Screenshots with annotations
└── extracted/              # Hex dumps, parsed data
```
