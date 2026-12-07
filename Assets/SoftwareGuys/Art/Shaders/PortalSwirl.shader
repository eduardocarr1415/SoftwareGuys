Shader "SoftwareGuys/PortalSwirl"
{
 Properties{_Color("Color",Color)=(.1,.8,1,1)}
 SubShader{
 Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Blend SrcAlpha One
 Cull Off ZWrite Off
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 fixed4 _Color;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
 fixed4 frag(v2f i):SV_Target{
 float2 p=(i.uv-.5)*2;float r=length(p);float a=atan2(p.y,p.x);
 float swirl=.5+.5*sin(a*5-r*18+_Time.y*3);float inside=1-smoothstep(.86,1,r);
 float edge=smoothstep(.65,.96,r);float alpha=inside*(.16+swirl*.25+edge*.3);
 return fixed4(_Color.rgb*(.6+swirl*.6)+edge*.15,alpha);
 }
 ENDCG
 }
 }
}
