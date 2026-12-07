using System;
using System.Net;
using UnityEngine;

namespace SoftwareGuys
{
    public enum RacePhase : byte { Lobby, Countdown, Racing, RoundResults, Results }

    public static class GameRules
    {
        public const int CharacterCount = 4;
        public const int AccessoryCount = 12;
        public static readonly string[] CharacterNames = { "NOVA", "PIXEL", "BYTE", "ECHO" };
        public static readonly Color[] CharacterColors = { new Color(.03f,.69f,.82f), new Color(1,.43f,.09f), new Color(.42f,.76f,.13f), new Color(.51f,.25f,.79f) };
        public static readonly string[] AccessoryNames = { "Sin gorro", "Audífonos", "Mochila", "Corona", "Gorra", "Gorro de lana", "Vaquero", "Mago", "Conejito", "Pirata", "Visera", "Flor" };
        public static readonly string[] OutfitNames = { "Clásico", "Chaqueta", "Sudadera", "Deportivo", "Superhéroe", "Ninja", "Arcoíris" };
        public static readonly string[] LevelNames = { "Isla Aventura", "Fábrica Lunar" };
        public static readonly string[] PaintNames={"Turquesa","Mandarina","Lima","Uva","Fresa","Rosa","Sol","Azul","Menta","Nieve","Chocolate","Noche"};
        public static readonly Color[] PaintColors={new Color(.03f,.78f,.9f),new Color(1,.43f,.08f),new Color(.5f,.88f,.12f),new Color(.57f,.27f,.9f),new Color(.95f,.14f,.25f),new Color(1,.42f,.72f),new Color(1,.8f,.08f),new Color(.12f,.4f,1),new Color(.22f,.92f,.65f),new Color(.92f,.96f,1),new Color(.45f,.23f,.12f),new Color(.12f,.15f,.25f)};
        public static readonly string[] PatternNames={"Liso","Rayas","Lunares","Dos colores"};
        public static readonly string[] EmoteNames={"Saludo","Baile loco","Robot","Victoria","Aplausos","Take the L","Floss","Disco","Shuffle","Corazón","Electro","Break"};
        public static string Rank(int checkpoint)=>checkpoint<2?"NOVATO":checkpoint<5?"JUNIOR":checkpoint<8?"PRO":"SENIOR";
        public static bool EmoteAllowed(int value,bool dead,bool knocked,bool countdown,bool coolingDown)=>value>=0&&value<EmoteNames.Length&&!dead&&!knocked&&!countdown&&!coolingDown;
        public static bool ValidStyle(int color,int pattern)=>color>=0&&color<PaintColors.Length&&pattern>=0&&pattern<PatternNames.Length;
        public static bool ValidAppearance(int character, int outfit, int accessory) => character >= 0 && character < 4 && outfit >= 0 && outfit < OutfitNames.Length && accessory >= 0 && accessory < AccessoryCount;
        public static bool CanAdvanceCheckpoint(int current, int incoming, int total) => incoming == current + 1 && incoming < total;
        public static bool ValidInput(Vector2 value, float yaw) => float.IsFinite(value.x) && float.IsFinite(value.y) && float.IsFinite(yaw) && value.sqrMagnitude <= 1.01f;
        public static bool ValidAddress(string address, string port, out ushort parsedPort) => ushort.TryParse(port, out parsedPort) && parsedPort > 0 && IPAddress.TryParse(address, out _);
        public static string CleanName(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";
            value = value.Trim();
            if (value.Length > 16) return "";
            foreach (char c in value) if (char.IsControl(c) || c == '<' || c == '>') return "";
            return value;
        }
        public static string FormatTime(double seconds) => $"{(int)Math.Max(0,seconds)/60:00}:{(int)Math.Max(0,seconds)%60:00}";
    }
}
