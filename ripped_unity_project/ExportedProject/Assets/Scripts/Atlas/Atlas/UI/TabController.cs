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
	public class TabController : MonoBehaviour, IInputFamilyChangeListener
	{
		public class TabPanel
		{
			[SerializeField] private UIAtlasButton _button;
			[SerializeField] private GameObject _contentRoot;
			[SerializeField] private UIAtlasButtonGroup _singleSelectionButtonGroup;
			[SerializeField] private PaginationDotController _paginationDotController;
			[SerializeField] private ScrollRect _scrollRect;
			[SerializeField] private GridLayoutGroup _layoutGrid;
			[SerializeField] private TabController.TabData _tabData;
			public UIAtlasButton Button { get => default; }
			public GameObject ContentRoot { get => default; }
			public UIAtlasButtonGroup SingleSelectionButtonGroup { get => default; }
			public PaginationDotController PaginationDotController { get => default; }
			public ScrollRect ScrollRect { get => default; }
			public GridLayoutGroup GridLayoutGroup { get => default; }
			public GameObject LastCenteredGameObject { get => default; set { } }
			public TabController.TabData TabData { get => default; }
		}
		public class TabData : MonoBehaviour
		{
		}
		private Action<TabController.TabPanel, TabController.TabPanel> OnTabChanged;
		[SerializeField] private TabController.TabPanel[] _tabs;
		private TabController.TabPanel _currentTab;
		private GameObject[] _previousSelectedObjectPerTab;
		private int _screenLayer;
		[SerializeField] private Button _prevTabButton;
		[SerializeField] private Button _nextTabButton;
		[SerializeField] private bool _allowControllerNavigation;
		[SerializeField] private bool _tabsWrapWhenUsingController;
		[SerializeField] private bool _forceSelectSelectionInTabWhenTabSelected;
		public TabController.TabPanel[] Tabs { get => default; }
		public TabController.TabPanel CurrentTab { get => default; }
		public void Init(int startingTabIndex) { }
		public void DeInit() { }
		private void SelectPreviousTab() { }
		private void SelectNextTab() { }
		private int GetSelectedTab() { return default; }
		private void SelectTab(int index, bool playTabChangeAudio) { }
		private void MakeSelectionInTabIfKeyboardOrController(int index) { }
		public void SetSelectedGameObjectInTab(int tabIndex, GameObject item) { }
		public void SetSelectedGameObjectInTab(TabController.TabPanel tab, GameObject item) { }
		public GameObject GetSelectedGameObjectInTab(int tabIndex) { return default; }
		private void OnTabPressed(TabController.TabPanel tab) { }
		private bool IsItemInTab(GameObject item, int tabIndex) { return default; }
		public void OnInputFamilyChanged(InputFamily family, InputGlyphMapping[] glyphMappings) { }
	}
}
