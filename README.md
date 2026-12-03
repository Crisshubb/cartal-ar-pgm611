# Cartal

## La Cámara de los Sellos (0.4.1)

Completa la Cripta, la Biblioteca y el Tesoro en cualquier orden. Nilo, Inés y Bruno custodian sus sellos, y Luma te acompaña con pistas. En la Biblioteca, puedes usar **Vistazo** antes de tocar la primera carta para memorizar el tablero.

Desde el menú puedes revisar tus sellos, cambiar el volumen o reducir el movimiento de la interfaz y los efectos. Durante una partida, **Pausa** suspende el reloj y la selección de cartas hasta que reanudes.

Los tres sellos abren la Cámara de los Sellos. Cada pareja lanza un rayo y reduce la vida del Guardián. El combate reparte cuatro, seis y ocho parejas en sus tres fases. Cuando el Guardián anuncia una sombra, puedes seguir jugando con el resto de las cartas mientras se recuperan las oscurecidas.

En el combate empiezas con tres corazones. Por cada tres errores, el Guardián carga un rayo y te quita uno. Recuperas un corazón al pasar de fase. Si pierdes, puedes reintentar desde la primera fase y conservas tus sellos. Completar la Cripta con tres errores o menos desbloquea el poder de Luma, que revela temporalmente una pareja una vez por intento del jefe.

En **Jugar sin cámara**, entra en la Cámara desde la selección de niveles. Para usar **Cámara final en AR**, elige ese botón en el menú de modos y enfoca cualquiera de las tres imágenes. La victoria y los mejores tiempos se guardan en el dispositivo.

En AR, **Escanear otra imagen** está disponible al ganar un nivel normal y desde Pausa. Apunta a cualquiera de los otros marcadores, o aparta el marcador anterior y vuelve a enfocarlo para usarlo otra vez.

## Los tres niveles originales

La cripta conserva cuatro parejas; la biblioteca añade seis y el tesoro ocho. Los niveles se pueden completar en cualquier orden, con sellos y récords independientes. En Android cada imagen descubre su nivel y Fijar tablero permite seguir jugando sin mantener el marcador visible. Consultar [las tres imágenes y sus instrucciones](Imagenes-AR/LEEME.md).

El modo **Jugar sin cámara** permite elegir los tres niveles en Android sin ARCore. **Explorar con cámara** comprueba la compatibilidad antes de iniciar. Consultar [requisitos y ajustes Android](ANDROID.md).

## Descargas publicadas

- [Cartal 0.4.1 para Android y láminas AR](https://github.com/Crisshubb/cartal-ar-pgm611/releases/tag/v0.4.1).
- [Página de descarga del juego](https://alexwuuu1.github.io/cartal-demo/).
- [Release v0.3.0, con APK y las tres imágenes AR](https://github.com/Crisshubb/cartal-ar-pgm611/releases/tag/v0.3.0).

Lee [DESCARGAR-Y-JUGAR.md](DESCARGAR-Y-JUGAR.md) para instalar, abrir el proyecto y consultar los requisitos.
Esta rama contiene el proyecto completo y conserva las aportaciones del equipo.

## Abrir el proyecto

Usar Unity 6000.3.11f1 y abrir la carpeta Proyecto, después Assets/Escenas/Cartal.unity.
En PC se dispone de una vista previa para probar la lógica. En Android se reconocen las tres imágenes de Imagenes-AR.
Las instrucciones completas están en Proyecto/LEEME.md.

## Equipo

| Integrante | Responsabilidad |
| --- | --- |
| Cristopher Iori Lazcano Gutierrez | Programación y coordinación |
| Alejandro Villalpando Rojas | Arte e interfaz |
| Galilea Alison Llusco Asistiri | Documentación y presentación |
| Alex Joel Quispe Ticona | Pruebas en Android y AR |

Ingeniería de Sistemas. Universidad Privada Franz Tamayo UNIFRANZ, Sede La Paz, Bolivia.

## Colaborar

Cada integrante integra tres bloques en su rama. Consultar COLABORACION.md y el paquete personal.
Se revisan los cuatro pull requests hacia develop antes de abrir develop hacia main.
Conservar los archivos .meta. Assets, Packages y ProjectSettings componen el proyecto Unity.
Las carpetas Library y Temp se generan en cada computadora y se excluyen de Git.

## Entrega y explicación

Documentacion contiene el informe, las diapositivas con notas y capturas de comprobación.
Proyecto/EXPLICACION-CODIGO.md explica los tres scripts de ejecución.
Arte-LibreSprite contiene las fuentes ASE editables de los tres niveles. El arte inicial se construyó por código.
Las compilaciones se distribuyen por separado del código fuente.
