using System;
using System.Security.Cryptography;
namespace SoftwareGuys
{
    public static class RoomCode
    {
        public const int Protocol=20261209;
        public const long DiscoveryHandshake=0x5347524F4F4D3031L;
        public const int DiscoveryPort=47841;
        const string Alphabet="ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        public static string NewCode()
        {var bytes=new byte[6];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);var chars=new char[6];for(int i=0;i<6;i++)chars[i]=Alphabet[bytes[i]%Alphabet.Length];return new string(chars);}
        public static string Normalize(string value)
        {
            if(string.IsNullOrWhiteSpace(value)||value.Length>24)return "";
            value=value.Trim().ToUpperInvariant().Replace("-","").Replace(" ","");if(value.Length==10&&value.StartsWith("GUYS",StringComparison.Ordinal))value=value.Substring(4);
            if(value.Length!=6)return "";foreach(char c in value)if(Alphabet.IndexOf(c)<0)return "";return value;
        }
        public static string Display(string code)=>Normalize(code).Length==6?"GUYS-"+Normalize(code):"";
        public static byte JoinStatus(bool lobby,int players,int capacity)=>!lobby?(byte)2:players>=capacity?(byte)1:(byte)0;
        public static bool Accepts(string expected,string incoming,int protocol)=>protocol==Protocol&&Normalize(expected).Length==6&&Normalize(expected)==Normalize(incoming);
    }
}
