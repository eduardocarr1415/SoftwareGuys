# Software Guys

Videojuego educativo de carreras y obstáculos para el proyecto escolar **GAMERFEST**, creado con Unity 6, C# y Mirror. Los personajes son los **Softwaritos**. BIT explica conceptos de desarrollo de videojuegos mientras se juega.

## Dos mundos diferentes

| Circuito | Recorrido y aspecto | Peligros |
| --- | --- | --- |
| **Isla Aventura** | Islas con árboles, colores cálidos, nubes y plataformas redondeadas; recorrido de 537 m. | 44 paneles de pinchos apoyados en sus plataformas con una franja para esquivarlos. Mazas de péndulo y tiburones voladores. |
| **Fábrica Lunar** | Fábrica tecnológica nocturna, bloques cuadrados, circuitos de neón y ruta en zigzag de 618 m. | 41 placas digitales de pinchos, cuatro puertas, cinco prensas, tres rodillos bajos y seis láseres. Tres virus informáticos de píxeles y tres robots con brazos y piernas animados. Cada trampa fija deja un carril lateral. |

Cada circuito conserva diez banderas y termina en una **línea de meta**. El campeonato empieza de día y continúa de noche: cada ronda espera a todos los participantes conectados. Quienes llegan bailan en la meta. La tabla intermedia permanece nueve segundos y luego comienza la segunda ronda.

Los puntos de cada ronda son `max(1, round(100000 / max(1, segundos)))`; se suman las dos rondas. Gana el mayor total, con desempate por menor tiempo acumulado y después por orden de entrada. El **podio final** aparece cuando todos terminan la noche. No hay límite de carrera ni cierre a los 30 segundos del primero.

Al caer, el personaje **regresa al checkpoint inmediatamente**, limpia el derribo y recupera el control sin esperar la animación de muerte. Un número pequeño de píxeles sin placa de fondo sobre cada cabeza muestra el puesto actual y cambia al adelantar; usa la misma clasificación que el HUD. Su altura se ajusta al gorro activo. El número blanco celeste tiene un borde azul oscuro fino para verse tanto de día como de noche.

El personaje se redujo un **15 %**, con accesorios y colisión a la misma escala. Hay música original durante las partidas. El día usa CloudCode y la noche usa CyberNight con sintetizadores y un pulso de 96 BPM. BIT muestra 64 explicaciones cortas, durante diez segundos cada una, dentro de la partida; el saludo aparece una vez al comenzar el día. Los textos no usan comas y la lectura continúa entre rondas y partidas. No hay taller ni menú de lecciones.

## Abrir el proyecto

1. Instala **Unity 6000.3.26f1** desde Unity Hub, con soporte para Windows.
2. Clona este repositorio y añade su carpeta desde **Add project from disk** en Unity Hub.
3. Abre `Assets/SoftwareGuys/Scenes/Bootstrap.unity` y pulsa **Play**.
4. Elige **Practicar**, marca **Preparado** e inicia la carrera. En grupo, conecten todos los equipos al mismo Wi-Fi o al punto de acceso de un celular. Un jugador crea sala y comparte el código GUYS-XXXXXX. Los demás eligen Unirse y escriben ese código.

`Bootstrap` es la entrada del juego. Los recorridos usados durante las partidas son los prefabs de `Assets/SoftwareGuys/Generated/Prefabs`; las escenas de vista previa históricas no sustituyen a esta entrada.

## Salas con código en Wi-Fi o punto de acceso del celular

Seguimos usando **Mirror con KCP**. El menú ya no pide IP ni puerto. Al crear una sala se genera un código aleatorio de seis símbolos. El botón **Copiar código** permite compartirlo. Los demás equipos lo buscan automáticamente mediante Network Discovery en la misma red y Mirror valida el código antes de crear al jugador.

1. Conecta todas las computadoras al mismo Wi-Fi o al mismo punto de acceso del celular.
2. En una computadora elige **Crear partida** y después **Crear sala**.
3. Comparte el código que aparece en la sala.
4. En las demás elige **Unirse a partida** y escribe o pega el código.
5. Todos pulsan **¡Estoy listo!** y el anfitrión inicia.

No se necesita cuenta de relay para esta modalidad local. El tráfico sigue usando direcciones de la red que el juego resuelve internamente. El código no es una forma de conectarse desde casas distintas. Para eso hace falta integrar un relay o servidor accesible por Internet.

Si no se encuentra la sala hay que revisar el código y la red. Algunos celulares aíslan a sus clientes y algunos firewalls bloquean el tráfico. El juego explica el fallo y permite cancelar la búsqueda. Las pruebas automatizadas usan procesos separados en una computadora; todavía hay que validar el punto de acceso físico que se usará en la escuela.

## Emotes e informe

En **Equipar emotes**, elige una de las cinco teclas y después un baile. Hay doce opciones, incluyendo Take the L, Floss, Disco y Break, con poses procedurales propias. La selección se guarda y sincroniza; escoger un baile ya equipado intercambia sus posiciones.

El [informe completo en PDF](Informes/Informe_Software_Guys.pdf) y su [versión editable en Word](Informes/Informe_Software_Guys.docx) explican las herramientas, arquitectura, física, mundos, red, puntuación, arte, música, aprendizaje y distribución del juego.

## Controles

| Entrada | Acción |
| --- | --- |
| WASD | Correr |
| Espacio | Saltar |
| Ratón | Mirar alrededor |
| 1–5 | Tus cinco gestos y bailes equipados |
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

## Comprobar el campeonato

En una compilación de desarrollo, `--sg-tournament --role host --players 2 --port 7797` y una segunda instancia con `--role client` prueban las dos rondas en la misma computadora. `--capture` en el host guarda las imágenes en Evidence. Estos diagnósticos registran banderas desde el servidor para probar reglas; no sustituyen recorrer manualmente cada obstáculo.

## Capturas de la versión actual

### Isla Aventura

![Isla Aventura](Evidence/World_Day_Overview.png)

### Fábrica Lunar

![Fábrica Lunar](Evidence/World_Night_Overview.png)

### Campeonato y emotes

![Podio final](Evidence/Championship_Final_Podium.png)

![Selección de emotes](Evidence/Championship_Emote_Menu.png)

### Trampas con paso libre

![Ruta junto al rodillo bajo](Evidence/Fair_Trap_Lane_1.png)

![BIT explica Mirror](Evidence/Fair_BIT_Mirror.png)
