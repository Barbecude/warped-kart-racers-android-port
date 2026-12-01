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

namespace Atlas.Maps
{
	public class MapSequenceBehaviour : MonoBehaviour
	{
		public enum TimelineEvent
		{
			IntroVO = 0,
		}
		private Action<MapSequenceBehaviour.TimelineEvent> OnTimelineEvent;
		[SerializeField] private Transform _introOutroCameraParentTransform;
		[SerializeField] private PlayableDirector _director;
		[SerializeField] private VirtualCamera _virtualCamera;
		[SerializeField] private TimelineAsset _mapPan;
		[SerializeField] private TimelineAsset _introPlayerPan;
		[SerializeField] private IntroTimings _introTimings;
		[SerializeField] private TimelineAsset _outroPlayerPan;
		[SerializeField] private List<TimelineAsset> _autoDriveCameraChangePansPrimary;
		[SerializeField] private List<TimelineAsset> _autoDriveCameraChangePansSecondary;
		public Transform IntroOutroCameraParentTransform { get => default; }
		public PlayableDirector Director { get => default; }
		public VirtualCamera VirtualCamera { get => default; }
		public TimelineAsset MapPan { get => default; }
		public TimelineAsset IntroPlayerPan { get => default; }
		public IntroTimings IntroTimings { get => default; }
		public TimelineAsset OutroPlayerPan { get => default; }
		public List<TimelineAsset> AutoDriveCameraChangePansPrimary { get => default; }
		public List<TimelineAsset> AutoDriveCameraChangePansSecondary { get => default; }
		public void TriggerVO(int timelineEventVlaue) { }
	}
}
