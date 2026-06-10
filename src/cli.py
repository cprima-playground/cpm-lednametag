"""Command-line interface for LED name tag control."""

from typing import Annotated, Optional

import typer

from .config import config
from .profiles import list_profiles, load_profile
from .service import DisplayMode, LEDNameTagService, Message

app = typer.Typer(
    name="lednametag",
    help="Control LED name tags from the command line.",
    no_args_is_help=True,
)


@app.callback()
def main(
    profile: Annotated[
        Optional[str],
        typer.Option("--profile", "-p", help="Device profile name"),
    ] = None,
    brightness: Annotated[
        Optional[int],
        typer.Option("--brightness", "-b", help="Brightness level (0-3)"),
    ] = None,
    speed: Annotated[
        Optional[int],
        typer.Option("--speed", "-s", help="Scroll speed (1-8)"),
    ] = None,
) -> None:
    """LED Name Tag CLI."""
    config.apply_args(
        device_profile=profile,
        display_brightness=brightness,
        display_speed=speed,
    )


@app.command()
def send(
    text: Annotated[str, typer.Argument(help="Text to display")],
    slot: Annotated[int, typer.Option("--slot", "-n", help="Message slot (0-7)")] = 0,
    mode: Annotated[
        DisplayMode, typer.Option("--mode", "-m", help="Display mode")
    ] = DisplayMode.SCROLL_LEFT,
    emulate: Annotated[
        bool, typer.Option("--emulate", "-e", help="Use emulator instead of hardware")
    ] = False,
) -> None:
    """Send text message to the badge."""
    profile_name = config.device["profile"]

    service = LEDNameTagService(profile_name=profile_name, use_emulator=emulate)

    if not service.connect():
        typer.secho("Failed to connect to device", fg=typer.colors.RED, err=True)
        raise typer.Exit(1)

    try:
        message = Message(
            text=text,
            slot=slot,
            mode=mode,
            speed=config.display["speed"],
            brightness=config.display["brightness"],
        )
        service.send_message(message)
        typer.secho(f"Sent: {text}", fg=typer.colors.GREEN)
    finally:
        service.disconnect()


@app.command()
def status(
    emulate: Annotated[
        bool, typer.Option("--emulate", "-e", help="Use emulator instead of hardware")
    ] = False,
) -> None:
    """Show device status."""
    profile_name = config.device["profile"]

    service = LEDNameTagService(profile_name=profile_name, use_emulator=emulate)
    service.connect()

    status = service.get_status()

    typer.echo(f"Profile:   {status.profile_name}")
    typer.echo(f"Device:    {status.vid:04x}:{status.pid:04x}")
    typer.echo(f"Display:   {status.width}x{status.height}")
    typer.echo(f"Connected: {status.connected}")

    service.disconnect()


@app.command("list-profiles")
def list_profiles_cmd() -> None:
    """List available device profiles."""
    profiles = list_profiles()

    if not profiles:
        typer.echo("No profiles found")
        return

    for name in profiles:
        profile = load_profile(name)
        typer.echo(
            f"  {name}: {profile.device.name} "
            f"({profile.display.width}x{profile.display.height})"
        )


@app.command("show-profile")
def show_profile(
    name: Annotated[str, typer.Argument(help="Profile name")],
) -> None:
    """Show details of a device profile."""
    try:
        profile = load_profile(name)
    except FileNotFoundError:
        typer.secho(f"Profile '{name}' not found", fg=typer.colors.RED, err=True)
        raise typer.Exit(1)

    typer.echo(f"[device]")
    typer.echo(f"  name: {profile.device.name}")
    typer.echo(f"  vid:  0x{profile.device.vid:04x}")
    typer.echo(f"  pid:  0x{profile.device.pid:04x}")
    typer.echo(f"  chip: {profile.device.chip}")
    typer.echo()
    typer.echo(f"[display]")
    typer.echo(f"  size:   {profile.display.width}x{profile.display.height}")
    typer.echo(f"  colors: {profile.display.colors}")
    typer.echo()
    typer.echo(f"[protocol]")
    typer.echo(f"  packet_size:   {profile.protocol.packet_size}")
    typer.echo(f"  endpoint_out:  0x{profile.protocol.endpoint_out:02x}")
    typer.echo(f"  endpoint_in:   0x{profile.protocol.endpoint_in:02x}")
    typer.echo(f"  message_slots: {profile.protocol.message_slots}")
    typer.echo()
    typer.echo(f"[capabilities]")
    typer.echo(f"  brightness: 0-{profile.capabilities.brightness_levels - 1}")
    typer.echo(f"  speed:      1-{profile.capabilities.speed_levels}")
    typer.echo(f"  modes:      {', '.join(profile.capabilities.modes)}")


@app.command()
def serve(
    host: Annotated[
        str, typer.Option("--host", "-h", help="Host to bind to")
    ] = "127.0.0.1",
    port: Annotated[int, typer.Option("--port", "-p", help="Port to bind to")] = 8000,
    emulate: Annotated[
        bool, typer.Option("--emulate", "-e", help="Use emulator instead of hardware")
    ] = False,
) -> None:
    """Start the web server."""
    import uvicorn

    from .app import create_app

    app = create_app(use_emulator=emulate)
    uvicorn.run(app, host=host, port=port)


if __name__ == "__main__":
    app()
