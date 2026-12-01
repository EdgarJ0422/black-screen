"""Draw the app icons: a black panel with a thin gray edge and a crescent. Needs Pillow."""
from pathlib import Path
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parent.parent
S = 1024


def moon(d, r):
    c = S // 2
    d.ellipse([c - r, c - r, c + r, c + r], fill=(225, 228, 235, 255))
    k = int(r * 0.45)
    d.ellipse([c - r + k, c - r - k // 2, c + r + k, c + r - k // 2], fill=(0, 0, 0, 255))


def rounded():
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([24, 24, S - 24, S - 24], 200, fill=(0, 0, 0, 255),
                        outline=(95, 100, 110, 255), width=36)
    moon(d, 250)
    return im


def full_bleed():  # Maskable and Apple icons must be opaque to the edges.
    im = Image.new("RGBA", (S, S), (0, 0, 0, 255))
    moon(ImageDraw.Draw(im), 230)
    return im


def save(im, name, px):
    out = ROOT / "docs/icons"
    out.mkdir(parents=True, exist_ok=True)
    im.resize((px, px), Image.LANCZOS).save(out / name)


r, f = rounded(), full_bleed()
r.save(ROOT / "assets/icon.ico", sizes=[(n, n) for n in (16, 24, 32, 48, 64, 128, 256)])
save(r, "icon-192.png", 192)
save(r, "icon-512.png", 512)
save(f, "maskable-512.png", 512)
save(f.convert("RGB"), "apple-touch-icon.png", 180)
