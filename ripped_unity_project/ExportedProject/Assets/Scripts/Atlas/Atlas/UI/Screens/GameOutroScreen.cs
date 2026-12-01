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
	public class GameOutroScreen : AtlasScreen<GameOutroScreenBehaviour, GameOutroScreen.TransitionData>
	{
		public class TransitionData : UIScreenParameters
		{
			public GameContextBaseOutroState OutroState;
			public State EnterState;
			public State ExitState;
			public GameContextBase GameContext;
			public AtlasDefinitions Definitions;
			public NetworkResultsUpdater ResultsUpdater;
			public Action ExitGame;
		}
		private OutroSequenceBeginRoundCompleteState _beginRoundCompleteState;
		private OutroSequenceShowPlacementsState _showPlacementsState;
		private bool _showPoints;
		private bool _showTimer;
		private bool _hasWaitTimerElapsed;
		private bool _wasAutoContinued;
		private GameContextPlayerManager _playerManager;
		private AtlasDefinitions _definitions;
		private Network _network;
		private NetworkResultsUpdater _resultsUpdater;
		private UIChallengeController _challengeController;
		private GameOutroScreen.TransitionData _transitionData;
		private readonly List<LeaderboardEntryBehaviour> _instantiatedEntries;
		private int _finishingPosition;
		private int _pointsScored;
		private bool _isBattleMode;
		private bool _isRaceMode;
		private bool _isLeagueMode;
		private bool _playerInfoFinishedEntryAnimation;
		private float _playerInfoExitAnimationStartDelayTimer;
		private bool _playerInfoExitAnimationPlayingOrPlayed;
		private bool _placementSequenceEnterStarted;
		private bool _placementSequenceEnterComplete;
		private bool _endButtonShown;
		private int _lastTimeLeftMillis;
		private UITweenLeaf[] _reusableUITweenLeaves;
		private int _previousResultsCount;
		private const int _reusableUITweenLeavesCapacity = 12;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterExit() { }
		private void OnEnterOutroState() { }
		private void SetMultiplayerScore(int position) { }
		private void OnExitOutroState() { }
		protected override void OnUpdate(float dt) { }
		public override void OnInputFamilyChanged(InputFamily family, InputGlyphMapping[] glyphMappings) { }
		private void OnEntryAnimationComplete() { }
		private void OnCompletePlayerFinishedExitAnimation() { }
		private bool IsResultsAnimationComplete() { return default; }
		private void StartShowPlacement() { }
		private void OnCompleteShowResultsAnim() { }
		private void EmptyReusableTweenLeaves() { }
		private void LayoutLeaderboardEntries(IList<GameContextPlayer> players) { }
		private void OnResultsUpdated(ReadOnlyCollection<NetworkResultsStanding> results) { }
		private void UpdateAllLeaderboardEntries(ReadOnlyCollection<NetworkResultsStanding> results) { }
		private void UpdateLeaderboardEntry(int index, NetworkResultsStanding result) { }
		private LeaderboardEntryBehaviour GetInactivateNonLocalHumanPlayerEntry() { return default; }
		private bool TryGetLeaderboardEntry(Transform transform, out LeaderboardEntryBehaviour entry) { entry = default; return default; }
		private void SetLeaderboardEntry(LeaderboardEntryBehaviour entry, NetworkResultsStanding result) { }
		private Sprite GetCrown(int position) { return default; }
		private string GetFinishTimeText(NetworkResultsStanding result) { return default; }
		private void ToggleLeaderboardEntry(LeaderboardEntryBehaviour entry, bool visible) { }
		private void SetFinishPositionTextAndCrown(int position) { }
		private bool EndGame() { return default; }
		private void OnPlayPlacementSequenceExitComplete() { }
		private void OnPreEnterBeginRoundCompleteState() { }
	}
}
