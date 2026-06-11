"""Placeholder 5×11 font — to be populated after RE of vendor font data."""

# Each char: list of 5 columns, each column is 11 bits (bottom bit = row 10)
# TODO: extract from vendor app's font files or implement a proper bitmap font

FONT: dict[str, list[int]] = {}


def char_columns(ch: str, height: int = 11) -> list[list[bool]]:
    """Return pixel columns for a single character."""
    cols = FONT.get(ch, FONT.get("?", []))
    if not cols:
        cols = [0] * 5
    return [[bool((col >> row) & 1) for row in range(height)] for col in cols]
