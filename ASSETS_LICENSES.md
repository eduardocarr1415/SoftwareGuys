## Ajuste de trampas y ambiente digital

Los paneles alineados, las placas digitales, los rodillos bajos, los virus informáticos de píxeles y las animaciones de patrulla son creación propia. La pista nocturna CyberNight también es original. `Tools/GenerateCyberNight.py` la sintetiza con Python y NumPy a 96 BPM y exporta un bucle WAV de 80 segundos sin muestras externas. Sustituye a la antigua pista nocturna durante las carreras.

---

## Versión actual: campeonato, virus, robots y emotes - 7 de diciembre de 2026

Las metas actuales son arcos y líneas de llegada de geometría propia. Los modelos de computadora de Kenney permanecen importados como recursos históricos, pero no se instancian en los dos circuitos. Los virus, robots, indicadores de puesto de píxeles y los doce emotes se construyen con geometría y animación procedural propia. Take the L y Floss son interpretaciones de movimiento mediante código: no se importaron archivos de Fortnite.

Las secciones siguientes conservan la procedencia de las importaciones realizadas durante el desarrollo; un recurso importado no implica que esté presente en el circuito actual.

---

## Computadora de victoria — Kenney Furniture Kit

Fuente oficial: https://kenney.nl/assets/furniture-kit
Licencia CC0. Se importaron los modelos computerScreen, computerKeyboard y computerMouse; el juego aplica materiales propios para el acabado del premio.
Original y procedencia: Assets/ThirdParty/Kenney/furniture-kit/License.txt y SOURCE.json.

---

## Nubes descargadas — WickedInsignia

Clouds with Transparency: https://opengameart.org/content/clouds-with-transparency
Autor: WickedInsignia. Licencia: CC0 1.0.
Se utilizan ocho PNG de 2048 × 2048, conservados sin modificar, y materiales de transparencia propios para visualizarlos en Unity. No son fotografías: son texturas realistas prerenderizadas del paquete original.
Fuente, descarga y hash: Assets/ThirdParty/WickedInsignia/Clouds/SOURCE.json.
Aviso original y licencia: Assets/ThirdParty/WickedInsignia/Clouds/License.txt.

---

## Kenney: recursos descargados e integrados el 6 de diciembre de 2026

