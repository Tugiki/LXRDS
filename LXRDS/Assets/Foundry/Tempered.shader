Shader "LXRDS/Tempered"
{
 Properties { _Color ("Tint",Color)=(1,1,1,1) _Grain ("Surface",2D)="gray"{} }
 SubShader { Tags { "RenderType"="Opaque" }
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _Grain;
 float4 _Color;
 struct Input {float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float2 uv:TEXCOORD0;};
 struct V {float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half4 color:COLOR; float2 uv:TEXCOORD2;};
 V vert(Input i){
 V o;o.pos=UnityObjectToClipPos(i.vertex);o.world=mul(unity_ObjectToWorld,i.vertex).xyz;
 o.n=UnityObjectToWorldNormal(i.normal);o.color=i.color;o.uv=i.uv;return o;
 }
 half4 frag(V i):SV_Target{
 float3 v=normalize(_WorldSpaceCameraPos-i.world);
 float2 grain=tex2D(_Grain,i.uv).rg-.5;
 float m=i.color.a;
 float metal=saturate(m*2-.45);
 float3 n=normalize(i.n+float3(grain.x,grain.y,-grain.x)*lerp(.29,.061,metal));
 float3 r=reflect(-v,n);
 float edge=pow(1-saturate(dot(v,n)),3);
 float3 key=normalize(float3(-.64,.82,-.55));
 float3 rim=normalize(float3(.82,.34,.4));
 float3 light=float3(.33,.40,.56)*(.91+.43*n.y)+saturate(dot(n,key))*float3(.94,.99,1.06);
 float3 gold=float3(1,.48,.17);
 light+=saturate(dot(n,rim))*gold*.93;
 float3 albedo=i.color.rgb;
 float3 c=albedo*light*(.87+.42*grain.x+.26*grain.y);
 float3 spec=lerp(float3(.92,.95,1),albedo*1.6,.68);
 float stripe=pow(saturate(1-abs(r.y+.13)),13)*.43+smoothstep(.13,.25,r.y)*.22;
 c+=spec*metal*(stripe+pow(saturate(dot(r,key)),43)*1.25+edge*.43)*float3(.72,.87,1);
 c+=gold*(pow(saturate(dot(r,rim)),15)*metal+.72*edge*saturate(n.x));
 float3 fire=float3(abs(i.world.x)-1.48,i.world.y-1.45,i.world.z-1.45);
 c+=gold*saturate(1-length(fire)*.73)*(.3+albedo)*(.9+.1*sin(_Time.y*13));
 if(m>.975)c=albedo*1.38;
 c*=saturate(.53+1.8*i.world.y)+.03;
 if(m<.975)c=c/(.96+c*.34);
 if(i.world.y<.03)c*=lerp(.27,1,smoothstep(.23,.66,length(i.world.xz)));
 float d=distance(i.world,_WorldSpaceCameraPos);
 c=lerp(c,float3(.245,.342,.448),smoothstep(5,18,d)*.97);
 return half4(c*_Color.rgb,1);
 }
 ENDCG
 }
 }
}
