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
	public class LeagueWeeklyScheduleScreen : AtlasScreen<LeagueWeeklyScheduleBehaviour, LeagueWeeklyScheduleScreen.TransitionData>
	{
		public delegate void OptionSelected(string contextName, string mapId);
		public delegate void NextSelected();
		public delegate void LeaderboardSelected();
		public class TransitionData : UIScreenParameters
		{
			public GameDefinitions Definitions;
			public LeagueWeeklyScheduleScreen.OptionSelected OptionSelected;
			public DefinitionID LastSelectedDefinitionID;
			public LeagueWeeklyScheduleScreen.NextSelected NextSelected;
			public LeagueWeeklyScheduleScreen.LeaderboardSelected LeaderboardSelected;
			public FrontEndScene FrontEndScene;
		}
		private static readonly DefinitionID FTUEStage_ID;
		private static readonly DefinitionID FTUEDemotionStage_ID;
		private static readonly string ToolTipLocalisationKey;
		private AtlasDefinitions _definitions;
		private AssetManager _assetManager;
		private LocalisationManager _localisationManager;
		private SaveManager _saveManager;
		private GameObject _optionPrefab;
		private AssetManagerHandle _prefabHandle;
		private UIAtlasButton _lastSelected;
		private FrontEndScene _frontEndScene;
		private UnlockManager _unlockManager;
		private Dictionary<MapDefinition, UILeagueDayPanelBehaviour> _panels;
		private List<UILeagueDayPanelBehaviour> _panelList;
		private LeagueManager _leagueManager;
		private ToolTipManager _toolTipManager;
		private bool _canProgressToNextScreen;
		private int _lockedButtonDayIndex;
		protected override void OnBeforeEnter() { }
		protected override void OnStartEnter() { }
		protected override IEnumerator OnBeforeEnterCoroutine() { return default; }
		private void ShowToolTips() { }
		private void ShowInfoToolTips() { }
		private void ShowDemotionWarningToolTip() { }
		private void ShowDemotionToolTip() { }
		protected override void OnAfterEnter() { }
		private void SelectButton(UIAtlasButton button) { }
		protected override bool RequiresBeforeEnterCoroutine() { return default; }
		private IEnumerator BuildOptions() { return default; }
		private void PreSelectMap() { }
		private UIAtlasButton BuildMapPanels() { return default; }
		private bool ContinuePressed() { return default; }
		private void LeaderboardPressed() { }
		protected override bool CanProgressToNextScreen() { return default; }
		private void LockedButtonSelected(int dayIndex) { }
		private void LeaderboardOrTooltipSelected() { }
		private void ToggleProgressionToNextScreen(bool canProgressToNextScreen) { }
		private void LockedButtonPressed(int dayIndex) { }
		private void OnOptionSelected(UIAtlasButton uIAtlasButton, MapMetagameData mapMetagameData, string contextName, string mapId, int index) { }
		protected override void OnAfterExit() { }
	}
}
