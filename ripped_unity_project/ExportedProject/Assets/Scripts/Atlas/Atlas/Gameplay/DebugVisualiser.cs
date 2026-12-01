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
	public class DebugVisualiser
	{
		public interface ITransformSource
		{
			string name { get; }
			Vector3 position { get; }
			Quaternion rotation { get; }
			Vector3 scale { get; }
			GameObject gameObject { get; }
		}
		public class TransformSource : DebugVisualiser.ITransformSource
		{
			private Transform _transform;
			public string name { get => default; }
			public Vector3 position { get => default; }
			public Quaternion rotation { get => default; }
			public Vector3 scale { get => default; }
			public GameObject gameObject { get => default; }
		}
		public class TransformSourceReplicator : DebugVisualiser.ITransformSource
		{
			private Replicator _replicator;
			public string name { get => default; }
			public Vector3 position { get => default; }
			public Quaternion rotation { get => default; }
			public Vector3 scale { get => default; }
			public GameObject gameObject { get => default; }
		}
		[Serializable]
		public struct Collider
		{
			public Mesh CollisionMesh;
			public DebugVisualiser.ITransformSource SourceTransform;
			public Transform DestinationTransform;
			public string Name;
			public bool TriggerCollider;
			public bool RespawnCollider;
			public bool Replicator;
		}
		[Serializable]
		public struct Waypoint
		{
			public MeshRenderer SphereMesh;
			public Material MaterialInstance;
		}
		public static class IcoSphere
		{
			[Serializable]
			public struct TriangleIndices
			{
				public int v1;
				public int v2;
				public int v3;
			}
			private static int GetMiddlePoint(int p1, int p2, ref List<Vector3> vertices, ref Dictionary<long, int> cache, float radius) { return default; }
			public static Mesh Create(float radius, int recursionLevel) { return default; }
		}
		public const int MaxWaypoints = 20;
		private CameraManager _cameraManager;
		private UsableManager _usableManager;
		private KartComposite _localPlayerKartComposite;
		private DebugFreeCameraController _debugFreeCameraController;
		private bool _firstTimeCache;
		private List<MeshRenderer> _meshRenderers;
		private List<DebugVisualiser.Collider> _staticColliders;
		private List<DebugVisualiser.Collider> _dynamicColliders;
		private GameObject _visualiserRootGameObject;
		private GameObject _proxyGameObjectRoot;
		private List<DebugVisualiser.Waypoint> _aiWaypoints;
		private Mesh _unitCubeMesh;
		private Mesh _unitSphereMesh;
		private Material _staticColliderMaterial;
		private Material _dynamicColliderMaterial;
		private Material _triggerColliderMaterial;
		private Material _respawnColliderMaterial;
		private Material _replicatorMaterial;
		private Material _baseWaypointMaterial;
		private int _kartPhysicsLayer;
		private DebugMenu _debugMenu;
		private int _debugMenuPanelId;
		private Pref _showColliders;
		private Pref _showRespawners;
		private Pref _showReplicators;
		private Pref _showTriggers;
		private Pref _hideScene;
		private Pref _highlightDynamic;
		private Pref _showOwnAIBattleWaypoints;
		private bool _praticallyPaused;
		private bool _debugCameraEnabled;
		public void Init(CameraManager cameraManager, Transform parentTransform, UsableManager usableManager, AtlasShaders atlasShaders, KartComposite localPlayerKartComposite) { }
		private static Material CreateMaterialParameters(Material baseMaterial, Color colour, Texture2D texture, string name) { return default; }
		public void DeInit() { }
		private void InitWaypoints(int maxpoints) { }
		public void UpdateWaypoints(NativeArray<float4> waypointList, int numWaypoints, Vector3 lookaheadPoint, int pathIndex) { }
		public void InitDebugMenuBindings(DebugMenu debugMenu) { }
		public void DeInitDebugMenuBindings() { }
		public void Update(float dt) { }
		public void CacheSceneObjects(Collider[] required) { }
		private Replicator GetReplicator(Collider collider, Replicator[] replicators) { return default; }
		private bool IgnoreCollider(Collider collider, Collider[] required) { return default; }
		private bool IncludeGameObject(GameObject gameObject) { return default; }
		private void SetMeshRendererVisibility(List<MeshRenderer> meshRenderers, bool visibility) { }
		private void CreateMeshColliderVisuals(List<DebugVisualiser.Collider> colliders, Material standard, Material triggerMaterial, Material respawnMaterial, Material replicatorMaterial) { }
		private MeshRenderer CreateUnitSphere(Vector3 localposition, string name, Material material) { return default; }
		private MeshRenderer CreateMeshProxy(Mesh mesh, DebugVisualiser.ITransformSource transform, string name, Material material) { return default; }
		private MeshRenderer CreateMeshProxy(Mesh mesh, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, string name, Material material) { return default; }
		private void CreateProxyGameObjectRoot() { }
		private void DestroyProxyGameObjectRoot() { }
		private void Reset() { }
		private void OnUsableSpawned(Usable usable) { }
		private void OnShowCollidersPressed(int elementId, bool value) { }
		private void OnShowBattleAIWaypoints(int elementID, bool value) { }
		private void OnShowTriggersPressed(int elementId, bool value) { }
		private void OnShowRespawnersPressed(int elementId, bool value) { }
		private void OnShowReplicatorsPressed(int elementId, bool value) { }
		private void OnShowScenePressed(int elementId, bool value) { }
		private void OnHighlightDynamicPressed(int elementId, bool value) { }
		private void OnPracticallyPausedPressed(int elementId, bool value) { }
		private void OnDebugCameraChanged(int elementId, int index) { }
		private bool AreAnyCosmeticSettingsEnabled() { return default; }
		private void UpdateSettings() { }
		private DebugVisualiser.Collider CreateCollider(Collider unityCollider, Mesh mesh, DebugVisualiser.ITransformSource transform) { return default; }
		private static Mesh CreateCubeMesh(float length, float width, float height) { return default; }
		private static Mesh CreateCapsuleMesh(float height, float radius, Vector3 offset, int segments, int direction) { return default; }
		private Texture2D CreateChequerBoardTexture(int blockWidth, int blockHeight, int blockWidthCount, int blockHeightCount, Color32 onColour, Color32 offColour) { return default; }
	}
}
