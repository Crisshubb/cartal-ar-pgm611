"""Maqueta las tres imágenes originales de AR a 20 cm para imprimir."""
import argparse
from pathlib import Path
from zipfile import ZIP_DEFLATED, ZipFile

from PIL import Image, ImageChops
from pypdf import PdfReader
import pypdfium2 as pdfium
from reportlab.lib.colors import HexColor
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import mm
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen.canvas import Canvas

repo = Path(__file__).resolve().parent.parent
arte = repo / "Proyecto/Assets/Arte"
fuentes = repo / "Proyecto/Assets/Fuentes"
niveles = (
    ("Cripta", "Nilo · Sello violeta", "nilo", "#B99AEA", "marcador_cartal"),
    ("Biblioteca", "Inés · Sello turquesa", "ines", "#7DD8DE", "marcador_biblioteca"),
    ("Tesoro", "Bruno · Sello dorado", "bruno", "#F4C571", "marcador_tesoro"),
)


def fuente(c, nombre, puntos, color):
    c.setFont(nombre, puntos)
    c.setFillColor(HexColor(color))


def dibujar(c, nivel, original):
    nombre, sello, personaje, color, _ = nivel
    c.setFillColor(HexColor("#fbf6ee"))
    c.rect(0, 0, *A4, fill=1, stroke=0)
    c.setFillColor(HexColor("#21192d"))
    c.roundRect(5 * mm, 244 * mm, 200 * mm, 48 * mm, 5 * mm, fill=1, stroke=0)
    c.setFillColor(HexColor(color))
    c.roundRect(13 * mm, 286 * mm, 31 * mm, 1.7 * mm, .8 * mm, fill=1, stroke=0)
    fuente(c, "Cartal-Negrita", 14, color)
    c.drawString(13 * mm, 279 * mm, "CARTAL  /  LOS TRES SELLOS")
    fuente(c, "Cartal-Negrita", 41, "#fff4de")
    c.drawString(13 * mm, 264 * mm, "La " + nombre.lower() if nombre != "Tesoro" else "El tesoro")
    fuente(c, "Cartal-Texto", 15, "#fff4de")
    c.drawRightString(173 * mm, 264 * mm, sello)
    c.drawImage(ImageReader(str(arte / f"{personaje}.png")), 176 * mm, 262 * mm,
                21 * mm, 21 * mm, mask="auto")
    c.setStrokeColor(HexColor("#44344d"))
    c.setLineWidth(.6 * mm)
    c.rect(4.65 * mm, 36.65 * mm, 200.7 * mm, 200.7 * mm, fill=0, stroke=1)
    c.drawImage(ImageReader(original), 5 * mm, 37 * mm, 200 * mm, 200 * mm)
    c.setFillColor(HexColor("#24192d"))
    c.roundRect(5 * mm, 5 * mm, 200 * mm, 27 * mm, 4 * mm, fill=1, stroke=0)
    fuente(c, "Cartal-Negrita", 17, color)
    c.drawString(12 * mm, 22 * mm, "Enfoca la imagen completa")
    fuente(c, "Cartal-Texto", 12.5, "#fff4de")
    c.drawString(12 * mm, 15 * mm, "Cartal → Explorar con cámara. En papel, imprime al 100 %.")
    c.drawString(12 * mm, 9 * mm, "Para repetir, aparta la imagen y vuelve a enfocarla.")
    c.showPage()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("destino", type=Path)
    salida = parser.parse_args().destino
    salida.mkdir(parents=True, exist_ok=True)
    pdfmetrics.registerFont(TTFont("Cartal-Negrita", str(fuentes / "AlegreyaSans-Bold.ttf")))
    pdfmetrics.registerFont(TTFont("Cartal-Texto", str(fuentes / "AlegreyaSans-Medium.ttf")))
    originales = []
    pdf = salida / "Cartal-Laminas-AR.pdf"
    c = Canvas(str(pdf), pagesize=A4)
    c.setTitle("Cartal · Láminas de realidad aumentada")
    for nivel in niveles:
        nombre, _, _, _, marcador = nivel
        imagen = Image.open(repo / "Imagenes-AR" / f"Cartal-{nombre.lower()}.png").convert("RGB")
        referencia = Image.open(arte / f"{marcador}.png").convert("RGB")
        assert imagen.size == (512, 512) and ImageChops.difference(imagen, referencia).getbbox() is None, nombre
        originales.append(imagen)
        dibujar(c, nivel, imagen)
    c.save()

    archivos = [pdf]
    doc = pdfium.PdfDocument(pdf)
    reader = PdfReader(pdf)
    for i, (nivel, original) in enumerate(zip(niveles, originales)):
        nombre = nivel[0]
        pagina = reader.pages[i]
        assert abs(float(pagina.mediabox.width) - A4[0]) < .01
        candidatos = (archivo.image.convert("RGB") for archivo in pagina.images if archivo.image.size == original.size)
        assert any(ImageChops.difference(original, candidato).getbbox() is None for candidato in candidatos), nombre
        png = doc[i].render(scale=8 / mm).to_pil().convert("RGB")
        marca = original.resize((1600, 1600), Image.Resampling.NEAREST)
        png.paste(marca, (40, 480))
        crop = png.crop((40, 480, 1640, 2080)).resize(original.size, Image.Resampling.NEAREST)
        assert ImageChops.difference(crop, original).getbbox() is None
        archivo = salida / f"Cartal-AR-{nombre}.png"
        png.save(archivo)
        archivos.append(archivo)
        print(f"{nombre}: imagen PDF y PNG comprobadas contra el marcador de Unity")

    with ZipFile(salida / "Cartal-Imagenes-AR-Decoradas.zip", "w", ZIP_DEFLATED) as zip_file:
        for archivo in archivos:
            zip_file.write(archivo, archivo.name)


if __name__ == "__main__":
    main()
