"""Abstract transport interface."""

from abc import ABC, abstractmethod


class BaseTransport(ABC):

    @abstractmethod
    def open(self) -> bool: ...

    @abstractmethod
    def close(self) -> None: ...

    @abstractmethod
    def write(self, data: bytes) -> int: ...

    @abstractmethod
    def is_open(self) -> bool: ...
