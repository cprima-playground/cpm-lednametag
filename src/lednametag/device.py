"""High-level device API.

Two operation modes:
  Standalone — upload content once; device stores and plays back autonomously.
  Live       — host pushes Freeze frames continuously over USB.
"""

import time
from collections.abc import Iterator

from .encoder import MessageConfig, encode_transmission
from .graphics.bitmap import Bitmap
from .hid_transport import EmulatorTransport, HIDTransport
from .protocol import Brightness, DisplayMode, MESSAGE_SLOTS
from .transport import BaseTransport

WIDTH = 44
HEIGHT = 11


class BadgeDevice:

    def __init__(self, transport: BaseTransport | None = None) -> None:
        self._transport = transport or HIDTransport()

    @classmethod
    def emulated(cls) -> "BadgeDevice":
        return cls(transport=EmulatorTransport())

    def open(self) -> bool:
        return self._transport.open()

    def close(self) -> None:
        self._transport.close()

    def __enter__(self) -> "BadgeDevice":
        self.open()
        return self

    def __exit__(self, *_) -> None:
        self.close()

    # ------------------------------------------------------------------
    # Standalone mode — device stores, plays back without USB
    # ------------------------------------------------------------------

    def erase(self, brightness: Brightness = Brightness.PCT_100) -> None:
        """Clear all 8 device slots and leave only slot 0 active (blank)."""
        blank: Bitmap = [[False] * HEIGHT]
        # Pass 1: overwrite every slot with valid blank data to purge old stored content
        self._upload_slots(
            [MessageConfig(bitmap_columns=blank, mode=DisplayMode.FREEZE, speed=1, enabled=True)
             for _ in range(MESSAGE_SLOTS)],
            brightness=brightness,
        )
        # Pass 2: disable slots 1-7 so device plays only slot 0 (no cycling)
        self._upload_slots(
            _single_slot(blank, mode=DisplayMode.FREEZE, speed=1, slot=0),
            brightness=brightness,
        )

    def send(
        self,
        text: str = "",
        *,
        mode: DisplayMode = DisplayMode.LEFT,
        speed: int = 4,
        brightness: Brightness = Brightness.PCT_100,
        flash: bool = False,
        slot: int = 0,
    ) -> None:
        """Upload text message to device memory (standalone playback)."""
        from .fonts import render_text

        bitmap = render_text(text, height=HEIGHT)
        self._upload_slots(
            _single_slot(bitmap, mode=mode, speed=speed, flash=flash, slot=slot),
            brightness=brightness,
        )

    def send_bitmap(
        self,
        bitmap: Bitmap,
        *,
        mode: DisplayMode = DisplayMode.FREEZE,
        speed: int = 4,
        brightness: Brightness = Brightness.PCT_100,
        slot: int = 0,
    ) -> None:
        """Upload a bitmap to device memory (standalone playback)."""
        self._upload_slots(
            _single_slot(bitmap, mode=mode, speed=speed, slot=slot),
            brightness=brightness,
        )

    def send_animation(
        self,
        frames: list[Bitmap],
        *,
        speed: int = 4,
        brightness: Brightness = Brightness.PCT_100,
        slot: int = 0,
    ) -> None:
        """Upload a sequence of frames as Animation mode (standalone looping).

        Max ~41 frames at 44×11 resolution due to 2560-byte device limit per slot.
        """
        combined = _concat_frames(frames, HEIGHT)
        self._upload_slots(
            _single_slot(combined, mode=DisplayMode.ANIMATION, speed=speed, slot=slot),
            brightness=brightness,
        )

    # ------------------------------------------------------------------
    # Live mode — host streams frames continuously via USB
    # ------------------------------------------------------------------

    def stream(
        self,
        frames: Iterator[Bitmap],
        *,
        fps: float = 10.0,
        brightness: Brightness = Brightness.PCT_100,
    ) -> None:
        """Push frames from an iterator to the display in real time.

        Runs until the iterator is exhausted or KeyboardInterrupt.
        Each frame is sent as a single-slot Freeze message.
        """
        interval = 1.0 / fps
        try:
            for bitmap in frames:
                t0 = time.monotonic()
                self._upload_slots(
                    _single_slot(bitmap, mode=DisplayMode.FREEZE, speed=1, slot=0),
                    brightness=brightness,
                )
                elapsed = time.monotonic() - t0
                remaining = interval - elapsed
                if remaining > 0:
                    time.sleep(remaining)
        except KeyboardInterrupt:
            pass

    # ------------------------------------------------------------------
    # Internal
    # ------------------------------------------------------------------

    def _upload_slots(
        self,
        slots: list[MessageConfig],
        brightness: Brightness = Brightness.PCT_100,
    ) -> None:
        payloads = encode_transmission(slots, brightness=brightness, display_height=HEIGHT)
        for payload in payloads:
            self._transport.write(payload)


def _single_slot(
    bitmap: Bitmap,
    *,
    mode: DisplayMode,
    speed: int,
    flash: bool = False,
    slot: int = 0,
) -> list[MessageConfig]:
    slots = [MessageConfig(enabled=False) for _ in range(8)]
    slots[slot] = MessageConfig(bitmap_columns=bitmap, mode=mode, speed=speed, blink=flash, enabled=True)
    return slots


def _concat_frames(frames: list[Bitmap], height: int) -> Bitmap:
    """Concatenate animation frames horizontally into one wide bitmap."""
    result: Bitmap = []
    for frame in frames:
        result.extend(frame)
        # 1-column blank separator between frames
        result.append([False] * height)
    return result
