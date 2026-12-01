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

namespace Atlas.Gameplay
{
	public class PortalVFXBehaviour : MonoBehaviour, IPoolableObject
	{
		[Serializable]
		public struct BlackHoleTarget
		{
			public Transform Transform;
			public List<Material> Materials;
			public float Time;
			public float VertexBounds;
		}
		public const float EnterTime = 0.5f;
		public const float ExitTime = 0.5f;
		public const int InitialDuplicateMaterialsCapacity = 20;
		[SerializeField] private Animator _animator;
		private List<PortalVFXBehaviour.BlackHoleTarget> _blackHoleTargetsEntering;
		private List<PortalVFXBehaviour.BlackHoleTarget> _blackHoleTargetsExiting;
		private HashSet<Transform> _enteringLookup;
		private HashSet<Transform> _exitingLookup;
		private List<Material> _duplicatedMaterialsList;
		private readonly int PortalRespawnAnim;
		private static readonly int BlackholeParams;
		private const string BlackholeKeyword = "BLACKHOLE";
		public const float AnimationTime = 1.5f;
		public bool HasTargets { get => default; }
		public bool IsAnimationFinished { get => default; }
		public void OnLeavePool() { }
		public void OnEnterPool() { }
		public void Reset() { }
		private void Awake() { }
		public void PlayRespawnAnim() { }
		public void StartEnteringPortal(Transform transform, List<Material> materials, float vertexBounds) { }
		public void StartEnteringPortal(KartVisualComposite kartVisualComposite, KartUsableManager kartUsableManager) { }
		public void StartExitingPortal(Transform transform, List<Material> materials, float vertexBounds) { }
		public void StartExitingPortal(KartVisualComposite kartVisualComposite, KartUsableManager kartUsableManager) { }
		private void StartPortal(List<PortalVFXBehaviour.BlackHoleTarget> toAddTo, HashSet<Transform> lookup, Transform transform, List<Material> materials, float vertexBounds, float time, bool entering) { }
		public bool SetEnteringTimeForKart(KartVisualComposite kartVisualComposite, float kartInfoPortalTime, KartUsableManager kartUsableManager) { return default; }
		public bool SetExitingTimeForKart(KartVisualComposite kartVisualComposite, float kartInfoPortalTime, KartUsableManager kartUsableManager) { return default; }
		public void DisableShaderKeywordForKart(KartVisualComposite kartVisualComposite, KartUsableManager kartUsableManager) { }
		private void UpdateEnterPortal(float deltaTime) { }
		private void UpdateExitPortal(float deltaTime) { }
		private void SetBlackHoleTime(Transform transform, List<Material> materials, Vector3 worldPosition, float vertexBounds, float time) { }
		private float GetMaxW(float distance, float vertexBounds) { return default; }
		private float GetMinW(float distance, float vertexBounds) { return default; }
		private void SetBlackHoleW(List<Material> materials, Vector3 worldPosition, float w) { }
		public void OnUpdate(IUpdateParams updateParams) { }
		private void RemoveFromPortal(int i, List<PortalVFXBehaviour.BlackHoleTarget> targets, HashSet<Transform> lookup, bool disableShader) { }
		private void RemoveFromPortal(Transform toRemove, List<PortalVFXBehaviour.BlackHoleTarget> blackHoleTargets, HashSet<Transform> lookup, bool disableShader) { }
		private void RemoveFromExitPortal(int i, bool disableShader) { }
		private void RemoveFromEnterPortal(int i, bool disableShader) { }
		private void RemoveAllBlackHoleTargets() { }
		private void EnableShaderForMaterials(List<Material> materials) { }
		private void DisableShaderForMaterials(List<Material> materials) { }
		private void GetAllKartMaterials(KartVisualComposite kartVisualComposite, List<Material> duplicatedMatsList, KartUsableManager kartUsableManager) { }
	}
}
