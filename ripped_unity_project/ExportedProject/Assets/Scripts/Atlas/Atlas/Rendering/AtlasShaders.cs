using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Atlas.Analytics;
using Atlas.Arcade;
using Atlas.Audio;
using Atlas.Contexts;
using Atlas.Debugging;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay;
using Atlas.Gameplay.FTUE;
using Atlas.Gameplay.Kart;
using Atlas.Gameplay.Pickups;
using Atlas.Gameplay.Player;
using Atlas.Gameplay.Usables;
using Atlas.Geometry;
using Atlas.Helpers;
using Atlas.Input;
using Atlas.League;
using Atlas.Lighting;
using Atlas.Maps;
using Atlas.Maths;
using Atlas.Networking;
using Atlas.Rendering;
using Atlas.Save;
using Atlas.Settings;
using Atlas.Stats;
using Atlas.UI;
using Atlas.UI.League;
using Atlas.UI.Screens;
using Cinemachine;
using Code.Atlas.Geometry;
using Core.Actors;
using Core.Analytics;
using Core.Application;
using Core.Assets;
using Core.Audio;
using Core.Cameras;
using Core.Containers;
using Core.Contexts;
using Core.DebugMenu;
using Core.Definitions;
using Core.Environment;
using Core.Input;
using Core.Localisation;
using Core.Networking;
using Core.Scenes;
using Core.Services;
using Core.Settings;
using Core.StateManagement;
using Core.UI2;
using DG.Tweening;
using FMOD;
using FMOD.Studio;
using TMPro;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.Experimental.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.Timeline;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;
using Network = Atlas.Networking.Network;
using NetworkPlayer = Core.Networking.NetworkPlayer;
using ProfilerMarker = Unity.Profiling.ProfilerMarker;
using NetworkEventStanding = Core.Networking.NetworkEventStanding;
using EventInstance = FMOD.Studio.EventInstance;
using Random = Unity.Mathematics.Random;
using Usable = Atlas.Gameplay.Usables.Usable;

