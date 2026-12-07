# Consejos educativos de BIT durante la partida

Referencia del contenido que aparece automáticamente en el recuadro de BIT mientras los niños juegan. Son 40 explicaciones cortas sobre cómo se construyó Software Guys. Cada mensaje dura 10 segundos; el intervalo es de 38 segundos. El saludo aparece una sola vez en el encabezado inicial. Los encabezados siguientes muestran el tema.

Los ejemplos y actividades de este archivo sirven de apoyo para docentes y para revisar la investigación. En el juego, las explicaciones se leen durante la carrera.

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

## Las 40 lecciones

### 1. Unity

Unity es nuestro taller digital: reúne personajes, reglas, sonidos y escenarios en un juego.

**En este juego:** Usamos Unity para juntar al Softwarito, las plataformas, los botones y los sonidos.

**Pruébalo:** Busca algo que se vea, algo que se mueva y algo que suene.

Base conceptual: [Unity: objetos y componentes](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/game-objects).

### 2. ¿Qué es 3D?

3D significa ancho, alto y profundidad. ¡Por eso puedes rodear a tu Softwarito con la cámara!

**En este juego:** El personaje y las islas tienen volumen. Puedes verlos desde distintos lados, como una maqueta.

**Pruébalo:** Mueve el ratón y observa al personaje desde un costado.

Base conceptual: [Unity: proyectos 2D y 3D](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/first-time-user/2dor3d).

### 3. Modelo 3D

Un modelo 3D es una figura digital. El Softwarito tiene cabeza, brazos y piernas hechos con formas.

**En este juego:** Creamos las formas del robot y las unimos. Su cuerpo es el dibujo con volumen que ves en pantalla.

**Pruébalo:** Encuentra tres partes que forman el cuerpo del robot.

Base conceptual: [Unity: mallas](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/mesh/components-reference/class).

### 4. Malla

Una malla es una red de puntitos y triángulos que da forma a un modelo 3D.

**En este juego:** Las superficies del robot y de las islas están hechas con triángulos unidos, como piezas de una figura.

**Pruébalo:** Imagina cómo formarías una isla usando piezas de papel.

