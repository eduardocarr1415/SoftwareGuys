# Software Guys

Videojuego educativo de carreras y obstáculos para el proyecto escolar **GAMERFEST**, creado con Unity 6, C# y Mirror. Los personajes son los **Softwaritos**. BIT explica conceptos de desarrollo de videojuegos mientras se juega.

## Dos mundos diferentes

| Circuito | Recorrido y aspecto | Peligros |
| --- | --- | --- |
| **Isla Aventura** | Islas con árboles, colores cálidos, nubes y plataformas redondeadas; recorrido de 537 m. | Pinchos retráctiles, mazas de péndulo y tiburones voladores. Incluye 21 nuevas zonas de pinchos. |
| **Fábrica Lunar** | Fábrica tecnológica nocturna, bloques cuadrados, circuitos de neón y ruta en zigzag de 618 m. | Pinchos laterales, prensas de techo, rodillos de pinchos, láseres, puente pulsante y ascensores. |

Cada circuito conserva diez banderas y termina en una **computadora de victoria**. Para ganar hay que pasar por todas las banderas y tocar la computadora. El cronómetro registra la marca: la carrera no expira antes de que exista un ganador.

El personaje se redujo un **15 %**, con accesorios y colisión a la misma escala. Hay música original durante las partidas, con una pista distinta para cada mundo. BIT muestra 40 explicaciones cortas, durante diez segundos cada una, dentro de la partida; el saludo aparece una sola vez. No hay taller ni menú de lecciones.

## Abrir el proyecto

1. Instala **Unity 6000.3.26f1** desde Unity Hub, con soporte para Windows.
2. Clona este repositorio y añade su carpeta desde **Add project from disk** en Unity Hub.
3. Abre `Assets/SoftwareGuys/Scenes/Bootstrap.unity` y pulsa **Play**.
4. Elige **Practicar**, marca **Preparado** e inicia la carrera. En grupo, un equipo crea sala y los demás se unen usando su dirección y el mismo puerto UDP (7777 por defecto).

`Bootstrap` es la entrada del juego. Los recorridos usados durante las partidas son los prefabs de `Assets/SoftwareGuys/Generated/Prefabs`; las escenas de vista previa históricas no sustituyen a esta entrada.

## Controles

| Entrada | Acción |
| --- | --- |
| WASD | Correr |
| Espacio | Saltar |
| Ratón | Mirar alrededor |
| 1–5 | Gestos y bailes |
| Escape | Pausa local y ajustes |

La pausa local no detiene a los demás jugadores. Música y efectos tienen controles de volumen separados.

## Compilar y comprobar

En Unity, usa **Software Guys → Build Windows**. El ejecutable se genera en `Builds/Windows/SoftwareGuys/SoftwareGuys.exe`; conserva toda esa carpeta. `Builds`, `Library`, cachés y diagnósticos locales no se versionan en Git.

Los tests de Editor están en `Assets/SoftwareGuys/Tests/Editor`. Los resultados y límites de la verificación se documentan en [REPORTE_DE_PRUEBAS.md](REPORTE_DE_PRUEBAS.md). La prueba en dos computadoras físicas requiere una red LAN disponible; los diagnósticos locales no la sustituyen.

## Código y recursos

- `Scripts/Player`: movimiento, apariencia y animación del Softwarito.
- `Scripts/Obstacles`: pinchos, mazas, tiburones, láseres y plataformas.
- `Scripts/UI` y `Scripts/Education`: interfaz y consejos de BIT.
- `Editor/DistinctWorldUpgrade.cs` y `DistinctWorldNight.cs`: diferenciación de los circuitos y escala del personaje.
- `Tools/GenerateRaceMusic.py`: composición de las dos pistas de carrera; requiere Python y NumPy para regenerarlas. Los WAV están incluidos y Unity los reproduce directamente.
- [CONSEJOS_DE_BIT.md](CONSEJOS_DE_BIT.md): contenidos educativos y fuentes oficiales.
- [ASSETS_LICENSES.md](ASSETS_LICENSES.md): licencias y procedencia de recursos.

Los modelos y la interfaz descargados son de **Kenney (CC0)**; las texturas de nubes son de **WickedInsignia (CC0)**. Mirror y sus dependencias conservan sus propias licencias. Los sonidos y la música del proyecto se generan con los scripts incluidos.

## Capturas de la versión actual

### Isla Aventura

![Isla Aventura](Evidence/World_Day_Overview.png)

### Fábrica Lunar

![Fábrica Lunar](Evidence/World_Night_Overview.png)
