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
	public class PostArcadeScreen : AtlasScreen<PostArcadeScreenBehaviour, PostArcadeScreen.TransitionData>
	{
		public delegate void OptionSelected();
		public enum RewardStage
		{
			Placement = 0,
			DailyChallenges = 1,
			Exit = 2,
		}
		public class TransitionData : UIScreenParameters
		{
			public KartLoadout KartLoadout;
			public PostArcadeScreen.OptionSelected PlayAgainSelected;
			public PostArcadeScreen.OptionSelected ExitSelected;
			public DefinitionID arcadeEventId;
			public bool AutoSkip;
		}
		public class ArcadeScreenData
		{
			public int[] MedalsBeforeRace;
			public int[] MedalsAfterRace;
			public ArcadeEventDefinition.Medal CurrentRank;
			public ArcadeEventDefinition.Medal TargetRank;
			public bool CheckHalfwayReward;
			public bool Rewarded;
		}
		private static readonly int RankUpNothingToBronzeAnimTriggerHash;
		private static readonly int RankUpBronzeToSilverAnimTriggerHash;
		private static readonly int RankUpSilverToGoldAnimTriggerHash;
		private static readonly DefinitionID FTUEStage_9_CharacterProgress_ID;
		private static readonly DefinitionID FTUEStage_CharacterProgress_2_ID;
		private static readonly DefinitionID FTUEStage_17_DailyChallenges_ID;
		private const int InvalidIndex = -1;
		private CharacterDefinition _characterDefinition;
		private MetagameDefinition _metagameDefinition;
		private FrontEndScene _frontEndScene;
		private TransitionManager _transitionManager;
		private float _countDownToNextAward;
		private bool _awardShowing;
		private float _awardShowingTimer;
		private bool _waitingForRankUpAnimatorToFinish;
		private bool _rewardSequenceRequested;
		private int[] _medalsBeforeRace;
		private int[] _medalsAfterRace;
		private ArcadeEventDefinition.Medal _currentMedalRank;
		private ArcadeEventDefinition.Medal _targetMedalRank;
		private int _currentMedalRankIndex;
		private int _targetMedalRankIndex;
		private int _medalsToReachNextRank;
		private int _medalsToReachNextReward;
		private int _minimunNumberOfMedals;
		private bool _checkForHalfwayReward;
		private ArcadeDefinition _arcadeDefinition;
		private DefinitionID _rewardDefinitionId;
		private bool _haveAward;
		private UnlockManager.XPAward.Award _award;
		private uint _characterXPBeforeAward;
		private float _pauseBeforeFirstAward;
		private bool _awardSequenceEnded;
		private bool _waitingForTransition;
		private Sequence _currentSequence;
		private bool _tweenSequenceAnimating;
		private PostArcadeScreen.RewardStage _rewardStage;
		private bool _skipPressed;
		private bool _rewardDisplayed;
		private AudioEvent _audioRank1Event;
		private AudioEvent _audioRank2Event;
		private AudioEvent _audioRank3Event;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		protected override void OnAfterExit() { }
		private bool TryGetNextAward() { return default; }
		private void DisplayReward(ArcadeRewardsData rewardToDisplay) { }
		private ArcadeRewardsData GetLowestReward(List<ArcadeRewardsData> rewards) { return default; }
		private void OnSkipTapped() { }
		private void SetMedalIndicators() { }
		private void StartAward(UnlockManager.XPAward.Award award) { }
		private void HideAward() { }
		protected override void OnUpdate(float dt) { }
		private PostArcadeScreen.ArcadeScreenData CreateScreenData() { return default; }
		private void PlacementAwardSequenceEnded() { }
		private void AllowExit() { }
		private void PlayAgainPressed() { }
		private bool ExitPressed() { return default; }
	}
}
