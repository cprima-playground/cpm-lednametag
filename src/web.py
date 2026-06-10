"""FastAPI HTML pages router for LED name tag web control panel."""

from fastapi import APIRouter, Request
from fastapi.responses import HTMLResponse

router = APIRouter(tags=["web"])

# Simple inline templates (can be moved to Jinja2 templates later)


def base_template(title: str, content: str) -> str:
    """Base HTML template."""
    return f"""<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>{title} - LED Name Tag</title>
    <style>
        * {{ box-sizing: border-box; }}
        body {{
            font-family: -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif;
            background: #1a1a2e;
            color: #eee;
            margin: 0;
            padding: 20px;
        }}
        .container {{ max-width: 800px; margin: 0 auto; }}
        h1 {{ color: #ff6b6b; }}
        .card {{
            background: #16213e;
            border-radius: 8px;
            padding: 20px;
            margin: 20px 0;
        }}
        label {{ display: block; margin: 10px 0 5px; color: #aaa; }}
        input, select, textarea {{
            width: 100%;
            padding: 10px;
            border: 1px solid #333;
            border-radius: 4px;
            background: #0f0f23;
            color: #eee;
            font-size: 16px;
        }}
        button {{
            background: #ff6b6b;
            color: white;
            border: none;
            padding: 12px 24px;
            border-radius: 4px;
            cursor: pointer;
            font-size: 16px;
            margin-top: 10px;
        }}
        button:hover {{ background: #ee5a5a; }}
        button.secondary {{
            background: #4a4a6a;
        }}
        button.secondary:hover {{ background: #5a5a7a; }}
        .led-matrix {{
            display: grid;
            gap: 2px;
            background: #000;
            padding: 10px;
            border-radius: 8px;
            width: fit-content;
            margin: 20px auto;
        }}
        .led {{
            width: 12px;
            height: 12px;
            border-radius: 50%;
            background: #330000;
        }}
        .led.on {{
            background: #ff0000;
            box-shadow: 0 0 8px #ff0000;
        }}
        .status {{
            display: inline-block;
            padding: 4px 12px;
            border-radius: 12px;
            font-size: 14px;
        }}
        .status.connected {{ background: #2a5a2a; color: #6f6; }}
        .status.disconnected {{ background: #5a2a2a; color: #f66; }}
        .controls {{ display: flex; gap: 10px; flex-wrap: wrap; }}
        .slider-container {{ display: flex; align-items: center; gap: 10px; }}
        .slider-value {{ min-width: 30px; text-align: center; }}
        nav {{ margin-bottom: 20px; }}
        nav a {{
            color: #ff6b6b;
            text-decoration: none;
            margin-right: 20px;
        }}
        nav a:hover {{ text-decoration: underline; }}
        .packets {{
            font-family: monospace;
            font-size: 12px;
            background: #0f0f23;
            padding: 10px;
            border-radius: 4px;
            max-height: 200px;
            overflow-y: auto;
        }}
        .packet {{ margin: 2px 0; word-break: break-all; }}
    </style>
</head>
<body>
    <div class="container">
        <nav>
            <a href="/">Home</a>
            <a href="/panel">Control Panel</a>
            <a href="/emulator">Emulator</a>
        </nav>
        {content}
    </div>
</body>
</html>"""


@router.get("/", response_class=HTMLResponse)
async def home() -> str:
    """Home page."""
    content = """
        <h1>LED Name Tag Controller</h1>
        <div class="card">
            <h2>Welcome</h2>
            <p>Control your LED name tag from the web.</p>
            <div class="controls">
                <a href="/panel"><button>Control Panel</button></a>
                <a href="/emulator"><button class="secondary">Emulator</button></a>
            </div>
        </div>
        <div class="card">
            <h2>API</h2>
            <p>REST API available at <code>/api</code></p>
            <p><a href="/docs">OpenAPI Documentation</a></p>
        </div>
    """
    return base_template("Home", content)


