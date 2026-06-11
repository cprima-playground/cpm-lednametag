"""Encode messages into protocol packets.

Transmission = one 64-byte header + bitmap data split into 64-byte chunks.
All chunks are written as 65-byte HID reports (0x00 report ID prepended).
"""

import math
from dataclasses import dataclass, field

from .protocol import (
    DISPLAY_HEIGHT,
    DISPLAY_WIDTH,
    HEADER_MAGIC,
    MESSAGE_SLOTS,
    PACKET_SIZE,
    Brightness,
    DisplayMode,
)


@dataclass
class MessageConfig:
    bitmap_columns: list[list[bool]] = field(default_factory=list)
    mode: DisplayMode = DisplayMode.LEFT
    speed: int = 4          # 1-8
    blink: bool = False
    ants: bool = False
    enabled: bool = True


MAX_BYTES_PER_ROW_TOTAL = 2560  # vendor app hard limit (MainForm.cs:6821): sum of bytes_per_row across all 8 slots


def encode_transmission(
    slots: list[MessageConfig],
    brightness: Brightness = Brightness.PCT_100,
    display_height: int = DISPLAY_HEIGHT,
) -> list[bytes]:
    """Return list of 64-byte payloads to write (report ID NOT included)."""
    if len(slots) > MESSAGE_SLOTS:
        raise ValueError(f"Max {MESSAGE_SLOTS} slots")

    # Pad to 8 slots
    padded = list(slots) + [MessageConfig(enabled=False)] * (MESSAGE_SLOTS - len(slots))

    # Build bitmap bytes for each slot (column-major, MSB first per assembleUSBMonoArray)
    bitmaps: list[bytes] = []
    for slot in padded:
        if slot.enabled and slot.bitmap_columns:
            bitmaps.append(_encode_bitmap(slot.bitmap_columns, display_height))
        else:
            bitmaps.append(b"")

    # Bytes per row per slot (= pixel_width / 8, per assembleUSBMonoArray line 6820)
    col_counts = [math.ceil(len(slot.bitmap_columns) / 8) if slot.enabled and slot.bitmap_columns else 0 for slot in padded]

    # Header (64 bytes)
    header = bytearray(PACKET_SIZE)
    header[0:4] = HEADER_MAGIC
    header[5] = int(brightness)
    header[6] = sum(1 << i for i, s in enumerate(padded) if s.blink)
    header[7] = sum(1 << i for i, s in enumerate(padded) if s.ants)

    for i, slot in enumerate(padded):
        if slot.enabled:
            speed = max(1, min(8, slot.speed))
            header[8 + i] = (speed << 4) | int(slot.mode)
        # else: header[8+i] stays 0x00 → device skips slot
        n = col_counts[i]
        header[16 + i * 2] = (n >> 8) & 0xFF
        header[17 + i * 2] = n & 0xFF

    # Concatenate all bitmap data
    payload = b"".join(bitmaps)

    # Split everything into 64-byte chunks
    chunks: list[bytes] = [bytes(header)]
    for i in range(0, len(payload), PACKET_SIZE):
        chunk = payload[i : i + PACKET_SIZE]
        if len(chunk) < PACKET_SIZE:
            chunk = chunk + b"\x00" * (PACKET_SIZE - len(chunk))
        chunks.append(chunk)

    total_bpr = sum(col_counts)
    if total_bpr > MAX_BYTES_PER_ROW_TOTAL:
        raise ValueError(
            f"Total bytes-per-row {total_bpr} exceeds device limit {MAX_BYTES_PER_ROW_TOTAL}. "
            f"Max ~56 frames per slot with 8 slots, or ~91 frames with 1 slot. Reduce frames or slots."
        )

    return chunks


def _encode_bitmap(columns: list[list[bool]], height: int) -> bytes:
    """Column-major bitmap: for each byte-column group, all rows (per assembleUSBMonoArray)."""
    width = len(columns)
    if width == 0:
        return b""

    data = bytearray()
    bytes_per_row = math.ceil(width / 8)

    for byte_col in range(bytes_per_row):      # outer: byte-column group
        for row in range(height):              # inner: row
            byte = 0
            for bit in range(8):
                col = byte_col * 8 + bit
                if col < width and row < len(columns[col]) and columns[col][row]:
                    byte |= 1 << (7 - bit)    # MSB-first: bit 7 = leftmost pixel
            data.append(byte)

    return bytes(data)
