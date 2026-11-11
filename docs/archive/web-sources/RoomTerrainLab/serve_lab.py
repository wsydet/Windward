"""Local-only Terrain Studio host, run independently by Windows Task Scheduler."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from logging.handlers import RotatingFileHandler
from pathlib import Path
import json
import logging
import sys

ROOT = Path(__file__).resolve().parent
LOG_DIR = ROOT.parents[2] / ".utmp" / "room-terrain-lab-service"
LOG_DIR.mkdir(parents=True, exist_ok=True)
logger = logging.getLogger("terrain-lab")
logger.setLevel(logging.INFO)
handler = RotatingFileHandler(LOG_DIR / "server.log", maxBytes=1_000_000,
                              backupCount=3, encoding="utf-8")
handler.setFormatter(logging.Formatter("%(asctime)s %(levelname)s %(message)s"))
logger.addHandler(handler)


class Handler(SimpleHTTPRequestHandler):
    def log_message(self, fmt, *args):
        logger.info(fmt, *args)

    def do_GET(self):
        if self.path.split("?", 1)[0] == "/__lab_health":
            data = json.dumps({"service": "windward-terrain-lab", "port": 8794,
                               "root": str(ROOT / "dist")}).encode("utf-8")
            self.send_response(200)
            self.send_header("Content-Type", "application/json; charset=utf-8")
            self.send_header("Cache-Control", "no-store")
            self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            self.wfile.write(data)
            return
        super().do_GET()


def main():
    try:
        with ThreadingHTTPServer(("127.0.0.1", 8794),
                                 partial(Handler, directory=str(ROOT / "dist"))) as server:
            logger.info("Listening on http://127.0.0.1:8794/; root=%s", ROOT / "dist")
            server.serve_forever()
    except Exception:
        logger.exception("Server stopped unexpectedly")
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
