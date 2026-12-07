using UnityEngine;

namespace SoftwareGuys
{
    [CreateAssetMenu(menuName = "Software Guys/Configuración de juego")]
    public class GameSettings : ScriptableObject
    {
        [Header("Movimiento autoritativo")]
        [Min(1)] public float speed = 8;
        [Min(1)] public float acceleration = 34;
        [Min(1)] public float jumpSpeed = 9;
        [Min(1)] public float gravity = 24;
        [Range(0,1)] public float airControl = .65f;
        [Range(0,.3f)] public float coyoteTime = .12f;
        [Range(0,.3f)] public float jumpBuffer = .14f;
        [Header("Carrera")]
        [Range(2,4)] public int maxPlayers = 4;
        [Min(1)] public float countdown = 3;
        [HideInInspector] public float respawnDelay = 1.3f;
        [HideInInspector] public float raceLimit = 480; // Legacy serialized value; no longer limits races.
        [HideInInspector] public float finishGrace = 30;
        [Header("Cámara y educación")]
        [Range(2,12)] public float cameraDistance = 8.25f;
        [Min(5)] public float tipInterval = 38;
    }
}
