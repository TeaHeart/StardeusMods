"""Split transparent three-view PNGs and export numbered body poses."""

import argparse
import sys
from pathlib import Path

import cv2
import numpy as np
from PIL import Image, ImageOps

ROOT = Path(__file__).resolve().parent
SUFFIXES = ("D", "L", "U")  # Left to right: front, side, back.
MIN_LONG_EDGE = 800
CANVAS_SIZE = 1024
OUTPUT_SIZE = (256, 256)

# Positions determine body numbers. Append new files; do not reorder or remove entries.
BODY_ORDER = [
    "claude.png",
    "deepseek.png",
    "doubao.png",
    "gemini.png",
    "glm.png",
    "grok.png",
    "kimi.png",
    "qwen.png",
]


def split_views(image: Image.Image) -> list[Image.Image]:
    rgba = image.convert("RGBA")
    alpha = np.asarray(rgba.getchannel("A"))
    if alpha.min() > 0:
        raise ValueError("expected a transparent background")

    _, labels, stats, _ = cv2.connectedComponentsWithStats(
        (alpha > 0).astype(np.uint8), connectivity=8
    )
    # Pick the three silhouettes by area, ignoring stray transparent-edge specks.
    components = sorted(
        range(1, len(stats)), key=lambda i: stats[i, cv2.CC_STAT_AREA], reverse=True
    )
    if len(components) < len(SUFFIXES):
        raise ValueError("could not find three separate silhouettes")

    views = []
    for index in sorted(components[: len(SUFFIXES)], key=lambda i: stats[i, cv2.CC_STAT_LEFT]):
        x, y, width, height, _ = map(int, stats[index])
        box = (x, y, x + width, y + height)
        view = rgba.crop(box)
        # Another silhouette may overlap this bounding box horizontally; mask it out.
        in_view = labels[y : y + height, x : x + width] == index
        view.putalpha(Image.fromarray(np.where(in_view, alpha[y : y + height, x : x + width], 0)))
        views.append(view)
    return views


def center_on_canvas(view: Image.Image) -> Image.Image:
    long_edge = max(view.size)
    target = min(CANVAS_SIZE, max(MIN_LONG_EDGE, long_edge))
    if target != long_edge:
        scale = target / long_edge
        size = tuple(max(1, round(edge * scale)) for edge in view.size)
        view = view.resize(size, Image.Resampling.LANCZOS)

    canvas = Image.new("RGBA", (CANVAS_SIZE, CANVAS_SIZE))
    offset = ((CANVAS_SIZE - view.width) // 2, (CANVAS_SIZE - view.height) // 2)
    canvas.paste(view, offset)
    return canvas


def process_body(source: Path, number: int, output: Path) -> None:
    with Image.open(source) as image:
        views = split_views(image)
    prefix = f"[N]Body{number:02d}"
    for suffix, view in zip(SUFFIXES, views, strict=True):
        exported = center_on_canvas(view).resize(OUTPUT_SIZE, Image.Resampling.LANCZOS)
        exported.save(output / f"{prefix}_{suffix}.png")
        if suffix == "L":
            ImageOps.mirror(exported).save(output / f"{prefix}_R.png")
    print(f"{source.name} -> {prefix}: 4 body files")


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", type=Path, default=ROOT / "assets")
    parser.add_argument("--output", type=Path, default=ROOT / "output", help="Final body views directory")
    args = parser.parse_args()
    if not args.input.is_dir():
        parser.error(f"not an input directory: {args.input}")
    if args.input.resolve() == args.output.resolve():
        parser.error("input and output directories must differ")
    sources = []
    for number, filename in enumerate(BODY_ORDER, start=1):
        source = args.input / filename
        if source.is_file():
            sources.append((number, source))
        else:
            print(f"{source}: missing; skipping Body{number:02d}", file=sys.stderr)
    if not sources:
        parser.error(f"no PNG files from BODY_ORDER in {args.input}")

    args.output.mkdir(parents=True, exist_ok=True)
    failed = False
    for number, source in sources:
        try:
            process_body(source, number, args.output)
        except (OSError, ValueError) as exc:
            failed = True
            print(f"{source.name}: {exc}", file=sys.stderr)
    return int(failed)


if __name__ == "__main__":
    raise SystemExit(main())
