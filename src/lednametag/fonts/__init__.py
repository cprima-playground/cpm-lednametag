from .font_11px import char_columns


def render_text(text: str, height: int = 11) -> list[list[bool]]:
    """Render text to pixel columns (width × height bitmap)."""
    columns: list[list[bool]] = []
    for ch in text:
        columns.extend(char_columns(ch, height))
        columns.append([False] * height)  # 1px spacing
    return columns
