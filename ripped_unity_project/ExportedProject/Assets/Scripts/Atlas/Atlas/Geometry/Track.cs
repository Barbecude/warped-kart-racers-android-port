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
	public class Track : IFeature
	{
		[Serializable]
		public struct Section
		{
			public float Distance;
			public Material[] Materials;
		}
		[Serializable]
		public struct RenderableSection
		{
			public Track.Section Section;
			public int SampleIndexOffset;
			public PolyLine[] LeftPolyLines;
			public float[] LeftUVOffsets;
			public PolyLine CentrePolyLine;
			public PolyLine[] RightPolyLines;
			public float[] RightUVOffsets;
			public Material[] Materials;
		}
		[Serializable]
		public struct ResolutionSettings
		{
			public float PolyLineResolution;
			public float DistanceLookupResolution;
		}
		[Serializable]
		public struct MarginSettings
		{
			public bool LipEnabled;
			public float Width;
		}
		[Serializable]
		public struct TriReductionSettings
		{
			public float Precision;
			public float EdgeCullingThreshold;
			public int MaxConsectiveCull;
		}
		private SplinePolyLine _splinePolyLine;
		private SplineDistanceLookup _distanceLookup;
		private ProjectionParameterSampler _projectionParameterSampler;
		private float _polyLineResolution;
		private bool _loop;
		private int[] _authoredIndices;
		private PolyLine _startCapPolyLine;
		private PolyLine[] _leftPolyLines;
		private float[] _leftUVOffsets;
		private PolyLine _leftOutermostPolyLine;
		private PolyLine _centrePolyLine;
		private PolyLine[] _rightPolyLines;
		private float[] _rightUVOffsets;
		private PolyLine _rightOutermostPolyLine;
		private PolyLine _endCapPolyLine;
		private List<PolyLine.ProjectionSample> _polyLineSamples;
		private float _marginWidth;
		private List<Track.RenderableSection> _renderableSections;
		public SplinePolyLine SplinePolyLine { get => default; }
		public float PolyLineResolution { get => default; }
		public bool Loop { get => default; }
		public int[] AuthoredIndices { get => default; }
		public PolyLine StartCapPolyLine { get => default; }
		public PolyLine[] LeftPolyLines { get => default; }
		public float[] LeftUVOffsets { get => default; }
		public PolyLine LeftOutermostPolyLine { get => default; }
		public PolyLine CentrePolyLine { get => default; }
		public PolyLine[] RightPolyLines { get => default; }
		public float[] RightUVOffsets { get => default; }
		public PolyLine RightOutermostPolyLine { get => default; }
		public PolyLine EndCapPolyLine { get => default; }
		public List<PolyLine.ProjectionSample> PolyLineSamples { get => default; }
		public List<Track.RenderableSection> RenderableSections { get => default; }
		public float MarginWdith { get => default; }
		public void Reset() { }
		public bool TryGetClosestPoint(float3 checkPoint, out PolyLine outPolyline, out int outPointIndex) { outPolyline = default; outPointIndex = default; return default; }
		public bool TryGetClosestEndPoint(float3 checkPoint, out PolyLine outPolyline, out int outPointIndex) { outPolyline = default; outPointIndex = default; return default; }
		public void DrawGizmos(int selectedKnotIndex) { }
		public void DrawGizmosImproved(int selectedKnotIndex) { }
	}
}
