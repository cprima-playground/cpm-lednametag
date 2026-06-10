# Experiments

## Assumptions

Based on known LED name tag protocols (e.g., LED Badge 44x11, similar Winbond-based devices):

### Display Characteristics
- **44x11 pixel** LED matrix (confirmed from product description)
- Monochrome red LEDs (most common for this chip)
- Horizontal scrolling capability

### Protocol Assumptions
- 64-byte HID reports (matches endpoint max packet size)
- First byte(s) likely a command/header byte
- Bitmap data sent as raw pixels, 1 bit per LED
- Data probably sent row-by-row or column-by-column
- Multiple messages may store different text/animations (often 8 slots)

### Expected Commands
- Initialize/handshake sequence
- Set brightness (common: 4 levels)
- Set scroll speed (common: 8 speeds)
- Set display mode (static, scroll left/right/up/down, flash, etc.)
- Write bitmap data to message slot
- Possibly: set device clock, read firmware version

### Data Encoding
- Text likely converted to bitmap font before sending
- Each message slot: header (mode, speed, brightness) + bitmap payload
- Total payload per slot: likely 8-16 packets of 64 bytes

### Timing
- No complex handshake expected (simple HID write)
- Device may not send meaningful IN data (badge displays are often write-only)
- Brief delay between packets may be needed (~10-50ms)

### Read-Back Capability
- **Likely write-only for content** - stored messages/bitmaps cannot be read back
- IN endpoint (`0x82`) probably limited to:
  - Status/ACK responses
  - Device state (busy/ready)
  - Possibly firmware version
- Cheap LED badges typically store data in MCU flash/EEPROM with no "read content" command
- Firmware designed to write and display only, not retrieve
- **To verify:** Check IN endpoint traffic during capture - empty/ACK responses confirm write-only

## Tests

## Results

## Conclusions
