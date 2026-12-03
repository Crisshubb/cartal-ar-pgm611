# Cartal para Android

El [APK 0.4.1](https://github.com/Crisshubb/cartal-ar-pgm611/releases/download/v0.4.1/Cartal-Android-0.4.1.apk) incluye tres niveles y el combate final de la Cámara de los Sellos. Tiene dos formas de jugar:

- **Jugar sin cámara**: selecciona el nivel y toca las cartas en pantalla. No requiere ARCore ni permiso de cámara.
- **Explorar con cámara**: comprueba la disponibilidad de ARCore, solicita sus servicios cuando corresponde y permite descubrir los niveles con sus imágenes. Fijar tablero crea un anclaje espacial durante la partida.

## Compatibilidad prevista

Android 7.1 (API 25) o superior, procesador ARM de 32 o 64 bits y OpenGL ES 3.0. Estos requisitos permiten instalar en más equipos, pero no garantizan el rendimiento de cada modelo.

El Huawei Y7 2019 no aparece en la lista oficial de ARCore. Usar **Jugar sin cámara** en ese modelo. No se ha realizado una prueba física en ese teléfono.

Para realidad aumentada, comprobar el modelo exacto en [la lista de dispositivos compatibles de Google](https://developers.google.com/ar/devices), además de tener los Servicios de Google Play para RA y permiso de cámara. Un Android más reciente no garantiza compatibilidad AR. El APK no se instala en iPhone.

## Ajustes de esta compilación

- 30 FPS en móviles y 60 en PC.
- IL2CPP, ARMv7 y ARM64 en un mismo APK.
- Compilación sin Development Build ni Script Debugging.
- Compresión LZ4HC de los datos y eliminación de código de motor no utilizado.
- Eliminación conservadora de código administrado (Low).
- ARCore opcional para permitir el modo normal en dispositivos sin AR.
- Cámara AR y seguimiento desactivados durante el modo normal.

Los ajustes buscan reducir consumo y tamaño; no se han medido todavía FPS, temperatura ni batería en teléfonos físicos.

## APK verificado

Firma verificada, ARMv7 y ARM64 presentes, ARCore opcional, versión 0.4.1 (6), mínimo API 25 y destino API 36. Tamaño: 63.776.509 bytes. La versión 0.4.1 pasó 94 comprobaciones en Unity. En un Android se confirmó el cambio y retorno entre marcadores sin reiniciar, y se conservaron los sellos y récords al actualizar. Consulta [el registro de pruebas](Proyecto/PRUEBAS.md).

Firmado con la clave local de desarrollo para instalación directa, no preparado para publicación en Google Play. Si otra instalación tiene una firma diferente, Android no permitirá actualizarla directamente; conserva tus datos antes de decidir reemplazarla.