@router.get("/panel", response_class=HTMLResponse)
async def control_panel() -> str:
    """Control panel page."""
    content = """
        <h1>Control Panel</h1>
        <div class="card">
            <h2>Device Status</h2>
            <p>Status: <span id="status" class="status disconnected">Disconnected</span></p>
            <p>Profile: <span id="profile">-</span></p>
            <p>Display: <span id="display-size">-</span></p>
            <div class="controls">
                <button onclick="connect()">Connect</button>
                <button onclick="disconnect()" class="secondary">Disconnect</button>
            </div>
        </div>

        <div class="card">
            <h2>Send Message</h2>
            <label for="text">Text</label>
            <input type="text" id="text" placeholder="Hello World" maxlength="255">

            <label for="slot">Message Slot</label>
            <select id="slot">
                <option value="0">Slot 0</option>
                <option value="1">Slot 1</option>
                <option value="2">Slot 2</option>
                <option value="3">Slot 3</option>
                <option value="4">Slot 4</option>
                <option value="5">Slot 5</option>
                <option value="6">Slot 6</option>
                <option value="7">Slot 7</option>
            </select>

            <label for="mode">Display Mode</label>
            <select id="mode">
                <option value="scroll_left">Scroll Left</option>
                <option value="scroll_right">Scroll Right</option>
                <option value="scroll_up">Scroll Up</option>
                <option value="scroll_down">Scroll Down</option>
                <option value="static">Static</option>
                <option value="flash">Flash</option>
            </select>

            <label for="speed">Speed</label>
            <div class="slider-container">
                <input type="range" id="speed" min="1" max="8" value="4">
                <span class="slider-value" id="speed-value">4</span>
            </div>

            <label for="brightness">Brightness</label>
            <div class="slider-container">
                <input type="range" id="brightness" min="0" max="3" value="3">
                <span class="slider-value" id="brightness-value">3</span>
            </div>

            <button onclick="sendMessage()">Send</button>
        </div>

        <script>
            const speedSlider = document.getElementById('speed');
            const brightnessSlider = document.getElementById('brightness');
            speedSlider.oninput = () => document.getElementById('speed-value').textContent = speedSlider.value;
            brightnessSlider.oninput = () => document.getElementById('brightness-value').textContent = brightnessSlider.value;

            async function updateStatus() {
                try {
                    const resp = await fetch('/api/status');
                    const data = await resp.json();
                    const statusEl = document.getElementById('status');
                    statusEl.textContent = data.connected ? 'Connected' : 'Disconnected';
                    statusEl.className = 'status ' + (data.connected ? 'connected' : 'disconnected');
                    document.getElementById('profile').textContent = data.profile_name;
                    document.getElementById('display-size').textContent = `${data.width}x${data.height}`;
                } catch (e) {
                    console.error(e);
                }
            }

            async function connect() {
                await fetch('/api/connect', { method: 'POST' });
                updateStatus();
            }

            async function disconnect() {
                await fetch('/api/disconnect', { method: 'POST' });
                updateStatus();
            }

            async function sendMessage() {
                const payload = {
                    text: document.getElementById('text').value,
                    slot: parseInt(document.getElementById('slot').value),
                    mode: document.getElementById('mode').value,
                    speed: parseInt(document.getElementById('speed').value),
                    brightness: parseInt(document.getElementById('brightness').value),
                };
                const resp = await fetch('/api/send', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload),
                });
                const data = await resp.json();
                alert(data.message || data.detail);
            }

            updateStatus();
            setInterval(updateStatus, 5000);
        </script>
    """
    return base_template("Control Panel", content)


@router.get("/emulator", response_class=HTMLResponse)
async def emulator_page() -> str:
    """Emulator page with LED matrix visualization."""
    content = """
        <h1>LED Matrix Emulator</h1>
        <div class="card">
            <h2>Display Preview</h2>
            <div id="led-matrix" class="led-matrix"></div>
            <div class="controls">
                <button onclick="refreshDisplay()">Refresh</button>
                <button onclick="clearEmulator()" class="secondary">Clear</button>
            </div>
        </div>

        <div class="card">
            <h2>Quick Send</h2>
            <input type="text" id="quick-text" placeholder="Type message...">
            <button onclick="quickSend()">Send to Emulator</button>
        </div>

        <div class="card">
            <h2>Sent Packets</h2>
            <div id="packets" class="packets"></div>
        </div>

        <script>
            let width = 44;
            let height = 11;

            function createMatrix() {
                const matrix = document.getElementById('led-matrix');
                matrix.innerHTML = '';
                matrix.style.gridTemplateColumns = `repeat(${width}, 12px)`;
                for (let y = 0; y < height; y++) {
                    for (let x = 0; x < width; x++) {
                        const led = document.createElement('div');
                        led.className = 'led';
                        led.id = `led-${x}-${y}`;
                        matrix.appendChild(led);
                    }
                }
            }

            async function refreshDisplay() {
                try {
                    const resp = await fetch('/api/emulator/state');
                    const data = await resp.json();
                    width = data.width;
                    height = data.height;
                    createMatrix();

                    for (let y = 0; y < data.pixels.length; y++) {
                        for (let x = 0; x < data.pixels[y].length; x++) {
                            const led = document.getElementById(`led-${x}-${y}`);
                            if (led) {
                                led.className = 'led' + (data.pixels[y][x] ? ' on' : '');
                            }
                        }
                    }

                    const packetsEl = document.getElementById('packets');
                    packetsEl.innerHTML = data.packets.map(p => `<div class="packet">${p}</div>`).join('');
                } catch (e) {
                    console.error(e);
                }
            }

            async function clearEmulator() {
                await fetch('/api/emulator/clear', { method: 'POST' });
                refreshDisplay();
            }

            async function quickSend() {
                const text = document.getElementById('quick-text').value;
                await fetch('/api/connect', { method: 'POST' });
                await fetch('/api/send', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ text, slot: 0, mode: 'scroll_left', speed: 4, brightness: 3 }),
                });
                refreshDisplay();
            }

            createMatrix();
            refreshDisplay();
        </script>
    """
    return base_template("Emulator", content)
