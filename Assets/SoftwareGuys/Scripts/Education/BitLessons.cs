using System;
namespace SoftwareGuys
{
    public readonly struct BitLesson
    {
        public readonly string Title,Text,Example,TryIt,Source;
        public BitLesson(string title,string text,string example,string tryIt,string source)
        {Title=title;Text=text;Example=example;TryIt=tryIt;Source=source;}
    }
    public static class BitLessons
    {
        public const string Greeting="BIT · ¡HOLA INGENIERO!";
        public static readonly BitLesson[] All={
            new BitLesson("Unity","Unity es el taller digital donde juntamos todo para crear este juego.","","","unity"),
            new BitLesson("Mundo 3D","3D quiere decir ancho y alto y profundidad. Por eso puedes mirar al robot desde todos los lados.","","","3d"),
            new BitLesson("Mirror","Mirror ayuda a que tu computadora y la de tu amigo compartan la misma carrera.","","","mirror"),
            new BitLesson("C#","Escribimos las reglas con C#. Es el lenguaje que usamos para decirle al robot cómo moverse.","","","csharp"),
            new BitLesson("El árbitro","La computadora que crea la sala hace de árbitro. Revisa las banderas y los puntos de todos.","","","mirror"),
            new BitLesson("Modelos 3D","Un modelo 3D es una figura hecha en la computadora. Nuestro robot se forma con varias piezas.","","","mesh"),
            new BitLesson("Gravedad","La gravedad tira del robot hacia abajo. Por eso vuelve al suelo después de saltar.","","","physics"),
            new BitLesson("Colisiones","Los dibujos no sostienen tus pies. Usamos formas invisibles que detectan el suelo y los golpes.","","","physics"),
            new BitLesson("Prefabs","Un prefab es como un molde. Guardamos al robot una vez y lo usamos para crear más jugadores.","","","prefab"),
            new BitLesson("Animación","Movemos los brazos y las piernas un poquito en cada imagen. Así el robot parece caminar.","","","animation"),
            new BitLesson("Tu puesto","El juego compara el avance de todos. Si adelantas a un amigo cambia el número de tu cabeza.","","","project"),
            new BitLesson("Banderas","Cada bandera recuerda hasta dónde llegaste. Si caes el juego te devuelve a ese lugar.","","","project"),
            new BitLesson("Mallas","Una malla tiene puntos unidos por triángulos. Es la estructura que da forma a un objeto 3D.","","","mesh"),
            new BitLesson("Texturas","Una textura es una imagen que viste un objeto. Se parece al dibujo de una camiseta.","","","texture"),
            new BitLesson("Materiales","Un material dice cómo luce una superficie. Puede hacer que parezca brillante o de metal.","","","texture"),
            new BitLesson("Variables","Una variable guarda algo que puede cambiar. La usamos para contar tus banderas y tus puntos.","","","csharp"),
            new BitLesson("Condiciones","El código puede preguntar si estás en el suelo. Solo entonces te deja empezar otro salto.","","","csharp"),
            new BitLesson("Funciones","Una función junta los pasos de una tarea. Tenemos una que te devuelve a tu última bandera.","","","csharp"),
            new BitLesson("Teclado","Las teclas mandan señales. Nuestro programa las convierte en pasos y saltos.","","","project"),
            new BitLesson("Ratón","El ratón mueve la mirada. Girar la cámara te ayuda a descubrir por dónde pasar.","","","project"),
            new BitLesson("Cámara","La cámara es un ojo dentro del juego. La nuestra sigue al Softwarito desde atrás.","","","unity"),
            new BitLesson("Luces","Las luces del juego ayudan a ver las formas. En la noche usamos bordes de neón para guiarte.","","","unity"),
            new BitLesson("Sombras","La sombra te ayuda a calcular dónde caerás. Mira cómo se separa de tus pies cuando saltas.","","","unity"),
            new BitLesson("Escala","La escala cambia el tamaño de las cosas. La usamos para que tu gorra le quede bien al robot.","","","project"),
            new BitLesson("Giros","La rotación hace girar un objeto. Así el robot puede mirar hacia donde corre.","","","project"),
            new BitLesson("Posición","Cada objeto tiene un lugar en el mundo. Guardamos ese lugar con tres números.","","","3d"),
            new BitLesson("Fuerzas","Un golpe cambia tu movimiento. Por eso un tiburón puede lanzarte fuera del camino.","","","physics"),
            new BitLesson("Motores de juego","Un motor como Unity trae herramientas listas. Así podemos concentrarnos en crear la aventura.","","","unity"),
            new BitLesson("Componentes","Un objeto puede tener varias tareas. Cada componente le añade una como sonar o detectar choques.","","","unity"),
            new BitLesson("Escenas","Una escena organiza los objetos del juego. La de inicio prepara el menú y los demás sistemas.","","","unity"),
            new BitLesson("Conectar equipos","Cada computadora manda noticias de su jugador. Mirror ayuda a que los demás vean lo que hace.","","","mirror"),
            new BitLesson("Mensajes","Al pulsar salto tu equipo envía una petición. El árbitro comprueba si puedes saltar.","","","mirror"),
            new BitLesson("Datos compartidos","Mirror comparte datos que cambian. Así tus amigos ven el color que elegiste para tu robot.","","","mirror"),
            new BitLesson("Esperar mensajes","Un mensaje tarda un poquito en viajar. Ese pequeño retraso se llama latencia.","","","mirror"),
            new BitLesson("La sala","Quien crea la sala también puede jugar. Su equipo recibe a los amigos y revisa las reglas.","","","mirror"),
            new BitLesson("KCP","KCP es el camino que usamos para llevar mensajes entre equipos. Trabaja junto con Mirror.","","","mirror"),
            new BitLesson("Red local","Una red local conecta equipos cercanos. Así podemos jugar juntos en la misma escuela.","","","mirror"),
            new BitLesson("Puntos por tiempo","El programa mide cuánto tardas. Un tiempo más corto te da más puntos para el campeonato.","","","project"),
            new BitLesson("Dos rondas","Guardamos los puntos del día y sumamos los de la noche. El podio usa ese total.","","","project"),
            new BitLesson("Números binarios","Las computadoras representan datos con ceros y unos. Con ellos pueden guardar muchas cosas.","","","project"),
            new BitLesson("Virus informáticos","Un virus informático es un programa que puede dañar archivos y copiarse. Aquí es un enemigo de juego.","","","project"),
            new BitLesson("Archivos","Un archivo guarda información. Los dibujos del juego y sus sonidos también viven en archivos.","","","project"),
            new BitLesson("Recursos","Un recurso puede ser un sonido o un modelo. Combinamos recursos para construir el juego.","","","unity"),
            new BitLesson("Kenney","Usamos algunos dibujos y modelos de Kenney. Sus recursos gratuitos nos ayudaron con el escenario.","","","project"),
            new BitLesson("Nubes","Nuestras nubes usan imágenes con zonas transparentes. Por eso ves el cielo entre sus bordes.","","","texture"),
            new BitLesson("Transparencia","Una parte transparente deja ver lo que hay detrás. El número sobre tu robot no necesita una placa.","","","project"),
            new BitLesson("Sonidos","El sonido también te avisa lo que pasa. Una bandera tiene su propio aviso al tocarla.","","","audio"),
            new BitLesson("Música","La noche tiene su propia música electrónica. Elegimos otro ritmo para que se sienta diferente.","","","audio"),
            new BitLesson("Bucles musicales","Un bucle vuelve a empezar cuando termina. Así la música puede acompañarte toda la carrera.","","","audio"),
            new BitLesson("Volumen","Puedes bajar la música sin quitar los otros sonidos. Cada grupo tiene su propio control.","","","audio"),
            new BitLesson("Python","Usamos Python para preparar la música. Después guardamos el sonido para reproducirlo en Unity.","","","project"),
            new BitLesson("Ritmo","Un ritmo repite golpes siguiendo un pulso. Con números creamos el pulso de nuestra música.","","","audio"),
            new BitLesson("Interfaz","La interfaz te cuenta lo que necesitas saber. Ahí ves tu tiempo y las banderas que llevas.","","","unity"),
            new BitLesson("Guardar elecciones","El juego recuerda tus bailes y tu ropa en este equipo. No tienes que elegirlos cada vez.","","","project"),
            new BitLesson("Baile por código","Nuestros bailes se hacen con instrucciones que giran las piezas del robot. No son videos.","","","animation"),
            new BitLesson("Movimientos suaves","El programa mezcla una pose con la siguiente. Así los brazos no cambian de lugar de golpe.","","","animation"),
            new BitLesson("Diseño de niveles","Diseñar un nivel también es dejar descansos y salidas. Una trampa difícil debe poder superarse.","","","project"),
            new BitLesson("Probar y corregir","Probamos los saltos y los botones para buscar fallos. Tus comentarios ayudan a mejorar el juego.","","","project"),
            new BitLesson("Git","Git guarda versiones del proyecto. Nos ayuda a revisar qué cambió y recuperar trabajo anterior.","","","project"),
            new BitLesson("GitHub","GitHub nos permite compartir el proyecto. El juego listo para abrir va en una carpeta completa.","","","project"),
            new BitLesson("Licencias","Una licencia cuenta cómo puedes usar un recurso ajeno. Revisamos las de los modelos descargados.","","","project"),
            new BitLesson("Compilar","Compilar prepara el juego para abrirlo fuera del editor. Por eso puedes enviarlo a un amigo.","","","unity"),
            new BitLesson("Enemigos digitales","Estos virus son dibujos con píxeles. No infectan tu computadora ni tocan tus archivos.","","","project"),
            new BitLesson("Trampas con aviso","El color amarillo avisa que los pinchos van a salir. Puedes esperar o buscar el lado libre.","","","project"),
        };
        public static BitLesson At(int number)=>All[Math.Max(0,number)%All.Length];
        public static string Heading(int number)=>number==0?Greeting:"BIT · "+At(number).Title.ToUpperInvariant();
    }
}
