"""Crea las texturas reutilizables de interfaz y luz de Cartal."""
from math import hypot
from pathlib import Path

from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1] / "Proyecto" / "Assets"
ui = root / "Interfaz"
ui.mkdir(exist_ok=True)


def superficie(nombre, arriba, abajo, borde, reflejo):
    n = 96
    im = Image.new("RGBA", (n, n))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle((2, 3, n - 3, n - 2), radius=17, fill=(7, 6, 12, 225))
    d.rounded_rectangle((2, 1, n - 3, n - 5), radius=17, fill=borde)
    capa = Image.new("RGBA", (n, n))
    gradiente = ImageDraw.Draw(capa)
    for y in range(n):
        t = y / (n - 1)
        gradiente.line((0, y, n, y), fill=tuple(round(a + (b - a) * t) for a, b in zip(arriba, abajo)))
    mascara = Image.new("L", (n, n))
    ImageDraw.Draw(mascara).rounded_rectangle((4, 3, n - 5, n - 7), radius=15, fill=255)
    im.paste(capa, mask=mascara)
    d.line((25, 5, n - 26, 5), fill=reflejo)
    im.save(ui / f"{nombre}.png")

for nombre in ("modo_ar", "modo_tablero", "modo_final"):
    im = Image.new("RGBA", (48, 48))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle((2, 2, 45, 45), radius=10, fill="#281e38", outline="#be9b85", width=2)
    if nombre == "modo_ar":
        d.rounded_rectangle((8, 15, 39, 34), radius=4, outline="#efcf9f", width=2)
        d.rectangle((14, 12, 22, 15), fill="#efcf9f")
        d.ellipse((19, 18, 31, 30), outline="#8bd0dc", width=3)
    elif nombre == "modo_tablero":
        for y in (13, 25):
            for x in (13, 24):
                d.rounded_rectangle((x, y, x + 8, y + 10), radius=2, fill="#d7b8ee", outline="#f5e8ff")
    else:
        d.polygon([(24, 9), (38, 23), (24, 39), (10, 23)], fill="#86634a", outline="#ffe2a4", width=2)
        d.polygon([(24, 16), (31, 23), (24, 31), (17, 23)], fill="#ffd98e")
    im.save(ui / f"{nombre}.png")


superficie("panel", (47, 39, 62, 255), (26, 21, 37, 255), "#6c536a", "#8c738b")
superficie("boton", (74, 58, 85, 255), (42, 33, 56, 255), "#aa8267", "#be9b85")
superficie("principal", (233, 188, 115, 255), (170, 112, 69, 255), "#f0d49c", "#ffe4ad")

im = Image.new("RGBA", (256, 384))
px = im.load()
for y in range(im.height):
    for x in range(im.width):
        dx, dy = (x - 128) / 128, (y - 188) / 208
        alfa = min(.87, max(.03, (abs(dx) ** 2.4 + abs(dy) ** 3.0) * .6))
        px[x, y] = (14, 10, 24, round(alfa * 255))
im.save(ui / "vineta.png")

im = Image.new("RGBA", (128, 128))
px = im.load()
for y in range(im.height):
    for x in range(im.width):
        radio = hypot((x - 63.5) / 64, (y - 63.5) / 64)
        px[x, y] = (255, 255, 255, round(255 * max(0, 1 - radio) ** 2.4))
im.save(ui / "halo.png")

im = Image.new("RGBA", (12, 12))
d = ImageDraw.Draw(im)
d.polygon([(5, 0), (7, 4), (11, 5), (7, 7), (5, 11), (4, 7), (0, 5), (4, 4)],
          fill=(255, 255, 255, 180))
d.rectangle((4, 4, 6, 6), fill="white")
im.save(ui / "mota.png")

corazon = [(3, 5), (6, 2), (10, 2), (14, 5), (18, 2), (22, 2), (25, 5),
           (25, 11), (23, 15), (14, 24), (5, 15), (3, 11)]
for nombre, fondo, borde in (("corazon", "#db6b95", "#ffe1d2"),
                             ("corazon_roto", "#302537", "#99778c")):
    im = Image.new("RGBA", (29, 27))
    d = ImageDraw.Draw(im)
    d.polygon(corazon, fill=fondo, outline=borde, width=2)
    if nombre == "corazon":
        d.line((6, 7, 8, 5, 10, 5), fill="#ffc2c0", width=2)
        d.line((15, 20, 22, 13), fill="#a64172", width=2)
    else:
        d.line((15, 5, 12, 10, 16, 13, 13, 19), fill=borde, width=2)
    im.resize((116, 108), Image.Resampling.NEAREST).save(ui / f"{nombre}.png")

for nombre, forma in (("segmento_vida", (2, 1, 35, 13)), ("marca_ataque", None)):
    im = Image.new("RGBA", (38, 16) if forma else (22, 22))
    d = ImageDraw.Draw(im)
    if forma:
        d.rounded_rectangle(forma, radius=4, fill="#dbdbea", outline="#ffffff")
        d.line((7, 3, 30, 3), fill="#ffffff", width=2)
    else:
        d.polygon([(11, 1), (21, 11), (11, 21), (1, 11)], fill="#cfcfdf", outline="white", width=2)
        d.polygon([(11, 6), (16, 11), (11, 16), (6, 11)], fill="white")
    im.save(ui / f"{nombre}.png")
