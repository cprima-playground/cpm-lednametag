"""Protocol constants for CH546 LED name tag (VID 0416, PID 5020).

Header format (64 bytes, verified against led-name-badge-ls32):
  [0-3]   magic: 0x77 0x61 0x6e 0x67  ("wang")
  [4]     0x00
  [5]     brightness: 0x00=100%, 0x10=75%, 0x20=50%, 0x40=25%
  [6]     blink flags (bit i = slot i)
  [7]     ants/border flags (bit i = slot i)
  [8-15]  speed+mode per slot: (speed << 4) | mode  (speed 1-8, mode 0-8)
  [16-31] message lengths big-endian u16 per slot (= pixel_width / 8, bytes per row)
  [32-63] padding / reserved

Bitmap encoding (column-major, MSB-first per assembleUSBMonoArray):
  For each byte-column group (0..bytes_per_row-1): all 11 rows.
  byte[byte_col * height + row], MSB = leftmost pixel in group.
  All slots concatenated after header.

Packet size: 64 bytes per HID write (report ID 0x00 prepended = 65 bytes total).
"""

from enum import IntEnum

VID = 0x0416
PID = 0x5020
DISPLAY_WIDTH = 44
DISPLAY_HEIGHT = 11
PACKET_SIZE = 64
HID_REPORT_SIZE = 65  # report ID + 64 data bytes
MESSAGE_SLOTS = 8

HEADER_MAGIC = bytes([0x77, 0x61, 0x6E, 0x67])  # "wang"


class DisplayMode(IntEnum):
    LEFT = 0
    RIGHT = 1
    UP = 2
    DOWN = 3
    FREEZE = 4
    ANIMATION = 5
    PILING = 6
    SPLITE = 7
    LASER = 8


class Brightness(IntEnum):
    PCT_100 = 0x00
    PCT_75  = 0x10
    PCT_50  = 0x20
    PCT_25  = 0x40
