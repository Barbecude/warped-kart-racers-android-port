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
	public class TopBarManager
	{
		public enum TopBarButton
		{
			Back = 0,
			Settings = 1,
			GameCenter = 2,
			CharacterRank = 3,
			Seasons = 4,
			TransparentGameCenter = 5,
			Next = 6,
			Title = 7,
			Padlock = 8,
		}
		public class ScreenButtonRequest
		{
			public int Layer;
			public List<TopBarManager.TopBarButton> TopBarButtons;
			public List<TopBarManager.TopBarButton> TopBarIgnoreButtons;
		}
		[Serializable]
		public struct TopBarDelegate
		{
			public delegate bool ButtonPressed();
			public TopBarManager.TopBarDelegate.ButtonPressed OnButtonPressed;
		}
		public static readonly int TopBarButtonCount;
		private AtlasUIManager _uiManager;
		private InputManager _inputManager;
		private LocalisationManager _localisationManager;
		private TopBarScreen _topBarScreen;
		private TopBarManager.TopBarDelegate[] _buttonMap;
		private TopBarManager.ScreenButtonRequest _screenButtonDeferredRequest;
		public bool HasScreen { get => default; }
		private int TopBarLayer { get => default; }
		public void Init(AtlasUIManager uiManager, InputManager inputManager, LocalisationManager localisationManager) { }
		public void DeInit() { }
		public void Update(float dt) { }
		public void SetScreen(TopBarScreen topBarScreen) { }
		public void SetButtonFunc(TopBarManager.TopBarButton topBarButton, TopBarManager.TopBarDelegate.ButtonPressed func) { }
		public void ButtonPressed(TopBarManager.TopBarButton topBarButton) { }
		private void OnStartBeforeEnterScreen(UIScreen screen, int layer) { }
		private void OnStartEnterScreen(UIScreen screen, int layer) { }
		private void OnFinishEnterScreenEvent(UIScreen screen, int layer) { }
		private void OnStartExitScreen(UIScreen screen, int layer) { }
		private void RequestDeferredTopBarState(int layer, List<TopBarManager.TopBarButton> topBarButtons, List<TopBarManager.TopBarButton> topBarIgnoreButtons) { }
		public void RequestButtonVisible(TopBarManager.TopBarButton topBarButton, bool visible, bool animate) { }
		public TopBarScreen.ElementState GetButtonElementState(TopBarManager.TopBarButton topBarButton) { return default; }
		public void SetNextPanelEnabledVisuals(bool enabled) { }
		public void RequestHideBackAndNextAndPanels() { }
		public void HideNextPanel(bool animate) { }
		public void HideAll() { }
		public void SetNextTitle(string titleLocKey, Sprite icon) { }
		public void ReLayoutTitle() { }
	}
}
