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

namespace Atlas.Contexts
{
	public class FrontEndContextSingleplayerState : State<FrontEndContextSingleplayerState.SingleplayerStateData, FrontEndContextSingleplayerState.SingleplayerTransitionData>
	{
		public class SingleplayerStateData : StateData
		{
			public EventInfo SelectedEventInfo;
			public DefinitionID LastSelectedArcadeMap;
			public DefinitionID LastSelectedFreeplayMap;
			public DefinitionID LastSelectedLeagueMap;
			public DefinitionID SelectedCampaignId { get => default; set { } }
			public override void Reset() { }
		}
		public class SingleplayerTransitionData : TransitionData
		{
			public DefinitionID JumpToEventId;
			public SinglePlayerEventResults LastEventResults;
			public DefinitionID SelectedFreeplayMapId;
			public GameType LastSelectedGameType;
			public EventInfo LastPlayedEvent;
		}
		private static readonly DefinitionID Chapter_Freeplay_1_ID;
		private Action<Type, bool, TransitionData> TransitionFromState;
		private AtlasUIManager _uiManager;
		private TopBarManager _topBarManager;
		private AtlasDefinitions _atlasDefinitions;
		private ContextManager _contextManager;
		private UnlockManager _unlockManager;
		private LocalisationManager _localisationManager;
		private FrontEndScene _frontEndScene;
		private LeagueModeUIManager _leagueModeUIManager;
		private LeagueManager _leagueManager;
		private SaveManager _saveManager;
		private bool _hasUsedGenericIPOverride;
		private TopBarManager.TopBarDelegate.ButtonPressed _backButtonPressedDelegate;
		public void Init(DependencyManager dependencyManager, FrontEndScene frontEndScene) { }
		protected override void OnDeInit() { }
		protected override void OnEnter() { }
		private bool ShowOverview(DefinitionID completedCampaignID) { return default; }
		private bool ShowFreeplay() { return default; }
		private bool ShowArcadeMapSelect() { return default; }
		private void SetBackButtonAndTransitionToScreen(string screenId, UIScreenParameters transitionData, TopBarManager.TopBarDelegate.ButtonPressed backPressed) { }
		private void MapSelected(string contextName, string mapId) { }
		private bool ShowFreeplayDifficultyScreen() { return default; }
		private bool ShowArcadeModeSelectScreen() { return default; }
		private void DifficultySelected(DefinitionID freeplayEventDefinition) { }
		private void ArcadeModeSelected(GameType gameType) { }
		public void EnterLoadOutState() { }
		public bool OverviewBackPressed() { return default; }
		public bool ShowCampaign(DefinitionID campaignId, DefinitionID completedChapterID) { return default; }
		private bool BackOutOfEventSelect() { return default; }
		private bool ShowChapter(DefinitionID chapterId) { return default; }
		private bool ShowChapter(DefinitionID chapterId, int selectedEventIndex, int comingFromEventIndex) { return default; }
		private void EventSelectd(DefinitionID eventId) { }
		public static int GetDuration(EventDefinition.EventDuration duration, GameContextDefinition gameContextDefinition) { return default; }
	}
}
