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

namespace Atlas.Geometry
{
	public class BarrierBehaviour : TrackEditorUpdatableBehaviour
	{
		public class MeshData
		{
			public float3[] Positions;
			public float3[] Normals;
			public float2[] UVs;
			public float2[] LightmapUVs;
			public float[] PercAlongZ;
			public int[] Indices;
			public int[] StartIndices;
			public int[] EndIndices;
			public float Length;
			public float SimplifiedCollisionLeftOffset;
			public float SimplifiedCollisionRightOffset;
		}
		[Serializable]
		public struct FeatureData
		{
			public FeatureBehaviour FeatureBehaviour;
			public int PolyLineIndex;
		}
		[Serializable]
		public struct BarrierLayoutData
		{
			public float3 StartPosition;
			public float3 FlatDirection;
			public float EndHeightOffset;
			public BarrierBehaviour.MeshData MeshData;
		}
		public class BarrierSectionMeshes
		{
			public bool RandomlySelect;
			public int MeshCount;
			public int UsedCount;
			public BarrierBehaviour.MeshData[] MeshDatas;
			public NiceRandomSelection NiceRandomSelection;
		}
		private const float _tolerance = 0.0001f;
		[SerializeField] private Mesh[] _startMeshes;
		[SerializeField] private Mesh[] _midMeshes;
		[SerializeField] private Mesh[] _endMeshes;
		[SerializeField] private Mesh[] _postMeshes;
		[SerializeField] private BarrierBehaviour.FeatureData _featureData;
		[SerializeField] private int _midCount;
		[SerializeField] private float _heightOffset;
		[SerializeField] private float _startOffset;
		[SerializeField] private bool _mirror;
		[SerializeField] private bool _joinSections;
		[SerializeField] private bool _mergeVerts;
		[SerializeField] private float _gapDistance;
		[SerializeField] private bool _randomlySelectFromMidMeshes;
		[SerializeField] private bool _randomlySelectFromPostMeshes;
		[SerializeField] private int _postEvery;
		[SerializeField] private bool _alwaysAddPostToEnd;
		[SerializeField] private bool _generateSimplifiedJoinedCollisionMesh;
		[SerializeField] private float _simplifiedJoinedCollisionMeshLeftOffset;
		[SerializeField] private float _simplifiedJoinedCollisionMeshRightOffset;
		[SerializeField] private float _simplifiedJoinedCollisionMeshHeight;
		private bool _generateLightmapUVs;
		[SerializeField] private int _randomSeed;
		private List<float3> _resuableFloat3List;
		protected override void OnCalculate() { }
		private static void AddCrossSectionVerts(float3 bottomMidPoint, float3 flatPerpDirection, float leftOffset, float rightOffset, float height, List<float3> verts) { }
		private static void AddQuad(int vertIndex0, int vertIndex1, int vertIndex2, int vertIndex3, List<int> indices) { }
		private BarrierBehaviour.MeshData GetNextMeshData(BarrierBehaviour.BarrierSectionMeshes sectionMeshes) { return default; }
		private Vector3[] ToVectorArray(List<float3> values) { return default; }
		private Vector2[] ToVectorArray(List<float2> values) { return default; }
		protected void AddInstance(BarrierBehaviour.MeshData meshData, float3 offset, float3 direction, float uvOffset, float startHeight, float endHeight, List<float3> positions, List<float3> normals, List<float2> uvs, List<float2> lightmapUvs, List<int> meshIndices, float startAngle, float endAngle, bool mergeVerts, int mergeStartSearchIndex) { }
		protected BarrierBehaviour.MeshData CreateMeshData(Mesh mesh, bool shiftVertsToZeroStart) { return default; }
		private BarrierBehaviour.BarrierSectionMeshes CreateMeshSection(Mesh[] meshes, bool shiftVertsToZeroStart, bool randomlySelect) { return default; }
		protected override void OnInspectorValuesChanged(int revision) { }
		private void OnDrawGizmos() { }
	}
}
