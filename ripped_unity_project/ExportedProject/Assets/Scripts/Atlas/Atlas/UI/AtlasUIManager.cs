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
	public class AtlasUIManager
	{
		private UIManager _uiManager;
		private InputManager _inputManager;
		private MusicManager _musicManager;
		private ContextManager _contextManager;
		private readonly Dictionary<string, FrontEndScreen3DSceneDefinition> _screen3DSceneLookup;
		private bool _isInited;
		public UIManager CoreUIManager { get => default; }
		public bool IsInited { get => default; }
		public void Init(DependencyManager dependencyManager, GameObject managerPrefab, Transform rootTransform, int layerCount, UIScreenParameters sharedScreenParameters) { }
		public void DeInit() { }
		public void Update(float dt) { }
		public void LateUpdate(float dt) { }
		private void OnScreenBeforeEnter(UIScreen screen, int layer) { }
		private void OnScreenEnter(UIScreen screen, int layer) { }
		private void OnScreenExit(UIScreen screen, int layer) { }
		public void TransitionToScreen(string id, int layerIndex, UIScreenParameters screenParams) { }
		public bool ShowScreen(string id, int layerIndex, UIScreenParameters screenParameters, bool startInvisible) { return default; }
		public void HideScreen(int layerIndex) { }
		public void ClearLayer(int layerIndex) { }
		public void ClearLayerAndShowScreen(string screenId, int layerIndex, UIScreenParameters screenParameters) { }
		public bool IsLayerReady(int layerIndex) { return default; }
		public UIScreen.State GetLayerState(int layerIndex) { return default; }
		public void EnableInput(int screenLayer, bool enabled) { }
		public void SetScreenVisible(int screenLayer, bool visible) { }
		private void LoadDefinitions(GameDefinitions definitions) { }
	}
}
