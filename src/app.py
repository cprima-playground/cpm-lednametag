"""FastAPI application entry point."""

from contextlib import asynccontextmanager

from fastapi import FastAPI
from fastapi.staticfiles import StaticFiles

from . import api, web
from .config import config
from .service import LEDNameTagService


def create_app(use_emulator: bool = False) -> FastAPI:
    """Create and configure the FastAPI application."""

    service: LEDNameTagService | None = None

    @asynccontextmanager
    async def lifespan(app: FastAPI):
        """Application lifespan handler."""
        nonlocal service
        profile_name = config.device["profile"]
        service = LEDNameTagService(
            profile_name=profile_name,
            use_emulator=use_emulator,
        )
        api.set_service(service)
        yield
        if service.driver.is_connected():
            service.disconnect()

    app = FastAPI(
        title="LED Name Tag Controller",
        description="Control LED name tags via REST API and web interface.",
        version="0.1.0",
        lifespan=lifespan,
    )

    # Include routers
    app.include_router(api.router)
    app.include_router(web.router)

    return app


# Default app instance for uvicorn
app = create_app(use_emulator=True)
