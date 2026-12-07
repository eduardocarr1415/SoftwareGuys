using UnityEngine;
namespace SoftwareGuys
{
    public static class RaceHudPolicy
    {
        public const float ControlSeconds=5;
        public const float FirstTip=15;
        public const float TipPeriod=38;
        public const float TipDuration=10f;
        public static bool Controls(double elapsed,bool dismissed)=>!dismissed&&elapsed>=-6&&elapsed<ControlSeconds;
        public static bool Tip(double elapsed,bool enabled,bool dead)=>enabled&&!dead&&elapsed>=FirstTip&&(elapsed-FirstTip)%TipPeriod<TipDuration;
        public static readonly string[] Tips=System.Array.ConvertAll(BitLessons.All,lesson=>lesson.Text);
    }
}