| Paquete | Autor y fuente oficial | Licencia | Uso real |
|---|---|---|---|
| UI Pack 2.0 | [Kenney](https://kenney.nl/assets/ui-pack) | CC0 1.0 | Tarjetas, teclas y gráficos del HUD |
| Platformer Kit 4.1 | [Kenney](https://kenney.nl/assets/platformer-kit) | CC0 1.0 | Árboles, flores, rocas, banderas, estrellas, flechas y sierras 3D |

Licencias originales: `Assets/ThirdParty/Kenney/ui-pack/License.txt` y `Assets/ThirdParty/Kenney/platformer-kit/License.txt`. Las fuentes y SHA-256 de los ZIP originales están en `Assets/ThirdParty/Kenney/SOURCES.json`. Los modelos FBX y su atlas se conservan dentro de esa carpeta; los PNG de interfaz seleccionados están en `Assets/SoftwareGuys/Resources/KenneyUI`. No se incorporaron scripts ejecutables de esos paquetes ni activos de pago. Los cambios de materiales de Unity no alteran los archivos FBX originales.

Esta revisión complementa los recursos propios documentados en las versiones anteriores. Las licencias y fuentes también se copian a la documentación del ejecutable Windows.

# Recursos y licencias

Presupuesto de assets: **USD 0**. No se compraron recursos ni se incorporó contenido de Pinterest. Consulta realizada el 3 de diciembre de 2026.

## Recursos incorporados

| Recurso | Autor u origen | Licencia o condición | Ubicación | Cambios |
|---|---|---|---|---|
| Mirror 96.11.6 | MirrorNetworking y contribuidores | MIT, texto original incluido | `Assets/Mirror/LICENSE` y biblioteca en `Assets/Mirror` | Biblioteca original sin editar; se omitieron ejemplos al importar |
| kcp2k | limpo1989, Paul Pacheco, Lymdun, vis2k y contribuidores | MIT, texto incluido | `Assets/Mirror/Transports/KCP/kcp2k/LICENSE.txt` | Ninguno |
| Telepathy | Mirror y contribuidores | Ver licencia original incluida | `Assets/Mirror/Transports/Telepathy/Telepathy/LICENSE` | Ninguno; no es el transporte seleccionado |
| SimpleWeb | Mirror y contribuidores | Ver licencia original incluida | `Assets/Mirror/Transports/SimpleWeb/SimpleWeb/LICENSE` | Ninguno; no se usa para Windows |
| Mono.Cecil y BouncyCastle | Sus autores originales | Ver avisos originales incluidos | `Assets/Mirror/Plugins/Mono.Cecil/License.txt`, `Assets/Mirror/Transports/Encryption/Plugins/BouncyCastle/LICENSE.md` | Ninguno |
| Unity UGUI, TMP y módulos | Unity Technologies | Condiciones de los paquetes Unity, avisos incluidos en PackageCache | Dependencias declaradas en `Packages/manifest.json` | Sin editar |
| TMP Essential Resources y LiberationSans | Recursos distribuidos con TMP | Licencias incluidas en los recursos importados | `Assets/TextMesh Pro` | Importación desde UGUI instalado |
| Softwaritos, prendas y accesorios 3D | Creación propia para este proyecto | Sin compra ni dependencia de assets comerciales | `Assets/SoftwareGuys/Scripts/Customization`, `Assets/SoftwareGuys/Generated` | Malla, colores, sockets y emblemas originales |
| Música y sonidos | Composición y síntesis propia para este proyecto | Sin muestras externas | `Assets/SoftwareGuys/Audio` y generador `Tools/GenerateAudio.py` | Cuatro bucles musicales y 19 efectos WAV |
| Hoja de referencia de Softwaritos | Herramienta integrada de generación de imágenes | Imagen generada para este proyecto, sin afirmar autoría o derechos sobre las referencias aportadas | `Assets/SoftwareGuys/Art/References/Softwaritos_ModelSheet.png` | Referencia de modelado; no sustituye los modelos 3D |
| Anexos aportados | Documentos proporcionados por el usuario | Usados como referencia; no se presume licencia de redistribución | Archivos originales en Downloads; extracción de trabajo en `.internal` | No incorporados como fondos ni texturas del juego |

Mirror: https://github.com/MirrorNetworking/Mirror/releases/tag/v96.11.6

Licencia Mirror: https://github.com/MirrorNetworking/Mirror/blob/v96.11.6/LICENSE

KCP: https://github.com/MirrorNetworking/kcp2k

## Investigación de alternativas gratuitas

1. Unity Asset Store: se consultó el catálogo gratuito de robots y el paquete **Animated Low Poly Robot Free – Stylized Sci-Fi Character**, de Juanpmh. La ficha indica gratuito y Standard Unity Asset Store EULA. No se importó: el personaje y su orientación de combate no acreditan por sí solos correspondencia con los Softwaritos. Fuente: https://assetstore.unity.com/packages/3d/characters/robots/animated-low-poly-robot-free-stylized-sci-fi-character-318201
2. Kenney **Prototype Kit**: la página confirma CC0 y 145 archivos. No se importó porque es un kit de prototipos y el usuario solicita una identidad de robot específica. Fuente: https://kenney.nl/assets/prototype-kit
3. Quaternius **Ultimate Modular Men Pack**: la página confirma CC0, 11 personajes y 24 animaciones. No se importó: son personajes humanos modulares, con proporciones diferentes a las referencias. Fuente: https://quaternius.com/packs/ultimatemodularcharacters.html
4. Pinterest: la URL suministrada no fue accesible mediante la herramienta de consulta. No se descargó ningún recurso ni se atribuyó una licencia.

Se eligió creación propia para conservar la familia visual, sin compras ni adaptación de modelos con derechos inciertos. Blender no se encontró en PATH; se utilizó generación de malla desde Unity Editor conforme a la alternativa del prompt.

## Hoja generada

Se usó la herramienta integrada de imágenes. Prompt aplicado: hoja de modelado de robots originales Software Guys con casco grande redondeado y borde blanco, visor oscuro, ojos digitales celestes, cuerpo compacto, manos y botas; vistas frontal, lateral, posterior y perspectiva; variantes naranja con engranaje, verde con chip y morada con nube; audífonos, chaleco y mochila separados; fondo blanco y materiales equilibrados. Referencias: las imágenes 1 y 3 extraídas del DOCX. La imagen resultante fue revisada y copiada al proyecto.

## Recursos de la actualización de trampas

Las mallas de pinchos, esferas, islas, flechas y aros de `HazardGeometry`, el generador `DangerMapUpgrade` y los shaders GradientSky/StylizedWater fueron escritos para este proyecto. No incorporan imágenes, modelos o texturas descargados. Los materiales y meshes serializados se guardan en `Generated/DangerUpdate`; no se modificó el código de Mirror.

## Fiesta Parkour

Los gorros, prendas, diseños de color, tiburones, distribución de parkour y cinco gestos se construyen con geometría, shaders y código propios. No se importaron activos de Fall Guys, Fortnite ni Ninja Warrior. El proyecto conserva las licencias previas de Unity/Mirror y no modifica su código de terceros.
