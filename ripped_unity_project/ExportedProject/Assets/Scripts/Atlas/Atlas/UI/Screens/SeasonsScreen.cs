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
	public class SeasonsScreen : AtlasScreen<SeasonsScreenBehaviour, SeasonsScreen.TransitionData>
	{
		public delegate void OptionSelected();
		public class TransitionData : UIScreenParameters
		{
			public SeasonsScreen.OptionSelected ExitSelected;
			public bool AutoSkip;
			public bool IsLeagueMode;
		}
		public enum RewardStage
		{
			Placement = 0,
			SeasonSummary = 1,
			Exit = 2,
		}
		private static readonly DefinitionID FTUEStage_20_SeasonScreen_1_ID;
		private static readonly DefinitionID FTUEStage_21_SeasonScreen_2_ID;
		private FrontEndScene _frontEndScene;
		private SeasonDefinition _currentSeason;
		private UnlockManager.XPAward.Award _award;
		private Sequence _currentSequence;
		private uint _seasonStarsBeforeAward;
		private uint _targetStars;
		private int _nextRankStars;
		private int _currentRankStars;
		private DefinitionID _nextRewardID;
		private SeasonsScreen.RewardStage _rewardStage;
		private float _countDownToNextAward;
		private bool _haveAward;
		private bool _skipPressed;
		private bool _tweenSequenceAnimating;
		private bool _awardShowing;
		private bool _rewardSequenceRequested;
		private bool _waitingForTransition;
		private bool _awardSequenceEnded;
		private AudioEvent _starsAddedToBarEvent;
		private AudioEvent _audioPanelEvent;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		protected override void OnAfterExit() { }
		private void OnSkipTapped() { }
		private bool ExitPressed() { return default; }
		private bool TryGetNextAward() { return default; }
		private void StartAward(UnlockManager.XPAward.Award award) { }
		private float SpinZoomDuration() { return default; }
		private void HideAward() { }
		protected override void OnUpdate(float dt) { }
		private void PlacementAwardSequenceEnded() { }
		private void StartSummarySequence() { }
		private void AllowExit() { }
		private void RunRewardSequence() { }
	}
}
