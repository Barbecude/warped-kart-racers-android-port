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
	public class SingleplayerChapterScreen : AtlasScreen<SingleplayerChapterBehaviour, SingleplayerChapterScreen.TransitionData>
	{
		public delegate void ContinueSelected(DefinitionID eventId);
		public class TransitionData : UIScreenParameters
		{
			public DefinitionID ChapterId;
			public int SelectedEventIndex;
			public int ComingFromEventIndex;
			public SingleplayerChapterScreen.ContinueSelected ContinueSelected;
			public RewardScreen.PostRewardSequence LastRewardInChapterSequence;
			public RewardScreen.PostRewardSequence LastRewardInCampaignSequence;
			public RewardScreen.PostRewardSequence UnlockedCampaignSequence;
			public FrontEndScene FrontEndScene;
		}
		private const float DelayBeforeReward = 0.5f;
		private const float DelayBeforeFillingBar = 0.5f;
		private static readonly DefinitionID SingleplayerChapterScreenFTUEStage_1_ID;
		private static readonly DefinitionID SingleplayerChapterScreenFTUEStage_2_ID;
		private static readonly DefinitionID RewardScreenFTUEStageID;
		private static readonly DefinitionID FTUEStage_16_UnlockingTheGameChapterScreen_ID;
		private static readonly DefinitionID ChpaterPrologueID;
		private UnlockManager _unlockManager;
		private AtlasDefinitions _atlasDefinitions;
		private FrontEndScene _frontEndScene;
		private DefinitionID _selectedEventId;
		private bool _hasCheckedRewards;
		private bool _requestShowNextBackAfterNoModals;
		private FTUEManager _FTUEManager;
		private FTUEStageDefinition _rewardScreenFTUEStageDefinition;
		private int _totalChallengesCompleted;
		private int _totalChallengesCompletedSeen;
		private bool _isGoingToRewardSequence;
		private float _waitToStartTimer;
		private float _barStationaryTimer;
		protected override void OnBeforeEnter() { }
		protected override void OnStartEnter() { }
		protected override void OnAfterEnter() { }
		protected override void OnBeforeExit() { }
		protected override void OnAfterExit() { }
		protected override void OnUpdate(float dt) { }
		private void FillBarPassedFirstReward() { }
		private void FillBarPassedSecondReward() { }
		private void FillBarPassedThirdReward() { }
		private void FillBarPassedReward(int rewardIndex) { }
		private void ProgressBarAnimationFinished() { }
		private bool ShouldDisableInput() { return default; }
		private bool AreAnyFTUEStageUnlockedButNotComplete() { return default; }
		private void SetReward(UIRewardBehaviour rewardBehaviour, DefinitionID rewardId) { }
		private bool RunRewardSequenceIfRewardUnseen(RewardScreen.TransitionData transitionData) { return default; }
		private bool RunRewardSequenceIfRewardUnseen(DefinitionID rewardID) { return default; }
		private void EventButtonPressed(DefinitionID eventId, int eventIndex) { }
		private void SelectEvent(DefinitionID eventId, int eventIndex) { }
		protected override bool CanProgressToNextScreen() { return default; }
		private bool ContinuePressed() { return default; }
	}
}
