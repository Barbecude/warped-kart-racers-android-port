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
	public class ArcadeMapSelectScreen : AtlasScreen<ArcadeMapSelectBehaviour, ArcadeMapSelectScreen.TransitionData>
	{
		public delegate void OptionSelected(string contextName, string mapId);
		public delegate bool NextSelected();
		public class TransitionData : UIScreenParameters
		{
			public ArcadeMapSelectScreen.OptionSelected OptionSelected;
			public DefinitionID LastSelectedDefinitionID;
			public ArcadeMapSelectScreen.NextSelected NextSelected;
			public FrontEndScene FrontEndScene;
		}
		private static readonly DefinitionID FTUEStage_ID;
		private static readonly string ToolTipLocalisationKey;
		private AtlasDefinitions _definitions;
		private AssetManager _assetManager;
		private LocalisationManager _localisationManager;
		private SeasonsManager _seasonsManager;
		private SaveManager _saveManager;
		private GameObject _optionPrefab;
		private AssetManagerHandle _prefabHandle;
		private GameObject _lastSelected;
		private FrontEndScene _frontEndScene;
		private ArcadeDefinition _arcadeDefinition;
		private AssetDefinition[] _rewards;
		private UnlockManager _unlockManager;
		private bool _canCheckForMissedRewards;
		private bool _hasCheckedRewards;
		private bool _mapSelected;
		private UIAtlasButton _lastMapButtonSelected;
		private Dictionary<DefinitionID, ArcadeEventMetagameData[]> _mapIdToArcadeEventDatas;
		private int[] _medalCount;
		private int[] _medalAndAboveCount;
		private Dictionary<GameType, int> _gameTypeToSlot;
		private List<MapDefinition> _mapDefinitions;
		private Dictionary<MapDefinition, UIArcadePanelBehavior> _arcadePanels;
		private Dictionary<ValueTuple<MapDefinition, int>, bool> _recentMedalsPerMapPerEvent;
		private Dictionary<ArcadeEventDefinition.Medal, int> _recentMedals;
		private void ShowToolTips() { }
		private void ShowInfoToolTips() { }
		protected override void OnBeforeEnter() { }
		protected override void OnStartEnter() { }
		protected override IEnumerator OnBeforeEnterCoroutine() { return default; }
		protected override void OnAfterEnter() { }
		protected override bool RequiresBeforeEnterCoroutine() { return default; }
		private IEnumerator BuildOptions() { return default; }
		private UIAtlasButton BuildMapPanels() { return default; }
		private bool ContinuePressed() { return default; }
		private void OnOptionSelected(UIAtlasButton uIAtlasButton, string contextName, string mapId) { }
		protected override void OnAfterExit() { }
		private void AnimateMapPanels() { }
		private bool HasObtainedMedalNow(MapDefinition map, int eventIndex) { return default; }
		private bool HasGoldMedal(MapDefinition map, int index) { return default; }
		protected override void OnUpdate(float dt) { }
		private void RunRewardSequencesIfUnseen() { }
		private bool RunRewardSequenceIfRewardUnseen(int index) { return default; }
		private void SetRewardPanelsAndAnimate() { }
		private int SetAndAnimateReward(int rewardIndex, int delayCount, ArcadeEventDefinition.Medal medal) { return default; }
		private IEnumerator DelayedCheckForMissingRewards(int delayCount) { return default; }
		private Action OnRewardPanelClicked(int rewardID, bool isUnlocked, UIArcadeRewardBehaviour[] rewards) { return default; }
	}
}
