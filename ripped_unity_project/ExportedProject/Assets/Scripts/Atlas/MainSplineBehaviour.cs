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

public class MainSplineBehaviour : FeatureBehaviour
{
	private SplinePolyLine _splinePolyLine;
	private List<MainSplineKnotBehaviour> _knotBehaviours;
	[SerializeField] private float _resolution;
	[SerializeField] private float _curvature;
	private bool _loop;
	public SplinePolyLine SplinePolyLine { get => default; }
	public List<MainSplineKnotBehaviour> KnotBehaviours { get => default; }
	public bool Loop { get => default; }
	public override int GetPriority() { return default; }
	public void Init() { }
	public void DeInit() { }
	public void SplitPolyLine(out PolyLine[] polylines) { polylines = default; }
	public PolyLine SplitPolyLine(int startKnotIndex, int endKnotIndex) { return default; }
	public KnotBehaviour[] GetKnots(int startIndex, int endIndex) { return default; }
	public void AddUpdateableDependency(TrackEditorUpdatableBehaviour behaviour) { }
	public void ClearUpdateableDependencies() { }
	protected override void OnCalculate() { }
	public override bool TryGetClosestPoint(float3 checkPoint, out PolyLine outPolyline, out int outPointIndex) { outPolyline = default; outPointIndex = default; return default; }
	public override bool TryGetClosestEndPoint(float3 checkPoint, out PolyLine outPolyline, out int outPointIndex) { outPolyline = default; outPointIndex = default; return default; }
	public override int GetPolyLineCount() { return default; }
	public override bool TryGetPolyLine(int index, out PolyLine outPolyline) { outPolyline = default; return default; }
	private void OnDrawGizmosSelected() { }
	private void OnDrawGizmos() { }
}
