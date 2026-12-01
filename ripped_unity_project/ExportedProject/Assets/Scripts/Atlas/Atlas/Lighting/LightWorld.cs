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

namespace Atlas.Lighting
{
	public class LightWorld
	{
		[Serializable]
		public struct Member
		{
			public ILightWorldSample Sample;
			public List<Material> OverridableMaterials;
			public List<Material> NotOverridableMaterials;
			public Material DropShadowMaterial;
			public LightVolumeParams.CelShadingParams OverrideCelShadingParams;
			public float OverrideCelShadingBlend;
			public LightVolumeParams.CelShadingParams LastCelShadingParams;
			public LightVolumeParams.CelShadingParams LastOverrideCelShadingParams;
			public LightVolumeParams.ShadowParams LastShadowParams;
			public bool OneUpdateThenUnRegister;
		}
		private const int InvalidIndex = -1;
		private const int InitialMemberCapacity = 100;
		private AtlasQualitySettings _atlasQualitySettings;
		private List<LightWorld.Member> _members;
		private List<float4> _pointsToQueryList;
		private List<LightVolumeParams> _resultsList;
		private NativeArray<LightVolume> _volumes;
		private NativeArray<LightVolume> _overrideVolumes;
		private int _volumeCount;
		private int _overrideVolumeCount;
		private bool _volumeArraysCreated;
		private LightVolumeParams _globalLightVolumeParams;
		private LightVolumeParams _lastGlobalLightVolumeParams;
		private bool _inited;
		private static readonly ProfilerMarker UpdateProfilerMarker;
		public LightVolumeParams GlobalLightVolumeParams { get => default; set { } }
		public void Init(AtlasQualitySettings atlasQualitySettings) { }
		public void DeInit() { }
		public void SetLightVolumes(LightVolumeBehaviour[] lightVolumeBehaviours) { }
		public void Update() { }
		public void RunQueryJob(List<float4> pointsToQueryList, List<LightVolumeParams> resultsList, in LightVolumeParams globalLightVolumeParams) { }
		public void OverrideMemberCelShading(ILightWorldSample sample, LightVolumeParams.CelShadingParams celShadingParams, float blend) { }
		public void ClearOverrideMemberCelShading(ILightWorldSample sample) { }
		public void RegisterMember(ILightWorldSample sample, List<Material> overridableMaterials, List<Material> notOverridableMaterials, Material dropShadow, bool oneUpdateThenUnRegister) { }
		public void RegisterMember(KartComposite kartComposite) { }
		public void UnRegisterMember(ILightWorldSample sample) { }
		public void UnRegisterMember(KartComposite kartComposite) { }
		public void AddLightWorldSample(ILightWorldSample sample) => RegisterMember(sample, null, null, null, false);
		public void AddLightWorldSample(KartComposite kart) => RegisterMember(kart);
		public void RemoveLightWorldSample(ILightWorldSample sample) => UnRegisterMember(sample);
		public void RemoveLightWorldSample(KartComposite kart) => UnRegisterMember(kart);
		public void UnRegisterAllMembers() { }
		public static float4 ColorToFloat4(in Color colour, float w) { return default; }
		private bool HasMember(ILightWorldSample sample) { return default; }
		private int GetMemberIndex(ILightWorldSample sample) { return default; }
		private void CreateLightVolumeArray(LightVolumeBehaviour[] lightVolumeBehaviours) { }
		private void DestroyLightVolumeArrays() { }
		private bool CelShadingParamsEqual(ref LightVolumeParams.CelShadingParams left, ref LightVolumeParams.CelShadingParams right) { return default; }
		private void CelShadingBlend(ref LightVolumeParams.CelShadingParams left, ref LightVolumeParams.CelShadingParams right, float blend) { }
		private bool ShadowingParamsEqual(ref LightVolumeParams.ShadowParams left, ref LightVolumeParams.ShadowParams right) { return default; }
		private bool IncludeLightVolumeBehaviour(LightVolumeBehaviour behaviour) { return default; }
	}
}
