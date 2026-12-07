using UnityEngine;

namespace SoftwareGuys
{
    public static class FeedbackEffects
    {
        static Material material;
        public static void Burst(Vector3 position,Color color,int count)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            var go=new GameObject("VFX_Feedback");go.transform.position=position;
            var system=go.AddComponent<ParticleSystem>();system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            var main=system.main;main.duration=.5f;main.loop=false;main.startLifetime=.7f;main.startSpeed=3;main.startSize=.12f;main.startColor=color;main.gravityModifier=.6f;main.maxParticles=80;
            var emission=system.emission;emission.rateOverTime=0;emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
            if(material==null)
            {
                var shader=Shader.Find("Particles/Standard Unlit");
                if(shader==null)shader=Shader.Find("Standard");
                if(shader==null){Object.Destroy(go);return;}
                material=new Material(shader);
            }
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial=material;
            system.Play();Object.Destroy(go,1.5f);
        }
    }
}
