using UnityEngine;

namespace SoftwareGuys
{
    [CreateAssetMenu(menuName="Software Guys/Conceptos de BIT")]
    public class EducationalTipDatabase : ScriptableObject
    {
        [TextArea(2,5)] public string[] tips={
            "Unity: el motor que organiza los mundos, las físicas y las reglas de esta carrera.",
            "Mirror: conecta a los participantes y comparte el estado de la partida.",
            "C#: el lenguaje con el que se programan mis movimientos.",
            "3D: este mundo tiene ancho, alto y profundidad.",
            "2D: un juego puede usar dos dimensiones para su recorrido.",
            "Cliente: tu computadora recibe el estado de la carrera y envía tus controles.",
            "Servidor: comprueba las reglas y decide quién cruzó primero.",
            "Latencia: el tiempo que tarda un mensaje en viajar por la red.",
            "Sincronización: ayuda a que todos veamos el mismo estado de la carrera.",
            "Rigidbody: permite que un objeto participe en la simulación física.",
            "Collider: define la forma que utiliza un objeto para detectar contactos.",
            "Prefab: una plantilla reutilizable para crear objetos del juego.",
            "GameObject: un objeto de Unity que puede contener distintos componentes.",
            "Componentes: cada uno añade una capacidad concreta a un objeto.",
            "Script: instrucciones que definen el comportamiento de un componente.",
            "Animator: organiza los estados y las transiciones de animación.",
            "FPS: cuadros dibujados por segundo; la estabilidad mejora la experiencia.",
            "Material: describe cómo una superficie responde a la luz.",
            "Textura: una imagen que puede dar color o detalle a una superficie.",
            "Renderizado: transforma la escena en la imagen que ves en pantalla.",
            "Gravedad: acelera los objetos hacia abajo durante la simulación.",
            "Checkpoint: guarda un punto válido al que regresar cuando te caes.",
            "Multijugador: varias personas interactúan en una misma partida.",
            "Objetos y clases: permiten organizar datos y comportamientos relacionados.",
            "Optimización: reduce trabajo innecesario para aprovechar mejor la computadora."
        };
    }
}
