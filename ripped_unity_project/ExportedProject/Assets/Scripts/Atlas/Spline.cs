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
	public struct Spline
	{
		[Serializable]
		public struct Knot
		{
			public float3 Point;
			public float3 TangentIn;
			public float3 TangentOut;
		}
		[Serializable]
		public struct Sample
		{
			public float3 Point;
		}
		private Spline.Knot[] _knots;
		private int _knotCount;
		private int _knotCountNoLoopKnot;
		private bool _loop;
		public Spline.Knot[] Knots { get => default; }
		public int KnotCount { get => default; }
		public Spline.Knot LastKnot { get => default; }
		public bool Loop { get => default; }
		private void Validate() { }
		public static bool KnotsEqual(Spline.Knot lhs, Spline.Knot rhs) { return default; }
		public void Reset() { }
		public PolyLine CreatePolyLine(float stepDistance, SplineDistanceLookup distanceLookup, out SplineLocation[] outSplineLocations) { outSplineLocations = default; return default; }
		public SplineDistanceLookup CreateDistanceLookup(float step) { return default; }
		public Spline.Sample SampleSpline(float distance, SplineDistanceLookup distanceLookup) { return default; }
		public Spline.Sample SampleSpline(SplineLocation location) { return default; }
		public static float3 GetPoint(float t, float3 p0, float3 p1, float3 p2, float3 p3) { return default; }
		private void GetPoints(Spline.Knot lowerKnot, Spline.Knot upperKnot, out float3 outP0, out float3 outP1, out float3 outP2, out float3 outP3) { outP0 = default; outP1 = default; outP2 = default; outP3 = default; }
		public void DrawGizmos(float size, bool drawTangents, Color colour) { }
	}
}
