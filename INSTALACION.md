# Instalación

## Herramientas comprobadas

- Unity Editor 6000.3.26f1 instalado en `C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe`.
- Módulo Windows Standalone para producir la compilación de 64 bits.
- Mirror 96.11.6 incluido en el proyecto, con KCP. No hace falta comprar ni importar otro paquete de red.
- Dependencias exactas de Unity en `Packages/manifest.json` y resolución en `Packages/packages-lock.json`.

No cambies la versión del editor antes de hacer una copia del proyecto. Unity puede reconstruir `Library` al abrirlo por primera vez; esa carpeta no forma parte del código fuente.

## Abrir y ejecutar

1. Añade esta carpeta desde Unity Hub.
2. Espera a que termine la importación y abre `Assets/SoftwareGuys/Scenes/Bootstrap.unity`.
3. Comprueba la consola y pulsa Play.
4. Usa **Practicar** para una sala individual o consulta la guía LAN.

Las preferencias se guardan con PlayerPrefs bajo la compañía y producto Software Guys. Nombre, aspecto, audio, cámara, resolución y calidad son locales a cada computadora. Las instancias abiertas con la misma cuenta comparten preferencias en disco; la apariencia de una conexión activa se mantiene sincronizada por el servidor.

## Herramientas del editor

El menú **Software Guys** permite preparar el proyecto, generar Softwaritos, materiales, prefabs, ropa, accesorios, animaciones y los dos niveles, validar la estructura y compilar Windows. Las herramientas conservan los recursos existentes para no sobrescribir cambios manuales. Una modificación del generador no reemplaza automáticamente un prefab ya creado.

## Compilar

1. Abre Bootstrap y guarda tus cambios.
2. Elige **Software Guys > Validate Project**.
3. Elige **Software Guys > Build Windows**.
4. Copia la carpeta completa `Builds/Windows/SoftwareGuys` a la otra computadora.

El comando de compilación utiliza Mono, Windows x86_64 y opciones de desarrollo para habilitar diagnósticos. El build incluye Bootstrap; los recorridos se cargan como prefabs editables. No depende de un servidor externo.

El comando reproducible es:

```powershell
& 'C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe' -batchmode -nographics -quit -projectPath $PWD.Path -executeMethod SoftwareGuys.Editor.SoftwareGuysProjectSetup.BuildWindows -logFile build.log
```

## Problemas habituales

- Un error de importación debe resolverse antes de jugar. No importes Mirror de nuevo encima de esta versión.
- Si falta la fuente, revisa `Assets/TextMesh Pro/Resources`. Setup Project importa TMP Essential Resources desde el paquete UGUI instalado.
- Si un puerto está ocupado, elige otro y usa el mismo número en todos los participantes.
- Las pruebas no requieren modificar la configuración de seguridad del sistema. Para LAN real, el usuario debe revisar las autorizaciones de su red y firewall.
