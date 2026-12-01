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
	public class PaginationDotController : MonoBehaviour
	{
		[SerializeField] private ScrollRect _targetScroller;
		[SerializeField] private int _numberOfDots;
		[SerializeField] private bool _awaitDotCount;
		[SerializeField] private GameObject _initialDot;
		[SerializeField] private GameObject _dotPrefab;
		[SerializeField] private bool _useDynamicSpeed;
		[SerializeField] private Button _nextButton;
		[SerializeField] private UIAtlasButtonGroup _uISingleSelectionAtlasButtonGroup;
		[SerializeField] private Button _leftTabButton;
		[SerializeField] private Button _rightTabButton;
		[SerializeField] private LayoutGroup _layoutGroup;
		private List<UIAtlasButton> _dotsInstantiated;
		private float _normalizedScrollerPos;
		private int _dotToHighlight;
		private bool _autoScroll;
		private float _normalizedScrollTarget;
		private float _normalizedStartPos;
		private float _startTime;
		private bool _setupCalled;
		private UIAtlasButton _lastSelected;
		private int _dotsContainerSize;
		[SerializeField] private float _scrollSpeed;
		private float _initialScrollSpeed;
		[SerializeField] private bool _autoScrollToSelectionInGroup;
		[SerializeField] private UIAtlasButtonGroup _contentButtonGroup;
		public ScrollRect TargetScroller { get => default; }
		public int DotToHighlight { get => default; }
		public int DotsContainerSize { get => default; }
		public void SetDotAmount(int count) { }
		public void DisablePagination() { }
		public void ScrollToTarget(float normalizedScrollTarget) { }
		public void SnapToTarget(float normalizedScrollTarget) { }
		private void Start() { }
		private void Setup() { }
		private void OnDotPressed(int index) { }
		private float GetHorizontalPadding() { return default; }
		private float GetLeftPadding() { return default; }
		public void MoveScrollerExternal(int index) { }
		private void Update() { }
		public void StartAutoScroll() { }
		private void SetDotHighlightStates() { }
		private void InitDot(UIAtlasButton dot, int index) { }
		private float SetDynamicSpeed(float speed) { return default; }
		private void OnButtonSelected(UIAtlasButton button) { }
		private void OnTabButtonPressed(bool left) { }
	}
}
