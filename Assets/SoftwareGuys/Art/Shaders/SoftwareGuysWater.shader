Shader "SoftwareGuys/StylizedWater"
{
 Properties { _Color("Agua profunda",Color)=(.025,.19,.28,1) _Foam("Reflejos",Color)=(.12,.48,.56,1) }
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  CGPROGRAM
  #pragma surface surf Standard vertex:vert fullforwardshadows
  #pragma target 3.0
  fixed4 _Color,_Foam;
  struct Input{float3 worldPos;};
  void vert(inout appdata_full v){float3 p=mul(unity_ObjectToWorld,v.vertex).xyz;v.vertex.y+=(sin(p.x*.26+_Time.y*.7)+sin(p.z*.19-_Time.y*.5))*.018;}
  void surf(Input IN,inout SurfaceOutputStandard o)
  {
   float wave=sin(IN.worldPos.x*.7+IN.worldPos.z*.23+_Time.y*.65)*sin(IN.worldPos.z*.45-_Time.y*.45);
   float glint=smoothstep(.78,.98,wave);o.Albedo=lerp(_Color.rgb,_Foam.rgb,glint*.22+wave*.03);
   o.Normal=normalize(float3(sin(IN.worldPos.x*.4+_Time.y)*.06,cos(IN.worldPos.z*.3-_Time.y)*.06,1));
   o.Smoothness=.28;o.Metallic=0;o.Emission=_Color.rgb*.08;o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Diffuse"
}
