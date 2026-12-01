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
using UnityEngine.Experimental.Rendering;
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
	public class TransitionManager
	{
		public enum WipeStyle
		{
			KeyArt = 0,
			PurpleWithIcon = 1,
		}
		public enum State
		{
			Hidden = 0,
			Showing = 1,
			FullyVisible = 2,
			Hiding = 3,
		}
		private bool _inited;
		private AtlasUIManager _uiManager;
		private int _screenLayer;
		private string _screenId;
		private TransitionManager.State _state;
		private UnityEvent<int, string, Sprite> _hideEvent;
		private UnityEvent<int, Sprite> _revealEvent;
		private UnityEvent<bool> _queryPlayingAnimation;
		private static readonly ProfilerMarker _updateProfilerMarker;
		public bool IsTransitionFullyVisible { get => default; }
		public bool IsTransitionEnding { get => default; }
		public bool IsTransitionVisible { get => default; }
		public bool IsTransitionHidden { get => default; }
		public void Init(AtlasUIManager uiManager, int screenLayer, string screenId, string statusMessageLocKey) { }
		public void DeInit() { }
		public void Update(float dt) { }
		public bool StartTransitionSequence(int layerIndex, string statusLabelKey, Sprite overrideSpriteMask, bool force) { return default; }
		public bool IsReady() { return default; }
		public bool EndTransitionSequence(int layerIndex, Sprite overrideSpriteMask, bool force) { return default; }
		public IEnumerator WaitUntilFullyVisible(float timeOut) { return default; }
		private void SetState(TransitionManager.State state) { }
		private void IsAnimationPlaying(bool playing) { }
	}
}
