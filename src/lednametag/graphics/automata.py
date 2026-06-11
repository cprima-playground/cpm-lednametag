"""Wolfram elementary cellular automata and Game of Life for 44×11 display.

All 256 Wolfram rules support wrap-around — any can be used for live streaming.
Visually interesting rules: 30 (chaos), 90 (Sierpiński), 110 (complex), 150, 184.

Game of Life wraps both axes (toroidal) — loops until fixed point or cycle.
"""

from collections.abc import Iterator

from .bitmap import Bitmap


# ---------------------------------------------------------------------------
# Wolfram elementary cellular automata
# ---------------------------------------------------------------------------

def wolfram_rule(rule_number: int) -> dict[tuple[int, int, int], int]:
    table: dict[tuple[int, int, int], int] = {}
    for pattern in range(8):
        left = (pattern >> 2) & 1
        center = (pattern >> 1) & 1
        right = pattern & 1
        table[(left, center, right)] = (rule_number >> pattern) & 1
    return table


def wolfram_step(row: list[int], rule_table: dict[tuple[int, int, int], int]) -> list[int]:
    n = len(row)
    return [
        rule_table[(row[(i - 1) % n], row[i], row[(i + 1) % n])]
        for i in range(n)
    ]


def wolfram_bitmap(
    width: int,
    height: int,
    rule_number: int,
    seed: list[int] | None = None,
) -> Bitmap:
    """One static Wolfram CA frame: height rows evolved from seed."""
    if seed is None:
        seed = [0] * width
        seed[width // 2] = 1

    rule_table = wolfram_rule(rule_number)
    rows: list[list[int]] = [seed]
    current = seed
    for _ in range(height - 1):
        current = wolfram_step(current, rule_table)
        rows.append(current)

    return [[bool(rows[row][col]) for row in range(height)] for col in range(width)]


def wolfram_frames(
    width: int,
    height: int,
    rule_number: int,
    seed: list[int] | None = None,
) -> Iterator[Bitmap]:
    """Infinite iterator of Wolfram CA frames, scrolling upward one row per frame.

    Each frame shows `height` rows of evolution. The window slides forward
    one generation per frame — gives smooth upward-scroll animation.
    """
    if seed is None:
        seed = [0] * width
        seed[width // 2] = 1

    rule_table = wolfram_rule(rule_number)
    # Keep a rolling window of `height` rows
    window: list[list[int]] = [seed]
    current = seed
    for _ in range(height - 1):
        current = wolfram_step(current, rule_table)
        window.append(current)

    while True:
        yield [[bool(window[row][col]) for row in range(height)] for col in range(width)]
        current = wolfram_step(window[-1], rule_table)
        window.pop(0)
        window.append(current)


def wolfram_frames_horiz(
    width: int,
    height: int,
    rule_number: int,
    seed: list[int] | None = None,
) -> Iterator[Bitmap]:
    """Infinite iterator scrolling left-to-right: CA of `height` cells, new generation = new column."""
    if seed is None:
        seed = [0] * height
        seed[height // 2] = 1

    rule_table = wolfram_rule(rule_number)
    cols: list[list[int]] = []
    current = seed
    for _ in range(width):
        cols.append(current)
        current = wolfram_step(current, rule_table)

    while True:
        yield [[bool(cols[c][r]) for r in range(height)] for c in range(width)]
        cols.pop(0)
        cols.append(current)
        current = wolfram_step(cols[-1], rule_table)


# ---------------------------------------------------------------------------
# Game of Life (2D toroidal)
# ---------------------------------------------------------------------------

def life_step(grid: list[list[int]], width: int, height: int) -> list[list[int]]:
    next_grid = [[0] * width for _ in range(height)]
    for r in range(height):
        for c in range(width):
            neighbours = sum(
                grid[(r + dr) % height][(c + dc) % width]
                for dr in (-1, 0, 1)
                for dc in (-1, 0, 1)
                if (dr, dc) != (0, 0)
            )
            alive = grid[r][c]
            next_grid[r][c] = int(
                (alive and neighbours in (2, 3)) or (not alive and neighbours == 3)
            )
    return next_grid


def life_bitmap(grid: list[list[int]], width: int, height: int) -> Bitmap:
    return [[bool(grid[row][col]) for row in range(height)] for col in range(width)]


def life_frames(
    width: int,
    height: int,
    grid: list[list[int]] | None = None,
    density: float = 0.3,
) -> Iterator[Bitmap]:
    """Infinite iterator of Game of Life frames (toroidal wrap)."""
    if grid is None:
        grid = random_life_grid(width, height, density)

    while True:
        yield life_bitmap(grid, width, height)
        grid = life_step(grid, width, height)


def random_life_grid(width: int, height: int, density: float = 0.3) -> list[list[int]]:
    """Deterministic pseudo-random initial grid (no random module — reproducible)."""
    import hashlib
    grid = []
    for r in range(height):
        row = []
        for c in range(width):
            h = int(hashlib.md5(f"{r},{c},{density}".encode()).hexdigest(), 16)
            row.append(1 if (h % 1000) < int(density * 1000) else 0)
        grid.append(row)
    return grid