namespace Atlas.Rendering
{
	public class AtlasShaders
	{
		private const string AddressablesLabel = "Shader";
		private const string ToonEnvironmentShaderName = "Toon/Environment";
		private const string ToonDynamicShaderName = "Toon/Dynamic";
		private const string ToonUnlitShaderName = "Toon/Unlit";
		private const string ToonSkyboxShaderName = "Toon/Skybox";
		private const string ProjectionShadowShaderName = "Toon/ProjectionShadow";
		private const string TimeCheatShieldShaderName = "Shader Graphs/SHD_TimeCheatShield";
		private const string UnlitAlphaErosionShaderName = "Shader Graphs/SHD_UnlitAlphaErosion";
		private const string AdditiveShaderGraphShaderName = "Shader Graphs/SHD_Additive";
		private const string UIShaderName = "UI/Default";
		private const string SpritesShaderName = "Sprites/Default";
		public static readonly int ToonHighToneMaterialParamId;
		public static readonly int ToonMidToneMaterialParamId;
		public static readonly int ToonLowToneMaterialParamId;
		public static readonly int ProjectionShadowColourMaterialParamId;
		public static readonly int ShadowColourFadeMaterialParamId;
		private AssetManagerHandle _shaderAssetHandle;
		private const string SHADER_KEYWORD_ALPHA_CLIP = "ALPHA_CLIP";
		private const string SHADER_KEYWORD_BLACK_HOLE = "BLACKHOLE";
		private const string SHADER_KEYWORD_BENDABLE = "BENDABLE";
		private const string SHADER_KEYWORD_MAIN_LIGHT_SHADOWS = "_MAIN_LIGHT_SHADOWS";
		private const string SHADER_KEYWORD_MAIN_LIGHT_SHADOWS_CASCADE = "_MAIN_LIGHT_SHADOWS_CASCADE";
		private const string SHADER_KEYWORD_LIGHTMAP = "LIGHTMAP_ON";
		private const string SHADER_KEYWORD_LIGHTMAP_SHADOW_MIXING = "LIGHTMAP_SHADOW_MIXING";
		private const string SHADER_KEYWORD_SOFT_SHADOWS = "_SHADOWS_SOFT";
		private const string SHADER_KEYWORD_RECEIVE_SHADOWS_OFF = "_RECEIVE_SHADOWS_OFF";
		private const string SHADER_KEYWORD_EMISSION = "_EMISSION";
		private const string SHADER_KEYWORD_ADDITIONAL_LIGHTS = "_ADDITIONAL_LIGHTS";
		private const string SHADER_KEYWORD_ADDITIONAL_LIGHT_SHADOWS = "_ADDITIONAL_LIGHT_SHADOWS";
		private const string SHADER_KEYWORD_WAVING = "WAVING";
		private const string SHADER_KEYWORD_ALPHA_TEST = "_ALPHATEST_ON";
		private static readonly VertexAttributeDescriptor PositionVertexAttributeDescriptor;
		private static readonly VertexAttributeDescriptor NormalVertexAttributeDescriptor;
		private static readonly VertexAttributeDescriptor TangentVertexAttributeDescriptor;
		private static readonly VertexAttributeDescriptor TexCoord0VertexAttributeDescriptor;
		private static readonly VertexAttributeDescriptor TexCoord1VertexAttributeDescriptor;
		private static readonly ShaderWarmupSetup OnlyPositionAndNormalWarmupSetup;
		private static readonly ShaderWarmupSetup SingleTextureCoordinatesWarmupSetup;
		private static readonly ShaderWarmupSetup SingleTextureCoordinatesWithoutNormalSetup;
		private static readonly ShaderWarmupSetup DoubleTextureCoordinatesAndTangentWarmupSetup;
		private AssetManager AssetManager { get => default; set { } }
		private AtlasQualitySettings QualitySettings { get => default; set { } }
		public IReadOnlyList<Shader> Shaders { get => default; set { } }
		public IReadOnlyList<Shader> ToonShaders { get => default; set { } }
		public IReadOnlyList<Shader> ToonShader => ToonShaders;
		public Shader EnvironmentToonShader { get => default; set { } }
		public static bool HasWarmedUpCommonShaders { get => default; set { } }
		public static bool HasWarmedUpGameModeShaders { get => default; set { } }
		private bool ShouldWarmupMinimalShaders { get => default; }
		public IEnumerator Init(AssetManager assetManager, AtlasQualitySettings qualitySettings) { return default; }
		public void DeInit() { }
		private bool IsToonShader(Shader shader) { return default; }
		private void Log(string text) { }
		private void WarmupForCommon() { }
		public void WarmupForGameModes() { }
		private Shader FindShader(string name, bool addressable) { return default; }
		private Shader FindToonShader(string name) { return default; }
		private void Warmup(Shader shader, ShaderVariantCollection variants, ShaderWarmupSetup setup) { }
		private void Warmup(string name, Action<Shader> action, bool addressable, bool nonaddressable) { }
		private void WarmupCommonToonEnvironmentShader(Shader shader) { }
		private void WarmupGameModeToonEnvironmentShader(Shader shader) { }
		private void WarmupCommonToonDynamicShader(Shader shader) { }
		private void WarmupGameModeToonDynamicShader(Shader shader) { }
		private void WarmupCommonToonUnlitShader(Shader shader) { }
		private void WarmupGameModeToonUnlitShader(Shader shader) { }
		private void WarmupToonSkyboxShader(Shader shader) { }
		private void WarmupProjectionShadowShader(Shader shader) { }
		private void WarmupShaderGraphShader(Shader shader) { }
		private void WarmupURPLitShader(Shader shader) { }
		private void WarmupUIShader(Shader shader) { }
	}
}
