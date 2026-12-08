# Consejos de BIT durante la partida

64 explicaciones cortas sin comas en el texto del juego. Se leen durante diez segundos cada 38 segundos. El juego recuerda la siguiente explicación para continuar entre rondas y partidas. El saludo aparece solo al empezar la ronda de día.

## Fuentes consultadas

- **unity**: [Unity: objetos y componentes](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/game-objects).
- **3d**: [Unity: proyectos 2D y 3D](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/first-time-user/2dor3d).
- **mesh**: [Unity: mallas](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/mesh/components-reference/class).
- **texture**: [Unity: texturas y materiales](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/textures).
- **csharp**: [Microsoft Learn: C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/overview).
- **physics**: [Unity: movimiento y física](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/rigidbody/class-rigidbody).
- **animation**: [Unity: animación](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/animation-overview).
- **prefab**: [Unity: prefabs](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/prefabs).
- **audio**: [Unity: audio](https://docs.unity.com/en-us/engine/6000.3/manual/audio/overview).
- **mirror**: [Mirror: servidor, clientes y sincronización](https://mirror-networking.gitbook.io/docs/manual/general).

- **project**: revisión directa del código de este juego: `Scripts/Player/PlayerNetworkController.cs`, `PlayerAnimationController.cs`, `Scripts/Customization/SoftwaritoModel.cs`, `Scripts/Core/CourseBuilder.cs`, `CloudLayer.cs`, `CloudBillboard.cs`, `Scripts/Checkpoints/CourseTrigger.cs`, `Scripts/Obstacles/SharkPatrol.cs`, `Scripts/UI/GameUI.cs`, `Scripts/Audio/GameAudio.cs` y `Scripts/Race/NetworkRaceManager.cs`; además de `ASSETS_LICENSES.md`. Son ejemplos específicos de Software Guys, no afirmaciones de que todo videojuego funciona igual.

Consulta: 6 de diciembre de 2026. Se revisó que el proyecto usa Unity/C#, modelos generados por código, modelos importados, texturas descargadas, animación de partes por código, físicas y Mirror. No se afirma que los personajes se modelaron en Blender ni que sus movimientos provengan de otro videojuego.


## Mensajes actuales

### 1. Unity

Unity es el taller digital donde juntamos todo para crear este juego.

Fuente: unity

### 2. Mundo 3D

3D quiere decir ancho y alto y profundidad. Por eso puedes mirar al robot desde todos los lados.

Fuente: 3d

### 3. Mirror

Mirror ayuda a que tu computadora y la de tu amigo compartan la misma carrera.

Fuente: mirror

### 4. C#

Escribimos las reglas con C#. Es el lenguaje que usamos para decirle al robot cómo moverse.

Fuente: csharp

### 5. El árbitro

La computadora que crea la sala hace de árbitro. Revisa las banderas y los puntos de todos.

Fuente: mirror

### 6. Modelos 3D

Un modelo 3D es una figura hecha en la computadora. Nuestro robot se forma con varias piezas.

Fuente: mesh

### 7. Gravedad

La gravedad tira del robot hacia abajo. Por eso vuelve al suelo después de saltar.

Fuente: physics

### 8. Colisiones

Los dibujos no sostienen tus pies. Usamos formas invisibles que detectan el suelo y los golpes.

Fuente: physics

### 9. Prefabs

Un prefab es como un molde. Guardamos al robot una vez y lo usamos para crear más jugadores.

Fuente: prefab

### 10. Animación

Movemos los brazos y las piernas un poquito en cada imagen. Así el robot parece caminar.

Fuente: animation

### 11. Tu puesto

El juego compara el avance de todos. Si adelantas a un amigo cambia el número de tu cabeza.

Fuente: project

### 12. Banderas

Cada bandera recuerda hasta dónde llegaste. Si caes el juego te devuelve a ese lugar.

Fuente: project

### 13. Mallas

Una malla tiene puntos unidos por triángulos. Es la estructura que da forma a un objeto 3D.

Fuente: mesh

### 14. Texturas

Una textura es una imagen que viste un objeto. Se parece al dibujo de una camiseta.

Fuente: texture

### 15. Materiales

Un material dice cómo luce una superficie. Puede hacer que parezca brillante o de metal.

Fuente: texture

### 16. Variables

Una variable guarda algo que puede cambiar. La usamos para contar tus banderas y tus puntos.

Fuente: csharp

### 17. Condiciones

El código puede preguntar si estás en el suelo. Solo entonces te deja empezar otro salto.

Fuente: csharp

### 18. Funciones

Una función junta los pasos de una tarea. Tenemos una que te devuelve a tu última bandera.

Fuente: csharp

### 19. Teclado

Las teclas mandan señales. Nuestro programa las convierte en pasos y saltos.

Fuente: project

### 20. Ratón

El ratón mueve la mirada. Girar la cámara te ayuda a descubrir por dónde pasar.

Fuente: project

### 21. Cámara

La cámara es un ojo dentro del juego. La nuestra sigue al Softwarito desde atrás.

Fuente: unity

### 22. Luces

Las luces del juego ayudan a ver las formas. En la noche usamos bordes de neón para guiarte.

Fuente: unity

### 23. Sombras

La sombra te ayuda a calcular dónde caerás. Mira cómo se separa de tus pies cuando saltas.

Fuente: unity

### 24. Escala

La escala cambia el tamaño de las cosas. La usamos para que tu gorra le quede bien al robot.

Fuente: project

### 25. Giros

La rotación hace girar un objeto. Así el robot puede mirar hacia donde corre.

Fuente: project

### 26. Posición

Cada objeto tiene un lugar en el mundo. Guardamos ese lugar con tres números.

Fuente: 3d

### 27. Fuerzas

Un golpe cambia tu movimiento. Por eso un tiburón puede lanzarte fuera del camino.

Fuente: physics

### 28. Motores de juego

Un motor como Unity trae herramientas listas. Así podemos concentrarnos en crear la aventura.

Fuente: unity

### 29. Componentes

Un objeto puede tener varias tareas. Cada componente le añade una como sonar o detectar choques.

Fuente: unity

### 30. Escenas

Una escena organiza los objetos del juego. La de inicio prepara el menú y los demás sistemas.

Fuente: unity

### 31. Conectar equipos

Cada computadora manda noticias de su jugador. Mirror ayuda a que los demás vean lo que hace.

Fuente: mirror

### 32. Mensajes

Al pulsar salto tu equipo envía una petición. El árbitro comprueba si puedes saltar.

Fuente: mirror

### 33. Datos compartidos

Mirror comparte datos que cambian. Así tus amigos ven el color que elegiste para tu robot.

Fuente: mirror

### 34. Esperar mensajes

Un mensaje tarda un poquito en viajar. Ese pequeño retraso se llama latencia.

Fuente: mirror

### 35. La sala

Quien crea la sala también puede jugar. Su equipo recibe a los amigos y revisa las reglas.

Fuente: mirror

### 36. KCP

KCP es el camino que usamos para llevar mensajes entre equipos. Trabaja junto con Mirror.

Fuente: mirror

### 37. Red local

Una red local conecta equipos cercanos. Así podemos jugar juntos en la misma escuela.

Fuente: mirror

### 38. Puntos por tiempo

El programa mide cuánto tardas. Un tiempo más corto te da más puntos para el campeonato.

Fuente: project

### 39. Dos rondas

Guardamos los puntos del día y sumamos los de la noche. El podio usa ese total.

Fuente: project

### 40. Números binarios

Las computadoras representan datos con ceros y unos. Con ellos pueden guardar muchas cosas.

Fuente: project

### 41. Virus informáticos

Un virus informático es un programa que puede dañar archivos y copiarse. Aquí es un enemigo de juego.

Fuente: project

### 42. Archivos

Un archivo guarda información. Los dibujos del juego y sus sonidos también viven en archivos.

Fuente: project

### 43. Recursos

Un recurso puede ser un sonido o un modelo. Combinamos recursos para construir el juego.

Fuente: unity

### 44. Kenney

Usamos algunos dibujos y modelos de Kenney. Sus recursos gratuitos nos ayudaron con el escenario.

Fuente: project

### 45. Nubes

Nuestras nubes usan imágenes con zonas transparentes. Por eso ves el cielo entre sus bordes.

Fuente: texture

### 46. Transparencia

Una parte transparente deja ver lo que hay detrás. El número sobre tu robot no necesita una placa.

Fuente: project

### 47. Sonidos

El sonido también te avisa lo que pasa. Una bandera tiene su propio aviso al tocarla.

Fuente: audio

### 48. Música

La noche tiene su propia música electrónica. Elegimos otro ritmo para que se sienta diferente.

Fuente: audio

### 49. Bucles musicales

Un bucle vuelve a empezar cuando termina. Así la música puede acompañarte toda la carrera.

Fuente: audio

### 50. Volumen

Puedes bajar la música sin quitar los otros sonidos. Cada grupo tiene su propio control.

Fuente: audio

### 51. Python

Usamos Python para preparar la música. Después guardamos el sonido para reproducirlo en Unity.

Fuente: project

### 52. Ritmo

Un ritmo repite golpes siguiendo un pulso. Con números creamos el pulso de nuestra música.

Fuente: audio

### 53. Interfaz

La interfaz te cuenta lo que necesitas saber. Ahí ves tu tiempo y las banderas que llevas.

Fuente: unity

### 54. Guardar elecciones

El juego recuerda tus bailes y tu ropa en este equipo. No tienes que elegirlos cada vez.

Fuente: project

### 55. Baile por código

Nuestros bailes se hacen con instrucciones que giran las piezas del robot. No son videos.

Fuente: animation

### 56. Movimientos suaves

El programa mezcla una pose con la siguiente. Así los brazos no cambian de lugar de golpe.

Fuente: animation

### 57. Diseño de niveles

Diseñar un nivel también es dejar descansos y salidas. Una trampa difícil debe poder superarse.

Fuente: project

### 58. Probar y corregir

Probamos los saltos y los botones para buscar fallos. Tus comentarios ayudan a mejorar el juego.

Fuente: project

### 59. Git

Git guarda versiones del proyecto. Nos ayuda a revisar qué cambió y recuperar trabajo anterior.

Fuente: project

### 60. GitHub

GitHub nos permite compartir el proyecto. El juego listo para abrir va en una carpeta completa.

Fuente: project

### 61. Licencias

Una licencia cuenta cómo puedes usar un recurso ajeno. Revisamos las de los modelos descargados.

Fuente: project

### 62. Compilar

Compilar prepara el juego para abrirlo fuera del editor. Por eso puedes enviarlo a un amigo.

Fuente: unity

### 63. Enemigos digitales

Estos virus son dibujos con píxeles. No infectan tu computadora ni tocan tus archivos.

Fuente: project

### 64. Trampas con aviso

El color amarillo avisa que los pinchos van a salir. Puedes esperar o buscar el lado libre.

Fuente: project