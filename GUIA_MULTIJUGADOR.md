# Multijugador

## LAN entre computadoras

1. Conecta los equipos a la misma red local. Algunas redes universitarias aíslan clientes; consulta al administrador si no permiten comunicación entre equipos.
2. Ejecuta Software Guys en el equipo que será host. Usa un nombre de 1–16 caracteres, puerto UDP **7777** y **Crear partida**.
3. En ese equipo, consulta `ipconfig` y localiza la IPv4 de la conexión LAN. `127.0.0.1` solo sirve para conectarse al mismo equipo.
4. En los demás equipos, introduce esa IPv4 y el mismo puerto. Pulsa **Unirse a partida**.
5. Elige personaje, prenda y accesorio desde Softwaritos. Cambiar apariencia cancela tu estado de preparado.
6. Todos deben pulsar **Preparado**. Con al menos dos participantes, el host selecciona un mapa y pulsa **Iniciar partida** o Enter.
7. Tras el podio, el host puede regresar a la sala para otra carrera.

La sala admite como máximo cuatro conexiones. La práctica permite una. La pausa abre un menú local y no congela el servidor. No se admiten participantes nuevos durante una carrera. Si el host se desconecta, los clientes regresan al menú con un mensaje; no hay migración de host.

## Qué se sincroniza

Mirror transmite nombres e identificadores de personaje, ropa y accesorio; no envía modelos completos. El servidor simula Rigidbody, procesa las entradas y decide checkpoints, muertes, reapariciones, tiempos, ganador y resultados. NetworkTransformReliable interpola posiciones remotas y NetworkAnimator transmite parámetros. Los obstáculos periódicos usan NetworkTime y parámetros comunes; las pelotas se generan en el servidor y comparten origen, velocidad y tiempo.

## Internet

No hay relay, matchmaking, descubrimiento LAN ni servicio comercial. Una conexión directa por Internet requiere una dirección pública alcanzable, configuración de NAT y encaminamiento del puerto UDP elegido al host, además de las autorizaciones correspondientes del firewall. CGNAT puede impedirlo. Este escenario no se considera comprobado automáticamente.

## Diagnósticos locales

La compilación de desarrollo reconoce `--sg-check --role host --players 2 --port 7781` y `--sg-check --role client --id 1 --port 7781`. Inicia primero el host y después el cliente. Para tres o cuatro participantes cambia `--players` y lanza los clientes adicionales con identificadores 2 y 3. Añade `--level 1` al host para el recorrido nocturno.

Se trata de una prueba de conexiones y reglas; las llamadas internas de validación no demuestran que una persona haya completado el recorrido. Los resultados ejecutados se registran por separado en REPORTE_DE_PRUEBAS.md.
