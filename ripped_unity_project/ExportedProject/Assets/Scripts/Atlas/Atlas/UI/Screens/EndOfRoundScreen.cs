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
	public class EndOfRoundScreen : AtlasScreen<EndOfRoundScreenBehaviour, EndOfRoundScreen.TransitionData>
	{
		[Serializable]
		public struct LeaderboardEntry
		{
			public int Position;
			public uint NetworkSyncId;
			public int StarCount;
			public int StarDelta;
		}
		public class TransitionData : UIScreenParameters
		{
			public GameDefinitions Definitions;
			public int CurrentRound;
			public RoundResultsState RoundResultsState;
			public List<NetworkPlayer> SortedPlayers;
			public NetworkEventResult Results;
			public NetworkTournament NetworkTournamentResults;
		}
		private const string SlideOutTweenKey = "slideout";
		private const string SlideInTweenKey = "slidein";
		private List<EndOfRoundScreen.LeaderboardEntry> _entries;
		private List<EndOfRoundScreen.LeaderboardEntry> _oldLeaderboardEntries;
		private readonly List<LeaderboardEntryBehaviour> _leaderboardEntries;
		private float _endTimer;
		private List<UITweenLeaf> _entriesToTween;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		protected override void OnUpdate(float dt) { }
		private void PlayStarEmphasisTweens(ref float delay, List<LeaderboardEntryBehaviour> entries) { }
		private void PlayStarDeltaSpawnTweens(ref float delay, List<LeaderboardEntryBehaviour> entries) { }
		private void PlayStarDeltaEnterTweens(ref float delay, List<LeaderboardEntryBehaviour> entries) { }
		private void PlayHideStarTweens(float delay, List<LeaderboardEntryBehaviour> entries) { }
		private void PlayStarSpawnTweens(ref float delay, List<LeaderboardEntryBehaviour> entries) { }
		private void OnStartStarDeltaSpawn() { }
		private void OnStarDeltaEnterTweensStart() { }
		private void OnStarDeltaEnterTweensComplete() { }
		private void OnPlayStarSpawnTweensStart() { }
		private void OnCompleteStarSpawnTweens() { }
		private void OnCompleteSlideOut() { }
		private void OnCompleteSlideIn() { }
		private void LayoutLeaderboard(int numPlayers) { }
		private void UpdateLeaderboard(IList<EndOfRoundScreen.LeaderboardEntry> entries, List<NetworkPlayer> sortedPlayers) { }
		private void SetRoundNumber(int roundNum) { }
		private List<LeaderboardEntryBehaviour> GetCurrentOrderLeaderboardElements() { return default; }
	}
}
