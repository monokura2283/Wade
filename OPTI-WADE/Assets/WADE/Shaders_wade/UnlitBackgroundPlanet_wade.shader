// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Custom/UnlitBackgroundPlanet"
{
	Properties
	{
		_MainTex("MainTex", 2D) = "white" {}
		_DarkenColor("DarkenColor", Color) = (0.06666667,0.06666667,0.06666667,1)
		_Darken("Darken", Float) = 0
		_PanSpeed("PanSpeed", Vector) = (0,0,0,0)
		_NoiseStrenth("NoiseStrenth", Float) = 0
		[Toggle]_NeedNoise("NeedNoise", Float) = 0
		_Alpha("Alpha", Range( 0 , 1)) = 1
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" "IsEmissive" = "true"   }
		Cull Back
		CGPROGRAM
		#include "UnityShaderVariables.cginc"
		#pragma target 3.0
		#pragma surface surf Unlit alpha:fade keepalpha noshadow nofog 
		struct Input
		{
			float2 uv_texcoord;
			float3 worldPos;
		};

		uniform float4 _DarkenColor;
		uniform float _Darken;
		uniform sampler2D _MainTex;
		uniform float2 _PanSpeed;
		uniform float _NeedNoise;
		uniform float _NoiseStrenth;
		uniform float _Alpha;


		float3 mod2D289( float3 x ) { return x - floor( x * ( 1.0 / 289.0 ) ) * 289.0; }

		float2 mod2D289( float2 x ) { return x - floor( x * ( 1.0 / 289.0 ) ) * 289.0; }

		float3 permute( float3 x ) { return mod2D289( ( ( x * 34.0 ) + 1.0 ) * x ); }

		float snoise( float2 v )
		{
			const float4 C = float4( 0.211324865405187, 0.366025403784439, -0.577350269189626, 0.024390243902439 );
			float2 i = floor( v + dot( v, C.yy ) );
			float2 x0 = v - i + dot( i, C.xx );
			float2 i1;
			i1 = ( x0.x > x0.y ) ? float2( 1.0, 0.0 ) : float2( 0.0, 1.0 );
			float4 x12 = x0.xyxy + C.xxzz;
			x12.xy -= i1;
			i = mod2D289( i );
			float3 p = permute( permute( i.y + float3( 0.0, i1.y, 1.0 ) ) + i.x + float3( 0.0, i1.x, 1.0 ) );
			float3 m = max( 0.5 - float3( dot( x0, x0 ), dot( x12.xy, x12.xy ), dot( x12.zw, x12.zw ) ), 0.0 );
			m = m * m;
			m = m * m;
			float3 x = 2.0 * frac( p * C.www ) - 1.0;
			float3 h = abs( x ) - 0.5;
			float3 ox = floor( x + 0.5 );
			float3 a0 = x - ox;
			m *= 1.79284291400159 - 0.85373472095314 * ( a0 * a0 + h * h );
			float3 g;
			g.x = a0.x * x0.x + h.x * x0.y;
			g.yz = a0.yz * x12.xz + h.yz * x12.yw;
			return 130.0 * dot( m, g );
		}


		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float2 panner16 = ( 1.0 * _Time.y * _PanSpeed + i.uv_texcoord);
			float4 tex2DNode3 = tex2D( _MainTex, panner16 );
			o.Emission = ( ( _DarkenColor * _Darken ) + ( ( 1.0 - _Darken ) * tex2DNode3 ) ).rgb;
			float2 panner21 = ( 1.0 * _Time.y * float2( -0.03,-0.03 ) + i.uv_texcoord);
			float simplePerlin2D19 = snoise( panner21*10.0 );
			simplePerlin2D19 = simplePerlin2D19*0.5 + 0.5;
			float3 ase_worldPos = i.worldPos;
			o.Alpha = ( ( (( _NeedNoise )?( ( simplePerlin2D19 * _NoiseStrenth ) ):( 1.0 )) * tex2DNode3.a ) *  ( ase_worldPos.y - 0.0 > -0.2 ? 1.0 : ase_worldPos.y - 0.0 <= -0.2 && ase_worldPos.y + 0.0 >= -0.2 ? 1.0 : 0.0 )  * _Alpha );
		}

		ENDCG
	}
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=18935
6.4;5.6;1523.2;797.4;1687.093;390.9723;1.5877;True;True
Node;AmplifyShaderEditor.TextureCoordinatesNode;17;-1159.01,92.43653;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.PannerNode;21;-980.7211,-80.44937;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;-0.03,-0.03;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.NoiseGeneratorNode;19;-777.2203,-157.8878;Inherit;True;Simplex2D;True;False;2;0;FLOAT2;0,0;False;1;FLOAT;10;False;1;FLOAT;0
Node;AmplifyShaderEditor.RangedFloatNode;24;-750.511,83.73212;Inherit;False;Property;_NoiseStrenth;NoiseStrenth;4;0;Create;True;0;0;0;False;0;False;0;1;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.Vector2Node;18;-926.6943,263.5216;Inherit;False;Property;_PanSpeed;PanSpeed;3;0;Create;True;0;0;0;False;0;False;0,0;0,0;0;3;FLOAT2;0;FLOAT;1;FLOAT;2
Node;AmplifyShaderEditor.RangedFloatNode;6;-196.6671,-0.5;Inherit;False;Property;_Darken;Darken;2;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.PannerNode;16;-617.8432,279.7412;Inherit;False;3;0;FLOAT2;0,0;False;2;FLOAT2;0,0;False;1;FLOAT;1;False;1;FLOAT2;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;22;-514.2929,-57.94572;Inherit;True;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.OneMinusNode;9;-44.66705,75.5;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SamplerNode;3;-391.7892,273.7966;Inherit;True;Property;_MainTex;MainTex;0;0;Create;True;0;0;0;False;0;False;-1;None;995497a3a6675ec4a85c7ae1453a9a3a;True;0;False;white;Auto;False;Object;-1;Auto;Texture2D;8;0;SAMPLER2D;;False;1;FLOAT2;0,0;False;2;FLOAT;0;False;3;FLOAT2;0,0;False;4;FLOAT2;0,0;False;5;FLOAT;1;False;6;FLOAT;0;False;7;SAMPLERSTATE;;False;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.WorldPosInputsNode;12;-350.4765,533.485;Inherit;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.ColorNode;2;-290.6667,-167.5;Inherit;False;Property;_DarkenColor;DarkenColor;1;0;Create;True;0;0;0;False;0;False;0.06666667,0.06666667,0.06666667,1;0.06666667,0.06666667,0.06666667,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ToggleSwitchNode;27;-233.5002,139.5892;Inherit;False;Property;_NeedNoise;NeedNoise;5;0;Create;True;0;0;0;False;0;False;0;True;2;0;FLOAT;1;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.TFHCIf;11;-51.30279,526.6278;Inherit;False;6;0;FLOAT;0;False;1;FLOAT;-0.2;False;2;FLOAT;1;False;3;FLOAT;1;False;4;FLOAT;0;False;5;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;7;109.3329,149.5;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;20;5.564468,250.7849;Inherit;False;2;2;0;FLOAT;0;False;1;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;8;-41.66705,-110.5;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.RangedFloatNode;28;87.95542,417.1668;Inherit;False;Property;_Alpha;Alpha;6;0;Create;True;0;0;0;False;0;False;1;0;0;1;0;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;15;478.0906,161.5299;Inherit;False;3;3;0;FLOAT;0;False;1;FLOAT;0;False;2;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.SimpleAddOpNode;5;287.3329,-38.5;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;14;657.975,-7.075103;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;Custom/UnlitBackgroundPlanet;False;False;False;False;False;False;False;False;False;True;False;False;False;False;True;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Transparent;0.5;True;False;0;False;Transparent;;Transparent;All;18;all;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;False;2;5;False;-1;10;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;-1;-1;-1;-1;1;=;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;21;0;17;0
WireConnection;19;0;21;0
WireConnection;16;0;17;0
WireConnection;16;2;18;0
WireConnection;22;0;19;0
WireConnection;22;1;24;0
WireConnection;9;0;6;0
WireConnection;3;1;16;0
WireConnection;27;1;22;0
WireConnection;11;0;12;2
WireConnection;7;0;9;0
WireConnection;7;1;3;0
WireConnection;20;0;27;0
WireConnection;20;1;3;4
WireConnection;8;0;2;0
WireConnection;8;1;6;0
WireConnection;15;0;20;0
WireConnection;15;1;11;0
WireConnection;15;2;28;0
WireConnection;5;0;8;0
WireConnection;5;1;7;0
WireConnection;14;2;5;0
WireConnection;14;9;15;0
ASEEND*/
//CHKSM=A5602B2C50F090CF1382BB8A09F470F7B904942D