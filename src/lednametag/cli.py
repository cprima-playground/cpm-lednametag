"""CLI entry point.

Standalone mode: device stores content, plays back without USB.
Live mode:       host streams frames continuously, USB must stay connected.
"""

import sys
from typing import Annotated, Optional

import typer

from .protocol import Brightness, DisplayMode

app = typer.Typer(name="lednametag", help="Control LED name tags.", no_args_is_help=True)
live_app = typer.Typer(help="Stream frames live (USB must stay connected).")
app.add_typer(live_app, name="live")


# ---------------------------------------------------------------------------
# Helpers
# ---------------------------------------------------------------------------

def _open_device(emulate: bool):
    from .device import BadgeDevice
    device = BadgeDevice.emulated() if emulate else BadgeDevice()
    if not device.open():
        typer.secho("Device not found (0416:5020)", fg=typer.colors.RED, err=True)
        raise typer.Exit(1)
    return device


# ---------------------------------------------------------------------------
# Standalone commands
# ---------------------------------------------------------------------------

@app.command()
def send(
    text: Annotated[str, typer.Argument(help="Text to display")],
    mode: Annotated[DisplayMode, typer.Option("--mode", "-m")] = DisplayMode.LEFT,
    speed: Annotated[int, typer.Option("--speed", "-s", min=1, max=8)] = 4,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    slot: Annotated[int, typer.Option("--slot", "-n", min=0, max=7)] = 0,
    flash: Annotated[bool, typer.Option("--flash")] = False,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Standalone] Upload text — device plays back without USB."""
    device = _open_device(emulate)
    with device:
        device.send(text, mode=mode, speed=speed, brightness=brightness, flash=flash, slot=slot)
    typer.secho(f"Sent: {text}", fg=typer.colors.GREEN)


@app.command()
def erase(
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """Overwrite all 8 device slots with blank — clears old stored messages."""
    device = _open_device(emulate)
    with device:
        device.erase(brightness=brightness)
    typer.secho("All 8 slots erased.", fg=typer.colors.GREEN)


@app.command("send-animation")
def send_animation(
    rule: Annotated[int, typer.Option("--rule", "-r", help="Wolfram rule (0-255)")] = 90,
    frames: Annotated[int, typer.Option("--frames", "-f", help="Number of frames (max 91)")] = 20,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    speed: Annotated[int, typer.Option("--speed", "-s", min=1, max=8)] = 4,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Standalone] Upload Wolfram CA animation — device loops without USB."""
    from .device import BadgeDevice, WIDTH, HEIGHT
    from .graphics.automata import wolfram_frames

    gen = wolfram_frames(WIDTH, HEIGHT, rule)
    frame_list = [next(gen) for _ in range(min(frames, 91))]

    device = _open_device(emulate)
    with device:
        device.send_animation(frame_list, speed=speed, brightness=brightness)
    typer.secho(f"Uploaded {len(frame_list)} frames (rule {rule})", fg=typer.colors.GREEN)


# ---------------------------------------------------------------------------
# Live commands
# ---------------------------------------------------------------------------

@live_app.command("wolfram")
def live_wolfram(
    rule: Annotated[int, typer.Option("--rule", "-r", help="Wolfram rule (0-255)")] = 90,
    fps: Annotated[float, typer.Option("--fps")] = 10.0,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Live] Stream Wolfram CA frames. Ctrl-C to stop."""
    from .device import WIDTH, HEIGHT
    from .graphics.automata import wolfram_frames

    typer.echo(f"Streaming rule {rule} at {fps} fps — Ctrl-C to stop")
    device = _open_device(emulate)
    with device:
        device.stream(wolfram_frames(WIDTH, HEIGHT, rule), fps=fps, brightness=brightness)


@app.command("send-wolfram-h")
def send_wolfram_h(
    rule: Annotated[int, typer.Option("--rule", "-r", help="Wolfram rule (0-255)")] = 30,
    frames: Annotated[int, typer.Option("--frames", "-f", help="Number of frames (max ~41)")] = 20,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    speed: Annotated[int, typer.Option("--speed", "-s", min=1, max=8)] = 4,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Standalone] Upload horizontal-scroll Wolfram CA animation — device loops without USB."""
    from .device import BadgeDevice, WIDTH, HEIGHT
    from .graphics.automata import wolfram_frames_horiz

    gen = wolfram_frames_horiz(WIDTH, HEIGHT, rule)
    frame_list = [next(gen) for _ in range(min(frames, 91))]

    device = _open_device(emulate)
    with device:
        device.send_animation(frame_list, speed=speed, brightness=brightness)
    typer.secho(f"Uploaded {len(frame_list)} frames (rule {rule})", fg=typer.colors.GREEN)