Base conceptual: [Unity: mallas](https://docs.unity.com/en-us/engine/6000.3/manual/assets-and-media/asset-types/mesh/components-reference/class).

### 5. Textura

Una textura es una imagen que viste una superficie, como un estampado sobre una camiseta.

**En este juego:** Los modelos descargados usan imágenes para añadir detalles. Las nubes también usan imágenes.

**Pruébalo:** Compara la superficie de un árbol con la de una plataforma.

Base conceptual: [Unity: texturas y materiales](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/textures).

### 6. Material

Un material decide cómo se ve una superficie: su color, su brillo y cómo responde a la luz.

**En este juego:** Configuramos materiales para que el traje, los árboles y las plataformas tengan distintos aspectos.

**Pruébalo:** Elige otro color de traje y observa qué cambia.

Base conceptual: [Unity: texturas y materiales](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/textures).

### 7. Programación

Usamos C#, un lenguaje para escribir las instrucciones que siguen los personajes y las trampas.

**En este juego:** Escribimos instrucciones para correr, saltar, cambiar de ropa y comprobar quién llega primero.

**Pruébalo:** Di en voz alta tres instrucciones para dar un salto.

Base conceptual: [Microsoft Learn: C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/overview).

### 8. Variables

Una variable guarda un dato que puede cambiar, como una cajita para contar tus caídas.

**En este juego:** El juego guarda cuántas banderas tocaste, cuántas veces caíste y qué color elegiste.

**Pruébalo:** Toca una bandera y mira qué número cambia en la pantalla.

Base conceptual: [Microsoft Learn: C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/overview).

### 9. Condiciones

Una condición es una regla con un «si». Si estás en el suelo, el juego te permite saltar.

**En este juego:** El código comprueba el suelo y otras reglas antes de aceptar un salto o una llegada.

**Pruébalo:** Prueba un salto desde el suelo y observa cuándo vuelves a apoyarte.

Base: código y comportamiento comprobado del proyecto.

### 10. Funciones

Una función reúne pasos para hacer una tarea, como una pequeña receta dentro del programa.

**En este juego:** Tenemos una función que guarda una bandera y otra que devuelve al personaje al recorrido.

**Pruébalo:** Explica los pasos de volver a la última bandera.

Base conceptual: [Microsoft Learn: C#](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/overview).

### 11. Controles

El teclado y el ratón envían señales. Nuestro código las convierte en movimiento y saltos.

**En este juego:** Leemos WASD, Espacio y el ratón para decidir hacia dónde moverte y mirar.

**Pruébalo:** Pulsa una sola dirección y observa qué hace el personaje.

Base: código y comportamiento comprobado del proyecto.

### 12. Gravedad

La gravedad del juego tira del personaje hacia abajo. Por eso vuelves al suelo después de saltar.

**En este juego:** Programamos una gravedad para que los saltos suban y bajen. Es una simulación que podemos ajustar.

**Pruébalo:** Salta desde un lugar seguro y observa la subida y la bajada.

Base conceptual: [Unity: movimiento y física](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/rigidbody/class-rigidbody).

### 13. Colisiones

Una colisión detecta un choque. Las plataformas tienen formas invisibles para sostener tus pies.

**En este juego:** Además del modelo visible, usamos una forma de colisión para que el personaje no atraviese el suelo.

**Pruébalo:** Camina por una plataforma y observa dónde termina su borde.

Base conceptual: [Unity: movimiento y física](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/rigidbody/class-rigidbody).

### 14. Zonas invisibles

Una zona invisible puede detectar que entraste, sin funcionar como una pared que te detiene.

**En este juego:** Las banderas usan estas zonas para saber que llegaste y guardar tu avance.

**Pruébalo:** Cruza una bandera y comprueba que puedes seguir caminando.

Base: código y comportamiento comprobado del proyecto.

### 15. Fuerzas

Una fuerza puede cambiar tu movimiento. Los tiburones dan un impulso que te lanza al chocar.

**En este juego:** Al tocar un tiburón, el código aplica un impulso lateral y hacia arriba para derribar al personaje.

**Pruébalo:** Desde un lugar seguro, mira en qué dirección cruza un tiburón.

Base conceptual: [Unity: movimiento y física](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/rigidbody/class-rigidbody).

### 16. Animación

Animar es cambiar una figura con el tiempo para que parezca moverse. ¡Así camina el Softwarito!

**En este juego:** El código mueve y gira las partes del robot mientras corres, saltas o bailas.

**Pruébalo:** Mira los brazos y las piernas cuando empiezas a correr.

Base conceptual: [Unity: animación](https://docs.unity.com/en-us/engine/6000.3/manual/animation-section/animation-mecanim/animation-overview).

### 17. Poses

Una pose es una posición del cuerpo. Varias poses cambiando poco a poco pueden formar un baile.

**En este juego:** Combinamos posiciones y giros de las partes del robot para crear sus gestos.

**Pruébalo:** Pulsa 1 y observa cómo cambia la posición del brazo al saludar.

Base: código y comportamiento comprobado del proyecto.

### 18. Cambios suaves

Una transición une dos movimientos poco a poco, para que caminar y saltar no cambien de golpe.

**En este juego:** Suavizamos posiciones y giros al pasar de estar quieto a correr, saltar o recuperarte de un golpe.

**Pruébalo:** Camina, detente y observa cómo se acomoda el cuerpo.

Base: código y comportamiento comprobado del proyecto.

### 19. Escenario

Una escena de Unity organiza objetos del juego, como el escenario de una obra de teatro.

**En este juego:** Nuestra escena de inicio prepara la cámara, los menús y los sistemas que cargan el recorrido.

**Pruébalo:** Nombra tres objetos que pondrías en un escenario nuevo.

Base conceptual: [Unity: objetos y componentes](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/game-objects).

### 20. Objetos preparados

Un prefab es un objeto preparado para volver a usarlo. ¡Como un molde que puedes copiar!

**En este juego:** Guardamos al jugador en un prefab para crear los Softwaritos que participan en cada partida.

**Pruébalo:** En grupo, compara qué partes tienen en común los personajes.

Base conceptual: [Unity: prefabs](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/prefabs).

### 21. Posición

La posición dice dónde está algo. En 3D usamos tres números: uno para cada dirección del espacio.

**En este juego:** Guardamos posiciones para colocar las islas y recordar dónde debes reaparecer.

**Pruébalo:** Muévete a un lado, hacia delante y luego salta hacia arriba.

Base: código y comportamiento comprobado del proyecto.

### 22. Rotación

La rotación sirve para girar un objeto sin cambiar su forma. ¡Así miras en otra dirección!

**En este juego:** Giramos al robot cuando cambia de dirección y a las sierras para que den vueltas.

**Pruébalo:** Da media vuelta y observa qué partes giran contigo.

Base: código y comportamiento comprobado del proyecto.

### 23. Escala

La escala cambia el tamaño de un objeto. Es como agrandar o reducir una figura de plastilina.

**En este juego:** Ajustamos el tamaño de árboles, nubes y accesorios para que encajen en el mundo del juego.

**Pruébalo:** Compara el tamaño de una gorra con el de una isla.

Base: código y comportamiento comprobado del proyecto.

### 24. Cámara

La cámara es el ojo virtual que muestra el mundo. La nuestra sigue al personaje desde atrás.

**En este juego:** Programamos una cámara que se mueve contigo y permite mirar alrededor con el ratón.

**Pruébalo:** Gira la vista sin caminar y observa cómo cambia lo que ves.

Base: código y comportamiento comprobado del proyecto.

### 25. Luces

Las luces virtuales iluminan las figuras. Nos ayudan a distinguir formas y caminos.

**En este juego:** Configuramos luz de día y de noche para que puedas ver al robot y los obstáculos.

**Pruébalo:** Compara los colores del mismo objeto en los dos circuitos.

Base: código y comportamiento comprobado del proyecto.

### 26. Sombras

Una sombra da pistas sobre dónde está un objeto y qué tan cerca está del suelo.

**En este juego:** Unity dibuja sombras del personaje y de las islas para que el mundo tenga más profundidad.

**Pruébalo:** Salta y fíjate en la sombra que queda debajo del personaje.

Base: código y comportamiento comprobado del proyecto.

### 27. Sonidos

Un sonido también da información. El juego usa avisos para acompañar acciones y botones.

**En este juego:** Reproducimos efectos al saltar, tocar banderas y usar botones. Ayudan a entender lo que ocurre.

**Pruébalo:** Escucha qué sonido aparece cuando tocas una bandera.

Base conceptual: [Unity: audio](https://docs.unity.com/en-us/engine/6000.3/manual/audio/overview).

### 28. Música

La música acompaña la aventura. Su volumen puede cambiar sin cambiar el de los efectos.

**En este juego:** Usamos pistas para los menús y los circuitos, con controles separados de volumen.

**Pruébalo:** En Ajustes, baja la música y escucha si aún oyes los efectos.

Base conceptual: [Unity: audio](https://docs.unity.com/en-us/engine/6000.3/manual/audio/overview).

### 29. Interfaz

La interfaz son los botones, textos y dibujos que te ayudan a entender y controlar el juego.

**En este juego:** Creamos botones para elegir personaje y etiquetas para mostrar banderas, puesto y tiempo.

**Pruébalo:** Encuentra dónde se muestra tu avance sin mirar al personaje.

Base conceptual: [Unity: objetos y componentes](https://docs.unity.com/en-us/engine/6000.3/manual/working-with-gameobjects/game-objects).

### 30. Imágenes por segundo

El juego dibuja muchas imágenes seguidas. Al verlas rápido, tu cerebro percibe movimiento.

**En este juego:** La computadora vuelve a dibujar el mundo mientras actualiza la cámara, los personajes y las trampas.

**Pruébalo:** Imagina un cuaderno con un robot que cambia un poquito en cada hoja.

Base: código y comportamiento comprobado del proyecto.

### 31. Assets

Un asset es un recurso del juego: puede ser un modelo, una imagen, un sonido o una animación.

**En este juego:** Combinamos recursos propios con modelos de Kenney y texturas de nubes de WickedInsignia.

**Pruébalo:** Encuentra un modelo 3D, una imagen y un sonido en este juego.

Base: código y comportamiento comprobado del proyecto.

### 32. Nubes transparentes

Una imagen puede tener partes transparentes. Así ves el cielo entre los bordes de nuestras nubes.

**En este juego:** Usamos imágenes descargadas en superficies que miran a la cámara. No son plataformas para caminar.

**Pruébalo:** Mira los bordes de una nube y busca las partes que dejan ver el fondo.

Base conceptual: [Unity: texturas y materiales](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/textures/textures-getting-started/textures).

### 33. Multijugador

Mirror nos ayuda a enviar datos entre las computadoras para que los jugadores compartan la carrera.

**En este juego:** Compartimos movimientos, colores y gestos para que cada equipo vea a los demás participantes.

**Pruébalo:** Con un compañero, saluda con 1 y comprueben si ambos ven el gesto.

Base conceptual: [Mirror: servidor, clientes y sincronización](https://mirror-networking.gitbook.io/docs/manual/general).

### 34. Servidor

El servidor es como un árbitro: revisa las reglas y decide qué llegadas son válidas.

**En este juego:** El equipo que crea la sala revisa las banderas y los golpes para que todos sigan las mismas reglas.

**Pruébalo:** Explica por qué no sería justo saltarse todas las banderas.

Base conceptual: [Mirror: servidor, clientes y sincronización](https://mirror-networking.gitbook.io/docs/manual/general).

### 35. Viaje de datos

Los mensajes tardan un poquito en viajar entre equipos. A ese retraso le llamamos latencia.

**En este juego:** Para jugar juntos, las computadoras envían datos. La conexión puede cambiar cuánto tardan en llegar.

**Pruébalo:** Piensa en cómo cambia un juego cuando un mensaje llega tarde.

Base conceptual: [Mirror: servidor, clientes y sincronización](https://mirror-networking.gitbook.io/docs/manual/general).

### 36. Guardar el avance

Una bandera guarda tu avance en esta carrera. Si caes, el programa sabe a qué lugar devolverte.

**En este juego:** Recordamos la última bandera válida mientras dura la partida; no es una partida guardada para mañana.

**Pruébalo:** Toca una bandera y observa dónde reapareces después de caer.

Base: código y comportamiento comprobado del proyecto.

### 37. Diseño de niveles

Diseñar un nivel es decidir dónde van los caminos, los descansos y los obstáculos.

**En este juego:** Separamos plataformas y trampas para que puedas ver el peligro y elegir cuándo avanzar.

**Pruébalo:** Busca un lugar seguro desde el que puedas estudiar la siguiente trampa.

Base: código y comportamiento comprobado del proyecto.

### 38. Pruebas

Probar un juego ayuda a encontrar errores. Repetimos acciones para revisar si las reglas funcionan.

**En este juego:** Comprobamos botones, banderas, golpes y partidas. Después corregimos los problemas que encontramos.

**Pruébalo:** Prueba el mismo salto dos veces y compara qué cambió.

Base: código y comportamiento comprobado del proyecto.

### 39. Licencias

Una licencia explica cómo se puede usar un recurso creado por otra persona. ¡Hay que revisarla!

**En este juego:** Guardamos las licencias y los autores de los modelos y de las nubes que descargamos.

**Pruébalo:** Abre Créditos y descubre quién creó algunos de los recursos.

Base: código y comportamiento comprobado del proyecto.

### 40. Juego terminado

Compilar prepara los programas y recursos para que puedas abrir el juego en tu computadora.

**En este juego:** Creamos una versión para Windows que incluye el programa y los archivos que necesita para funcionar.

**Pruébalo:** Piensa qué pasaría si solo tuvieras el dibujo del robot, pero no sus instrucciones.

Base: código y comportamiento comprobado del proyecto.

