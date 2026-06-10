"""Configuration management with hierarchy: file < envvar < args."""

import os
from pathlib import Path
from typing import Any

import tomllib

DEFAULT_CONFIG_PATHS = [
    Path("lednametag.toml"),
    Path.home() / ".config" / "lednametag" / "config.toml",
]

ENV_PREFIX = "LEDNAMETAG_"

DEFAULTS = {
    "device": {
        "profile": "44x11",
        "vid": 0x0416,
        "pid": 0x5020,
    },
    "display": {
        "brightness": 3,  # 0-3
        "speed": 4,  # 1-8
        "mode": "scroll_left",  # scroll_left, scroll_right, scroll_up, scroll_down, static, flash, etc.
    },
    "server": {
        "host": "127.0.0.1",
        "port": 8000,
    },
}


class Config:
    """Configuration with file < envvar < args hierarchy."""

    def __init__(self) -> None:
        self._config: dict[str, Any] = {}
        self._load_defaults()
        self._load_file()
        self._load_env()

    def _load_defaults(self) -> None:
        """Load default configuration."""
        self._config = _deep_copy(DEFAULTS)

    def _load_file(self, path: Path | None = None) -> None:
        """Load configuration from TOML file."""
        if path and path.exists():
            self._merge_file(path)
            return

        for config_path in DEFAULT_CONFIG_PATHS:
            if config_path.exists():
                self._merge_file(config_path)
                return

    def _merge_file(self, path: Path) -> None:
        """Merge TOML file into config."""
        with open(path, "rb") as f:
            file_config = tomllib.load(f)
        self._config = _deep_merge(self._config, file_config)

    def _load_env(self) -> None:
        """Load configuration from environment variables."""
        for key, value in os.environ.items():
            if key.startswith(ENV_PREFIX):
                config_key = key[len(ENV_PREFIX) :].lower()
                self._set_nested(config_key, value)

    def _set_nested(self, key: str, value: str) -> None:
        """Set nested config value from flat key (e.g., 'device_vid')."""
        parts = key.split("_", 1)
        if len(parts) == 2 and parts[0] in self._config:
            section, subkey = parts
            if subkey in self._config[section]:
                self._config[section][subkey] = _convert_type(
                    value, type(self._config[section][subkey])
                )

    def apply_args(self, **kwargs: Any) -> None:
        """Apply CLI arguments (highest priority)."""
        for key, value in kwargs.items():
            if value is None:
                continue
            parts = key.split("_", 1)
            if len(parts) == 2 and parts[0] in self._config:
                section, subkey = parts
                if subkey in self._config[section]:
                    self._config[section][subkey] = value
            elif key in self._config:
                self._config[key] = value

    def get(self, section: str, key: str | None = None) -> Any:
        """Get configuration value."""
        if key is None:
            return self._config.get(section)
        return self._config.get(section, {}).get(key)

    @property
    def device(self) -> dict[str, Any]:
        return self._config["device"]

    @property
    def display(self) -> dict[str, Any]:
        return self._config["display"]

    @property
    def server(self) -> dict[str, Any]:
        return self._config["server"]


def _deep_copy(d: dict) -> dict:
    """Deep copy a dict."""
    return {k: _deep_copy(v) if isinstance(v, dict) else v for k, v in d.items()}


def _deep_merge(base: dict, override: dict) -> dict:
    """Deep merge two dicts, override wins."""
    result = _deep_copy(base)
    for key, value in override.items():
        if key in result and isinstance(result[key], dict) and isinstance(value, dict):
            result[key] = _deep_merge(result[key], value)
        else:
            result[key] = value
    return result


def _convert_type(value: str, target_type: type) -> Any:
    """Convert string value to target type."""
    if target_type == bool:
        return value.lower() in ("true", "1", "yes")
    if target_type == int:
        if value.startswith("0x"):
            return int(value, 16)
        return int(value)
    return value


# Global config instance
config = Config()
