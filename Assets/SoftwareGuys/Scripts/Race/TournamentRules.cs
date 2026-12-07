using System;
namespace SoftwareGuys
{
    public static class TournamentRules
    {
        public const double ScoreboardSeconds=9;
        public static int Points(double seconds)=>double.IsFinite(seconds)&&seconds>0?(int)Math.Max(1,Math.Round(100000/Math.Max(1,seconds))):0;
        public static int Compare(int scoreA,double timeA,int slotA,int scoreB,double timeB,int slotB)
        {int n=scoreB.CompareTo(scoreA);if(n==0)n=timeA.CompareTo(timeB);return n==0?slotA.CompareTo(slotB):n;}
    }
    public static class EmoteLoadout
    {
        public const uint Default=0x43210;
        public static int At(uint packed,int slot)=>slot>=0&&slot<5?(int)((packed>>(slot*4))&15):-1;
        public static bool Valid(uint packed)
        {if((packed>>20)!=0)return false;int seen=0;for(int i=0;i<5;i++){int id=At(packed,i);if(id>=GameRules.EmoteNames.Length||(seen&(1<<id))!=0)return false;seen|=1<<id;}return true;}
        public static uint Equip(uint packed,int slot,int id)
        {if(!Valid(packed)||slot<0||slot>4||id<0||id>=GameRules.EmoteNames.Length)return packed;int old=At(packed,slot);for(int i=0;i<5;i++)if(At(packed,i)==id)packed=Set(packed,i,old);return Set(packed,slot,id);}
        static uint Set(uint p,int s,int id)=>(p&~(15u<<(s*4)))|((uint)id<<(s*4));
        public static uint Load(){uint p=unchecked((uint)UnityEngine.PlayerPrefs.GetInt("emoteLoadout",(int)Default));return Valid(p)?p:Default;}
    }
}
