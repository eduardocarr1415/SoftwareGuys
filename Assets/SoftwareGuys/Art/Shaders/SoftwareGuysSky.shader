Shader "SoftwareGuys/GradientSky"
{
 Properties { _Top("Cenit",Color)=(.08,.42,.8,1) _Horizon("Horizonte",Color)=(.65,.87,1,1) _Stars("Estrellas",Float)=0 }
 SubShader
 {
  Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
  Cull Off ZWrite Off
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Top,_Horizon;float _Stars;
   struct v2f{float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
   v2f vert(float4 vertex:POSITION){v2f o;o.pos=UnityObjectToClipPos(vertex);o.dir=vertex.xyz;return o;}
   fixed4 frag(v2f i):SV_Target
   {
    float3 d=normalize(i.dir);float up=saturate(d.y);float3 color=lerp(_Horizon.rgb,_Top.rgb,pow(up,.55));
    float2 grid=floor(float2(atan2(d.z,d.x),asin(d.y))*float2(155,155));
    float seed=frac(sin(dot(grid,float2(127.1,311.7)))*43758.5453);
    float2 cell=frac(float2(atan2(d.z,d.x),asin(d.y))*155)-.5;float star=step(.99,seed)*(1-smoothstep(.03,.13,length(cell)))*saturate(d.y*5)*_Stars;color+=star*float3(.6,.75,1);
    float disk=smoothstep(.9975,.999, dot(d,normalize(float3(-.35,.55,.45))));color+=disk*lerp(float3(.9,.7,.35),float3(.5,.65,.9),_Stars);
    return fixed4(color,1);
   }
   ENDCG
  }
 }
 Fallback Off
}
