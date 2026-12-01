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

namespace Atlas.UI.Screens
{
	public class TopBarScreen : AtlasScreen<TopBarScreenBehaviour, TopBarScreen.TransitionData>
	{
		public enum ElementType
		{
			Invalid = -1,
			BackButton = 0,
			SettingsButton = 1,
			GameCenterButton = 2,
			TransparentGameCenterButton = 3,
			NextButton = 4,
			PadlockButton = 5,
			BackPanel = 6,
			NextPanel = 7,
			TitlePanel = 8,
			Count = 9,
		}
		public enum ElementState
		{
			Hidden = 0,
			AnimatingIn = 1,
			Shown = 2,
			AnimatingOut = 3,
		}
		[Serializable]
		public struct Element
		{
			public TopBarScreen.ElementType ElementType;
			public RectTransform Root;
			public RectTransform AnimationRoot;
			public Vector3 AnimatedInLocalPosition;
			public Vector3 AnimatedOutLocalPosition;
			public UIAtlasButton Button;
			public TopBarScreen.ElementState State;
			public TopBarScreen.ElementState RequestedState;
			public Action<TopBarScreen.Element> AnimateInAction;
			public Action<TopBarScreen.Element> AnimateOutAction;
			public TweenCallback AnimatingOutComplete;
			public TweenCallback AnimatingInComplete;
		}
		public class TransitionData : UIScreenParameters
		{
			public TopBarManager TopBarManager;
			public ServicesManager ServicesManager;
		}
		private static readonly Vector3 SidePanelScreenOffset;
		private static readonly Vector3 TopPanelScreenOffset;
		private TopBarScreen.Element[] _elements;
		private TopBarManager.TopBarButton _defaultSelectionButton;
		private float _nexxtPanelEnabledVisuals;
		private bool _nextPanelEnabled;
		private string _nextTitleLocKey;
		private Sprite _nextTitleIcon;
		private Material _nextButtonMaterial;
		public void SetNextPanelEnabledVisuals(bool disabled) { }
		protected override void OnUpdate(float dt) { }
		public void SetNextTitle(string titleLocKey, Sprite icon) { }
		public void ReLayoutTitle() { }
		private TopBarScreen.ElementType GetElementType(TopBarManager.TopBarButton topBarButton) { return default; }
		private TopBarScreen.Element CreateElement(Transform root, Transform animationRoot, UIAtlasButton button, TopBarScreen.ElementType elementType, Vector3 outOffset, Action<TopBarScreen.Element> animateIn, Action<TopBarScreen.Element> animateOut) { return default; }
		private TopBarScreen.ElementState VisibleToElementState(bool visible) { return default; }
		public void RequestButtonVisible(TopBarManager.TopBarButton topBarButton, bool visible, bool animate) { }
		public void RequestElementVisible(TopBarScreen.ElementType elementType, bool visible, bool animate) { }
		public TopBarScreen.ElementState GetElementState(TopBarManager.TopBarButton topBarButton) { return default; }
		private void ForceButtonState(TopBarScreen.ElementType elementType, bool visible) { }
		private void AnimateInSlash(TopBarScreen.Element element) { }
		private void AnimateOutSlash(TopBarScreen.Element element) { }
		private void AnimateInTitle(TopBarScreen.Element element) { }
		private void AnimateOutTitle(TopBarScreen.Element element) { }
		private void AnimateInButton(TopBarScreen.Element element) { }
		private void AnimateOutButton(TopBarScreen.Element element) { }
		private void UpdateElement(TopBarScreen.ElementType elementType) { }
		private void OnElementAnimatingOutComplete(TopBarScreen.ElementType elementType) { }
		private void OnElementAnimatingInComplete(TopBarScreen.ElementType elementType) { }
		private bool IsElementTypeListed(TopBarScreen.ElementType elementType, List<TopBarManager.TopBarButton> topBarButtons) { return default; }
		public void ShowButtons(List<TopBarManager.TopBarButton> topBarButtons, List<TopBarManager.TopBarButton> topBarIgnoreButtons) { }
		public void ShowBackingPanelsIfRequired(bool ignoreBackPanel, bool ignoreNextPanel) { }
		public void HideNextPanel(bool animate) { }
		public void HideAll(bool animate) { }
		public void HideButtonsNotRequired(List<TopBarManager.TopBarButton> topBarButtons, List<TopBarManager.TopBarButton> topBarIgnoreButtons) { }
		protected override void OnBeforeEnter() { }
		protected override void OnAfterExit() { }
		private void OnButtonPressed(TopBarManager.TopBarButton topBarButton) { }
		public void OnTransparentGameCenterButtonSelected() { }
		public void OnTransparentGameCenterButtonDeselected() { }
	}
}
