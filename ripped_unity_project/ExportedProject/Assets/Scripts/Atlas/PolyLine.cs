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
	[Serializable]
	public struct PolyLine
	{
		[Serializable]
		public struct ProjectionSample
		{
			public int AuthoredIndex;
			public float3 Perp;
			public float3 FlatPerp;
			public float3 Normal;
			public ProjectionParameters ProjectionParameters;
		}
		private float3[] _points;
		private int _pointCount;
		private int _pointCountNoLoopPoint;
		private bool _loop;
		public float3[] Points { get => default; }
		public float3 StartPoint { get => default; }
		public float3 EndPoint { get => default; }
		public int PointCount { get => default; }
		public int PointCountNoLoopPoint { get => default; }
		public bool IsLoop { get => default; }
		public void Reset() { }
		public void CreateOptimised(SplineLocation[] splineLocations, List<PolyLine.ProjectionSample> samples, float precision, float edgeCullingThreshold, int maxConsectiveCull, out PolyLine outPolyLine, out SplineLocation[] outSplineLocations, out int[] outAuthoredIndices) { outPolyLine = default; outSplineLocations = default; outAuthoredIndices = default; }
		public List<PolyLine.ProjectionSample> CreateProjectionSamples(ProjectionParameterSampler projectionParameterSampler, SplineLocation[] splineLocations) { return default; }
		public PolyLine CreateProjectedPolyLine(int startPointIndex, int pointCount) { return default; }
		public PolyLine CreateProjectedPolyLine(List<PolyLine.ProjectionSample> projectionSamples, float projectCrossSectionT, float heightOffset) { return default; }
		public PolyLine CreateProjectedPolyLineWorldSpace(List<PolyLine.ProjectionSample> projectionSamples, IWidthHeightSampler widthHeightSampler) { return default; }
		public PolyLine CreateProjectedPolyLineObjectSpace(List<PolyLine.ProjectionSample> projectionSamples, IWidthHeightSampler widthHeightSampler) { return default; }
		public float3 GetPoint(int index) { return default; }
		public bool TryGetPoints(int fromIndex, int toIndex, List<float3> points) { return default; }
		public int GetClosestPointIndex(float3 checkPoint, out float outDistanceSqrd) { outDistanceSqrd = default; return default; }
		public int GetClosestPointIndex(float3 checkPoint) { return default; }
		public int GetClosestEndPointIndex(float3 checkPoint, out float outDistanceSqrd) { outDistanceSqrd = default; return default; }
		public int GetClosestEndPointIndex(float3 checkPoint) { return default; }
		public void GetClosestPoints(PolyLine checkPolyLine, float3 skipPointsNear, float skipPointsSqrdDist, out int outPointIndex, out int outCheckPointIndex, out float outDistanceSqrd) { outPointIndex = default; outCheckPointIndex = default; outDistanceSqrd = default; }
		public float3 GetClosestPoint(float3 checkPoint, out float outDistanceSqrd, out int outLowerIndex, out int outUpperIndex) { outDistanceSqrd = default; outLowerIndex = default; outUpperIndex = default; return default; }
		public bool TryGetPointDistanceAlong(float distanceAlong, int startIndex, bool wrapAroundWithLoop, out float3 outPoint, out int outLowerIndex) { outPoint = default; outLowerIndex = default; return default; }
		public static bool IsPointIndexBetweenInclusive(int pointIndex, int minPointIndex, int maxPointIndex) { return default; }
		public void DrawGizmosPoints(float size, Color colour) { }
		public void DrawGizmosPoints(float size, int highlightIndexMin, int highlightIndexMax, Color colour, Color highlightColour) { }
		public void DrawGizmosLines(Color colour) { }
		private static bool CanCull(float lastValue, float currentValue, float nextValue, float threshold) { return default; }
	}
}
