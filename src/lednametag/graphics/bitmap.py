"""Bitmap utilities."""

Bitmap = list[list[bool]]  # [col][row], width × height


def empty(width: int, height: int) -> Bitmap:
    return [[False] * height for _ in range(width)]


def invert(bmp: Bitmap) -> Bitmap:
    return [[not px for px in col] for col in bmp]


def crop(bmp: Bitmap, max_width: int) -> Bitmap:
    return bmp[:max_width]


def to_bytes_row_major(bmp: Bitmap, height: int) -> bytes:
    """Pack bitmap to bytes, row-major, MSB first."""
    width = len(bmp)
    data = bytearray()
    for row in range(height):
        bits = [1 if bmp[col][row] else 0 for col in range(width)]
        for i in range(0, len(bits), 8):
            byte = 0
            for k, bit in enumerate(bits[i : i + 8]):
                byte |= bit << (7 - k)
            data.append(byte)
    return bytes(data)
