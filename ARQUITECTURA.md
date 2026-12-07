# Arquitectura

## Flujo

Bootstrap contiene la cámara, luz, director de recorridos, interfaz, audio, pool de pelotas y NetworkManager. El servidor crea `PF_NetworkRace` y Mirror crea un `PF_Player_NetworkSoftwarito` por conexión. Los jugadores permanecen en la misma escena; el estado compartido cambia entre sala, cuenta regresiva, carrera y resultados. La carrera usa los prefabs de nivel referenciados en CourseBuilder, lo que evita cambios de escena innecesarios en la red.

Se utiliza el pipeline integrado de Unity con materiales Standard. URP era opcional en el prompt y no se añadió como dependencia; los shaders y la iluminación deben adaptarse si se decide migrar más adelante.

NetworkRaceManager define la máquina de estados y un tiempo de inicio en NetworkTime. El host solo puede iniciar si todos tienen nombre y están preparados. El servidor teletransporta a los participantes a la salida y bloquea su física de movimiento hasta terminar la cuenta regresiva.

## Autoridad y validación

PlayerMovement recibe entradas normalizadas y un ángulo de cámara mediante un Command no fiable limitado a 30 envíos por segundo desde el cliente. Rechaza valores no finitos y magnitudes fuera de rango; al dejar de recibir entradas, las borra. Solo el servidor escribe la velocidad, aplica gravedad y autoriza saltos con coyote time y buffer.

Los checkpoints, el agua y la meta son colliders trigger procesados únicamente en el servidor. Solo se acepta el siguiente checkpoint. No existe un Command para establecer ganador, checkpoint ni posición. La meta exige todos los checkpoints y rechaza llegadas repetidas. El primer resultado abre un plazo para que terminen los demás; el límite total también cierra la carrera. Los participantes que no llegan figuran como «No terminó».

La conexión del host se comprueba contra `NetworkServer.localConnection`. El cliente no puede concederse permiso mediante un campo sincronizado. Apariencias y nombres se validan en el servidor, se transmiten como identificadores y se rechazan cambios durante la carrera.

## Modelos y animación

SoftwaritoModel genera una malla suave con parámetros de superelipsoide y la reutiliza en casco, cuerpo, manos y botas. El cuerpo visual no usa cápsulas de Unity. La cápsula física es invisible y sirve únicamente para colisiones. Se comparten proporciones y materiales entre los cuatro personajes. Los símbolos se modelan como piezas separadas y los accesorios usan sockets.

Animator contiene un Blend Tree de locomoción y estados seleccionados mediante el parámetro entero Action. PlayerAnimationController elige entre 23 acciones a partir de movimiento, contacto con suelo, velocidad vertical, impactos, muerte, reaparición y resultados. Añade una capa procedural de expresión, respiración y parpadeo. La aceleración y el frenado derivan de cambios de velocidad; la mirada, saludo e idle divertido alternan durante la espera. Impactos, tipo de muerte y ventana de reaparición se sincronizan desde el servidor. Los clips y las transiciones de cada acción son editables. No se utiliza un rig humanoide externo.

## Escenarios y red

Los prefabs de los mapas se construyen una vez con herramientas del editor y pueden editarse en Unity. CourseBuilder también puede reconstruir un recorrido cuando falta un prefab. NetworkObstacleController usa el reloj compartido para movimientos periódicos; no emplea azar independiente entre clientes. Las colisiones relevantes pertenecen al servidor, que transmite el movimiento resultante del jugador.

ProjectilePool mantiene como máximo 16 objetos de red reutilizables. NetworkProjectile calcula la trayectoria desde un origen, una velocidad y una marca temporal sincronizados. La colisión se habilita solo en el servidor. Los efectos visuales breves son locales y no intervienen en las reglas.

## Límites del diseño

El movimiento es autoritativo sin predicción ni reconciliación; en una red con latencia alta se percibe retraso. La validación no es un sistema antitrampas de producción. Los mensajes de desconexión son generales porque el transporte puede cerrar la conexión antes de transmitir una causa detallada. Las pruebas de loopback no demuestran comportamiento en dos equipos físicos.
