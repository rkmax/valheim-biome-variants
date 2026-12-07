"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def shape(pts, color):
    d.polygon(xy(pts), fill=color, outline=INK, width=5 * K)


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

SKY = (64, 86, 112, 255)
GROUND = (66, 96, 74, 255)
ROCK = (168, 180, 198, 255)
SNOW = (246, 248, 252, 255)
NAME = (128, 140, 156, 255)
TEAL = (80, 224, 210, 255)

# minimap square with a mountain in it
d.rounded_rectangle(xy([(46, 22), (210, 160)]), radius=16 * K, fill=SKY)
d.rectangle(xy([(48, 128), (208, 158)]), fill=GROUND)
shape([(60, 136), (112, 42), (142, 90), (162, 66), (198, 136)], ROCK)
shape([(112, 42), (132, 78), (122, 72), (112, 82), (100, 72), (94, 74)], SNOW)
shape([(162, 66), (174, 88), (166, 84), (156, 90), (150, 82)], SNOW)
d.rounded_rectangle(xy([(46, 22), (210, 160)]), radius=16 * K, outline=INK, width=6 * K)

# under it, the biome name line, and the variant line the mod adds
d.rounded_rectangle(xy([(52, 176), (204, 200)]), radius=12 * K, fill=NAME, outline=INK, width=5 * K)
d.rounded_rectangle(xy([(76, 210), (180, 236)]), radius=13 * K, fill=TEAL, outline=INK, width=5 * K)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)