_CPM_COLS: list[int] = [
    # C  (7 wide, 9px tall, 1px top/bottom margin)  bit0=row0(top)
    0x3FE, 0x3FE, 0x306, 0x306, 0x306, 0x306, 0x306,
    # gap
    0x000,
    # P  (7 wide, 9px tall)
    0x3FE, 0x3FE, 0x066, 0x066, 0x066, 0x07E, 0x018,
    # gap
    0x000,
    # M  (7 wide, 9px tall)
    0x3FE, 0x3FE, 0x01C, 0x018, 0x01C, 0x3FE, 0x3FE,
]

_DEFAULT_RULES = [182, 30, 90, 110, 126, 150, 73, 45]


def _cpm_mask(width: int, height: int, offset: int | None = None) -> list[list[bool]]:
    mask = [[False] * height for _ in range(width)]
    start = ((width - len(_CPM_COLS)) // 2) if offset is None else offset
    for i, col_val in enumerate(_CPM_COLS):
        x = start + i
        if 0 <= x < width:
            for row in range(height):
                if (col_val >> row) & 1:
                    mask[x][row] = True
    return mask


def _apply_mask(frame: list[list[bool]], mask: list[list[bool]]) -> list[list[bool]]:
    return [
        [frame[c][r] and not mask[c][r] for r in range(len(frame[0]))]
        for c in range(len(frame))
    ]


@app.command("send-cpm")
def send_cpm(
    frames: Annotated[int, typer.Option("--frames", "-f", help="Frames per slot (max 56 with 8 slots)")] = 30,
    speed: Annotated[int, typer.Option("--speed", "-s", min=1, max=8)] = 4,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    offset: Annotated[int, typer.Option("--offset", "-o", help="CPM start column (default: centered)")] = -1,
    antiscroll: Annotated[int, typer.Option("--antiscroll", "-a", min=0, max=44,
        help="Counter-scroll rate 0..44. 0=CPM scrolls with CA; 44=fully counter-scrolled (mask phase frozen)")] = 0,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Standalone] CPM negative font over 8 different scrolling Wolfram CA rules.

    --antiscroll shifts the mask phase backward: 0=moves with CA, ~40=nearly stationary CPM.
    """
    from .device import BadgeDevice, WIDTH, HEIGHT
    from .encoder import MessageConfig
    from .graphics.automata import wolfram_frames_horiz

    n = min(frames, 91)
    mask = _cpm_mask(WIDTH, HEIGHT, offset=None if offset < 0 else offset)

    slots: list[MessageConfig] = []
    for rule in _DEFAULT_RULES:
        gen = wolfram_frames_horiz(WIDTH, HEIGHT, rule)
        raw = [next(gen) for _ in range(n)]
        bitmap: list[list[bool]] = []
        for frame in raw:
            bitmap.extend(frame)
        # antiscroll shifts mask phase backward: mask_col = (c - c*antiscroll//44) % 44
        # 0 = scrolls with CA; higher = slower apparent CPM motion
        bitmap = [
            [bitmap[c][r] and not mask[(c - c * antiscroll // WIDTH) % WIDTH][r] for r in range(HEIGHT)]
            for c in range(len(bitmap))
        ]
        slots.append(MessageConfig(
            bitmap_columns=bitmap,
            mode=DisplayMode.ANIMATION,
            speed=speed,
            enabled=True,
        ))

    device = _open_device(emulate)
    with device:
        device._upload_slots(slots, brightness=brightness)
    typer.secho(f"CPM uploaded: 8 rules {_DEFAULT_RULES}, {n} frames each", fg=typer.colors.GREEN)


@live_app.command("wolfram-h")
def live_wolfram_h(
    rule: Annotated[int, typer.Option("--rule", "-r", help="Wolfram rule (0-255)")] = 30,
    fps: Annotated[float, typer.Option("--fps")] = 10.0,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Live] Stream Wolfram CA scrolling left-to-right. Ctrl-C to stop."""
    from .device import WIDTH, HEIGHT
    from .graphics.automata import wolfram_frames_horiz

    typer.echo(f"Streaming rule {rule} horizontal at {fps} fps — Ctrl-C to stop")
    device = _open_device(emulate)
    with device:
        device.stream(wolfram_frames_horiz(WIDTH, HEIGHT, rule), fps=fps, brightness=brightness)


@live_app.command("life")
def live_life(
    fps: Annotated[float, typer.Option("--fps")] = 5.0,
    density: Annotated[float, typer.Option("--density", "-d", help="Initial cell density (0-1)")] = 0.3,
    brightness: Annotated[Brightness, typer.Option("--brightness", "-b")] = Brightness.PCT_100,
    emulate: Annotated[bool, typer.Option("--emulate", "-e")] = False,
) -> None:
    """[Live] Stream Game of Life frames. Ctrl-C to stop."""
    from .device import WIDTH, HEIGHT
    from .graphics.automata import life_frames

    typer.echo(f"Streaming Game of Life at {fps} fps — Ctrl-C to stop")
    device = _open_device(emulate)
    with device:
        device.stream(life_frames(WIDTH, HEIGHT, density=density), fps=fps, brightness=brightness)


# ---------------------------------------------------------------------------
# Simulator
# ---------------------------------------------------------------------------

def _render_frame(bitmap: list[list[bool]], label: str = "") -> None:
    width = len(bitmap)
    height = len(bitmap[0]) if bitmap else 0
    if label:
        typer.echo(f"--- {label} ---")
    typer.echo("+" + "-" * width + "+")
    for row in range(height):
        line = "".join("#" if bitmap[col][row] else "." for col in range(width))
        typer.echo("|" + line + "|")
    typer.echo("+" + "-" * width + "+")


@app.command("simulate")
def simulate(
    rule: Annotated[int, typer.Option("--rule", "-r")] = 30,
    frames: Annotated[int, typer.Option("--frames", "-f")] = 5,
    horiz: Annotated[bool, typer.Option("--horiz", "-h")] = True,
    cpm: Annotated[bool, typer.Option("--cpm")] = False,
    scroll: Annotated[bool, typer.Option("--scroll")] = False,
    tick: Annotated[int, typer.Option("--tick", "-t", help="Pixels per tick (1=pixel scroll)")] = 1,
    windows: Annotated[int, typer.Option("--windows", "-w", help="Number of scroll windows to show")] = 8,
    antiscroll: Annotated[int, typer.Option("--antiscroll", "-a", min=0, max=44)] = 0,
) -> None:
    """Render Wolfram CA frames in the terminal (no device needed).

    --scroll --tick N: show successive display windows N pixels apart.
    --antiscroll: counter-scroll mask rate (0=with CA, ~40=near-stationary).
    """
    from .device import WIDTH, HEIGHT
    from .graphics.automata import wolfram_frames, wolfram_frames_horiz

    gen = wolfram_frames_horiz(WIDTH, HEIGHT, rule) if horiz else wolfram_frames(WIDTH, HEIGHT, rule)
    mask = _cpm_mask(WIDTH, HEIGHT) if cpm else None

    if scroll:
        raw = [next(gen) for _ in range(frames)]
        bitmap: list[list[bool]] = []
        for frame in raw:
            bitmap.extend(frame)
        if mask:
            bitmap = [
                [bitmap[c][r] and not mask[(c - c * antiscroll // WIDTH) % WIDTH][r] for r in range(HEIGHT)]
                for c in range(len(bitmap))
            ]
        total = len(bitmap)
        for w in range(windows):
            start = w * tick
            end = start + WIDTH
            if end > total:
                break
            window = bitmap[start:end]
            _render_frame(window, label=f"rule {rule} tick={tick} pos={start}")
    else:
        for i in range(frames):
            frame = next(gen)
            if mask:
                frame = _apply_mask(frame, mask)
            _render_frame(frame, label=f"rule {rule} frame {i+1}/{frames}")


# ---------------------------------------------------------------------------
# Info
# ---------------------------------------------------------------------------

@app.command()
def info() -> None:
    """Show connected device info."""
    import usb.core
    import usb.util
    import usb.backend.libusb1

    if sys.platform == "win32":
        from libusb._platform import DLL_PATH as _dll
        backend = usb.backend.libusb1.get_backend(find_library=lambda x: _dll)
    else:
        backend = None

    from .hid_transport import VID, PID
    dev = usb.core.find(idVendor=VID, idProduct=PID, backend=backend)
    if dev is None:
        typer.secho("No device found (0416:5020)", fg=typer.colors.RED)
        raise typer.Exit(1)

    typer.echo(f"Device:  {dev.idVendor:04x}:{dev.idProduct:04x}")
    try:
        typer.echo(f"Product: {usb.util.get_string(dev, dev.iProduct)}")
        typer.echo(f"Vendor:  {usb.util.get_string(dev, dev.iManufacturer)}")
    except Exception:
        pass


if __name__ == "__main__":
    app()
