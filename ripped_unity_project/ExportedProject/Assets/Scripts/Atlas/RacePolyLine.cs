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

public class RacePolyLine
{
	[Serializable]
	public struct BurstCompatiblePoint
	{
		public float4 Location;
		public float4 Delta;
		public float ReciprocalSquaredDeltaLength;
		public float DistanceFromPrev;
		public static NativeArray<RacePolyLine.BurstCompatiblePoint> FromRacePolyLine(PolyLine line) { return default; }
	}
	protected PolyLine _basePolyLine;
	protected int _splineBranchIndex;
	private NativeArray<RacePolyLine.BurstCompatiblePoint> BurstPoints;
	private NativeArray<FindClosestPointOnPolyLineJob.ClosestPointResult> ClosestPointResults;
	private NativeArray<DistanceAlongPolyLineJob.DistanceAlongPolylineResult> DistanceAlongLineResults;
	private FindClosestPointOnPolyLineJob _closestPointJob;
	private DistanceAlongPolyLineJob _distanceAlongJob;
	protected float3[] _tangents;
	protected float3[] _perpendiculars;
	protected float3[] _normals;
	protected float[] _leftWidths;
	protected float[] _rightWidths;
	protected float[] _distanceFromStart;
	protected float[] _distanceToNext;
	protected float[] _distanceToEnd;
	protected float _totalDistance;
	protected KnotBehaviour[] _knotBehaviours;
	public PolyLine BasePolyLine { get => default; }
	public float3[] Tangents { get => default; }
	public float3[] Perpendiculars { get => default; }
	public float3[] Normals { get => default; }
	public float[] LeftWidths { get => default; }
	public float[] RightWidths { get => default; }
	public float[] DistanceFromStart { get => default; }
	public float[] DistanceToNext { get => default; }
	public float[] DistanceToEnd { get => default; }
	public float TotalDistance { get => default; }
	public KnotBehaviour[] KnotBehaviours { get => default; }
	public int SplineBranchIndex { get => default; }
	public void Init(PolyLine polyLine) { }
	public void DeInit() { }
	public void ReCalculate() { }
	public void DrawGizmosPoints(float size, Color colour) { }
	public void DrawGizmosLines(Color colour) { }
	public bool TryGetClosestPoint(float3 checkPoint, out float3 closestPoint, out float distToLine, out float distToEnd, out int lowerIndex, out int upperIndex) { closestPoint = default; distToLine = default; distToEnd = default; lowerIndex = default; upperIndex = default; return default; }
	public bool TryGetPointDistanceAlong(float distanceAlong, int startIndex, out float3 outPoint, out int outLowerIndex) { outPoint = default; outLowerIndex = default; return default; }
}
