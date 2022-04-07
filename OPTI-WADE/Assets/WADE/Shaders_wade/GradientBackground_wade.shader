// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Custom/GradientBackground"
{
	Properties
	{
		_DarkenColor("DarkenColor", Color) = (0.06666667,0.06666667,0.06666667,1)
		_TopColor("TopColor", Color) = (0.06666667,0.06666667,0.06666667,1)
		_Down("Down", Color) = (0,0,0,1)
		_Darken("Darken", Float) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}
		[HideInInspector] __dirty( "", Int ) = 1
	}

	SubShader
	{
		Tags{ "RenderType" = "Transparent"  "Queue" = "Transparent+0" "IgnoreProjector" = "True" "IsEmissive" = "true"   }
		Cull Back
		CGPROGRAM
		#pragma target 3.0
		#pragma surface surf Unlit alpha:fade keepalpha noshadow nofog 
		struct Input
		{
			float2 uv_texcoord;
			float3 worldPos;
		};

		uniform float4 _DarkenColor;
		uniform float _Darken;
		uniform float4 _TopColor;
		uniform float4 _Down;

		inline half4 LightingUnlit( SurfaceOutput s, half3 lightDir, half atten )
		{
			return half4 ( 0, 0, 0, s.Alpha );
		}

		void surf( Input i , inout SurfaceOutput o )
		{
			float4 lerpResult30 = lerp( _TopColor , _Down , i.uv_texcoord.x);
			o.Emission = ( ( _DarkenColor * _Darken ) + ( ( 1.0 - _Darken ) * lerpResult30 ) ).rgb;
			float3 ase_worldPos = i.worldPos;
			o.Alpha =  ( ase_worldPos.y - 0.0 > -0.2 ? 1.0 : ase_worldPos.y - 0.0 <= -0.2 && ase_worldPos.y + 0.0 >= -0.2 ? 1.0 : 0.0 ) ;
		}

		ENDCG
	}
	CustomEditor "ASEMaterialInspector"
}
/*ASEBEGIN
Version=18935
122.6667;159.3333;1693.333;849;1215.99;290.832;1.406122;True;True
Node;AmplifyShaderEditor.RangedFloatNode;6;-196.6671,-0.5;Inherit;False;Property;_Darken;Darken;3;0;Create;True;0;0;0;False;0;False;0;0;0;0;0;1;FLOAT;0
Node;AmplifyShaderEditor.TextureCoordinatesNode;17;-703.4844,207.9405;Inherit;False;0;-1;2;3;2;SAMPLER2D;;False;0;FLOAT2;1,1;False;1;FLOAT2;0,0;False;5;FLOAT2;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ColorNode;28;-459.4964,78.9781;Inherit;False;Property;_TopColor;TopColor;1;0;Create;True;0;0;0;False;0;False;0.06666667,0.06666667,0.06666667,1;0.06666667,0.06666667,0.06666667,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.ColorNode;29;-462.3086,386.9188;Inherit;False;Property;_Down;Down;2;0;Create;True;0;0;0;False;0;False;0,0,0,1;0.06666667,0.06666667,0.06666667,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.OneMinusNode;9;-44.66705,75.5;Inherit;False;1;0;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.ColorNode;2;-290.6667,-167.5;Inherit;False;Property;_DarkenColor;DarkenColor;0;0;Create;True;0;0;0;False;0;False;0.06666667,0.06666667,0.06666667,1;0.06666667,0.06666667,0.06666667,1;True;0;5;COLOR;0;FLOAT;1;FLOAT;2;FLOAT;3;FLOAT;4
Node;AmplifyShaderEditor.LerpOp;30;-165.6169,249.1189;Inherit;False;3;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;2;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.WorldPosInputsNode;12;71.85191,431.8721;Inherit;False;0;4;FLOAT3;0;FLOAT;1;FLOAT;2;FLOAT;3
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;7;109.3329,149.5;Inherit;False;2;2;0;FLOAT;0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleMultiplyOpNode;8;-41.66705,-110.5;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;FLOAT;0;False;1;COLOR;0
Node;AmplifyShaderEditor.SimpleAddOpNode;5;287.3329,-38.5;Inherit;False;2;2;0;COLOR;0,0,0,0;False;1;COLOR;0,0,0,0;False;1;COLOR;0
Node;AmplifyShaderEditor.TFHCIf;11;311.9684,354.7088;Inherit;False;6;0;FLOAT;0;False;1;FLOAT;-0.2;False;2;FLOAT;1;False;3;FLOAT;1;False;4;FLOAT;0;False;5;FLOAT;0;False;1;FLOAT;0
Node;AmplifyShaderEditor.StandardSurfaceOutputNode;14;657.975,-7.075103;Float;False;True;-1;2;ASEMaterialInspector;0;0;Unlit;Custom/GradientBackground;False;False;False;False;False;False;False;False;False;True;False;False;False;False;True;False;False;False;False;False;False;Back;0;False;-1;0;False;-1;False;0;False;-1;0;False;-1;False;0;Transparent;0.5;True;False;0;False;Transparent;;Transparent;All;18;all;True;True;True;True;0;False;-1;False;0;False;-1;255;False;-1;255;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;-1;False;2;15;10;25;False;0.5;False;2;5;False;-1;10;False;-1;0;0;False;-1;0;False;-1;0;False;-1;0;False;-1;0;False;0;0,0,0,0;VertexOffset;True;False;Cylindrical;False;True;Relative;0;;-1;-1;-1;-1;1;=;False;0;0;False;-1;-1;0;False;-1;0;0;0;False;0.1;False;-1;0;False;-1;False;15;0;FLOAT3;0,0,0;False;1;FLOAT3;0,0,0;False;2;FLOAT3;0,0,0;False;3;FLOAT;0;False;4;FLOAT;0;False;6;FLOAT3;0,0,0;False;7;FLOAT3;0,0,0;False;8;FLOAT;0;False;9;FLOAT;0;False;10;FLOAT;0;False;13;FLOAT3;0,0,0;False;11;FLOAT3;0,0,0;False;12;FLOAT3;0,0,0;False;14;FLOAT4;0,0,0,0;False;15;FLOAT3;0,0,0;False;0
WireConnection;9;0;6;0
WireConnection;30;0;28;0
WireConnection;30;1;29;0
WireConnection;30;2;17;1
WireConnection;7;0;9;0
WireConnection;7;1;30;0
WireConnection;8;0;2;0
WireConnection;8;1;6;0
WireConnection;5;0;8;0
WireConnection;5;1;7;0
WireConnection;11;0;12;2
WireConnection;14;2;5;0
WireConnection;14;9;11;0
ASEEND*/
//CHKSM=241B8D062B73EB7DCF1EF338A1BED0E5FC32F639