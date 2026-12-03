"""Genera los sprites y sonidos originales de la Cámara de los Sellos."""
from math import exp, pi, sin
from pathlib import Path
from struct import pack
import wave

from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1] / "Proyecto" / "Assets"


def personaje(base, sombra, luz, ojos):
    im = Image.new("RGBA", (32, 32))
    d = ImageDraw.Draw(im)
    d.polygon([(4, 27), (6, 18), (8, 17), (8, 8), (12, 4), (21, 4),
               (25, 8), (25, 17), (28, 21), (29, 27), (24, 30), (8, 30)],
              fill=sombra, outline="#1a1627")
    d.rectangle((10, 9, 23, 20), fill=base)
    d.line((10, 9, 10, 20, 7, 25), fill=luz, width=2)
    d.rectangle((13, 13, 14, 15), fill=ojos)
    d.rectangle((19, 13, 20, 15), fill=ojos)
    return im, d


def guardar(im, nombre, escala=4):
    im.resize((im.width * escala, im.height * escala), Image.Resampling.NEAREST).save(
        root / "Arte" / f"{nombre}.png")


im, d = personaje("#9984cb", "#59457f", "#dbccff", "#231638")
d.polygon([(5, 26), (10, 22), (16, 25), (22, 22), (29, 26), (27, 30),
           (22, 28), (15, 32), (10, 28), (6, 30)], fill="#8872be")
guardar(im, "nilo")
im, d = personaje("#d9a985", "#274456", "#8fc7d0", "#2b2337")
d.polygon([(4, 11), (11, 8), (15, 1), (20, 3), (24, 8), (30, 11), (28, 13),
           (5, 13)], fill="#416e79", outline="#223a51")
d.rectangle((11, 14, 15, 17), outline="#3a2846")
d.rectangle((18, 14, 22, 17), outline="#3a2846")
d.rectangle((12, 23, 22, 28), fill="#a47c42")
d.line((17, 23, 17, 28), fill="#f6d99c")
guardar(im, "ines")
im = Image.new("RGBA", (32, 32))
d = ImageDraw.Draw(im)
d.rounded_rectangle((3, 8, 28, 26), radius=3, fill="#6a392a", outline="#2b1c27", width=2)
d.rectangle((6, 11, 25, 16), fill="#a3683f")
d.rectangle((5, 17, 26, 19), fill="#d5a254")
d.rectangle((7, 11, 9, 24), fill="#d5a254")
d.rectangle((22, 11, 24, 24), fill="#d5a254")
d.rectangle((13, 17, 18, 22), fill="#efc37a")
for x in (12, 19):
    d.rectangle((x, 13, x + 1, 15), fill="#f7dc9d")
guardar(im, "bruno")
im = Image.new("RGBA", (32, 32))
d = ImageDraw.Draw(im)
d.polygon([(16, 2), (25, 10), (29, 23), (16, 30), (3, 23), (7, 10)], fill="#856335")
d.polygon([(16, 6), (22, 12), (25, 21), (16, 26), (7, 21), (10, 12)], fill="#f1c975")
d.polygon([(16, 9), (19, 16), (16, 23), (13, 16)], fill="#fff4c5")
d.point((3, 8), fill="#ffe099")
d.rectangle((27, 5, 28, 6), fill="#ffe099")
guardar(im, "luma")

for fase, acento in enumerate(("#bb9af0", "#70dfef", "#ffd282"), start=1):
    im, d = personaje("#6c667f", "#413b53", "#a49db3", acento)
    for x in (6, 21):
        d.rectangle((x, 21, x + 5, 26), fill="#747087", outline="#393447")
    d.line((9, 8, 14, 6, 18, 6, 23, 8), fill="#c0ac80", width=2)
    d.polygon([(16, 19), (21, 23), (16, 28), (11, 23)], fill="#413b53", outline=acento)
    if fase >= 2:
        d.line((24, 9, 21, 11, 22, 17, 18, 20), fill=acento)
    if fase == 3:
        d.polygon([(16, 20), (19, 23), (16, 26), (13, 23)], fill=acento)
        d.line((8, 24, 11, 22, 10, 19), fill=acento)
    guardar(im, f"guardian_{fase}", 6)

im = Image.new("RGBA", (96, 120), "#211d32")
d = ImageDraw.Draw(im)
for y in range(0, 120, 8):
    for x in range(-12 + (y % 16), 96, 16):
        color = "#322b44" if (x * 7 + y * 13) % 5 else "#3a304a"
        d.rectangle((x + 1, y + 1, x + 15, y + 7), fill=color)
d.rectangle((1, 1, 94, 118), outline="#8b6d50", width=2)
d.rectangle((4, 4, 91, 115), outline="#635071")
d.rounded_rectangle((8, 16, 87, 111), radius=14, outline="#77607e", width=2)
guardar(im, "tablero_camara")
guardar(Image.new("RGBA", (4, 4), "white"), "trazo_rayo", 1)

for nombre, duracion, inicio, final in (
    ("impacto_sello", .28, 510, 125), ("onda_guardian", .44, 165, 65),
    ("sello_final", .80, 290, 610),
):
    with wave.open(str(root / "Sonidos" / f"{nombre}.wav"), "wb") as audio:
        audio.setparams((1, 2, 22050, 0, "NONE", ""))
        frames = bytearray()
        for i in range(int(duracion * 22050)):
            t = i / 22050
            fase = 2 * pi * (inicio * t + (final - inicio) * t * t / (2 * duracion))
            envolvente = min(t * 200, 1) * exp(-4 * t / duracion) * (1 - t / duracion)
            frames.extend(pack("<h", int((sin(fase) + .27 * sin(fase * 2.1)) * envolvente * 11000)))
        audio.writeframes(frames)

with wave.open(str(root / "Sonidos" / "musica_camara.wav"), "wb") as audio:
    rate = 22050
    pulso = 0.55
    notas = (146.83, 220, 293.66, 261.63, 130.81, 196, 261.63, 220,
             116.54, 174.61, 233.08, 261.63, 110, 164.81, 220, 146.83)
    audio.setparams((1, 2, rate, 0, "NONE", ""))
    frames = bytearray()
    for j, nota in enumerate(notas):
        for i in range(int(pulso * rate)):
            t = i / rate
            golpe = min(t / .025, 1, (pulso - t) / .1) * exp(-2.5 * t)
            base = notas[j - j % 4] * .5
            arpegio = (sin(2 * pi * nota * t) + .24 * sin(4 * pi * nota * t)) * golpe
            bajo = sin(2 * pi * base * (t + (j % 4) * pulso))
            borde = min(1, (j * pulso + t) / .12, ((len(notas) - j) * pulso - t) / .12)
            frames.extend(pack("<h", int((arpegio * 5600 + bajo * 2900 * borde) * .75)))
    audio.writeframes(frames)
