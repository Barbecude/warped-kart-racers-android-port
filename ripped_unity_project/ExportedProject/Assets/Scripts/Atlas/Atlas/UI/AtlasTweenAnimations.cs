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

namespace Atlas.UI
{
	public static class AtlasTweenAnimations
	{
		public class SpinZoomParams
		{
			[SerializeField] private float _minScale;
			[SerializeField] private float _maxScale;
			[SerializeField] private float _angleChange;
			[SerializeField] private float _duration;
			[SerializeField] private bool _holdMaxScale;
			public float MaxScale { get => default; }
			public float MinScale { get => default; }
			public float AngleChange { get => default; }
			public float Duration { get => default; }
			public bool HoldMaxScale { get => default; }
		}
		public class JumpZoomParams
		{
			[SerializeField] private float _maxScale;
			[SerializeField] private float _endScale;
			[SerializeField] private float _jumpPower;
			[SerializeField] private float _duration;
			[SerializeField] private float _delayStart;
			[SerializeField] private float _waitAtEnd;
			public float MaxScale { get => default; }
			public float EndScale { get => default; }
			public float JumpPower { get => default; }
			public float Duration { get => default; }
			public float DelayStart { get => default; }
			public float WaitAtEnd { get => default; }
		}
		public class WiggleParams
		{
			public float Duration;
			public float DelayStart;
			public int Vibrato;
			public float Elasticity;
			public float ScaleFactor;
			public float RotationFactor;
			public Vector3 PositionFactor;
		}
		public static void SpinZoom(RectTransform transform, Action onComplete, AtlasTweenAnimations.SpinZoomParams spinZoomParams, Action onHalfWayComplete) { }
		public static void SpinZoom(RectTransform transform, Action onComplete, float minScale, float maxScale, float angleChange, float duration, bool holdMaxScale, Action onHalfWayComplete) { }
		public static void SpinZoom(RectTransform transform, Vector3 minScale, Vector3 maxScale, Action onComplete, float angleChange, float duration, bool holdMaxScale, Action onHalfWayComplete) { }
		public static void JumpZoom(RectTransform transform, Action onComplete, Action onStart, float maxScale, float endScale, float jumpPower, float duration, float delayStart, float waitAtEnd) { }
		public static void StampImageDown(Image imageToStamp) { }
		public static Sequence Wiggle(RectTransform rectTransform, AtlasTweenAnimations.WiggleParams wiggleParams, Action onComplete) { return default; }
	}
}
