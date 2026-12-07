Shader "SoftwareGuys/PartyOutfit"
{
 Properties { [HideInInspector] _MainTex("Base",2D)="white"{} _Color("Color",Color)=(.1,.8,.9,1) _Pattern("Dibujo",Float)=0 }
 SubShader {
 Tags {"RenderType"="Opaque"}
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 fixed4 _Color;float _Pattern;
 struct Input {float2 uv_MainTex;}; sampler2D _MainTex;
 void surf(Input IN,inout SurfaceOutputStandard o){float2 uv=IN.uv_MainTex;float mask=0;
 if(_Pattern>.5&&_Pattern<1.5)mask=step(.5,frac(uv.y*7+uv.x*2));
 if(_Pattern>1.5&&_Pattern<2.5)mask=1-smoothstep(.17,.22,length(frac(uv*float2(10,7))-.5));
 if(_Pattern>2.5)mask=step(.5,uv.y);
 o.Albedo=lerp(_Color.rgb,lerp(_Color.rgb,float3(1,.96,.85),.8),mask*.82);o.Smoothness=.3;o.Emission=_Color.rgb*.05;o.Alpha=1;}
 ENDCG
 }
 Fallback "Standard"
}
