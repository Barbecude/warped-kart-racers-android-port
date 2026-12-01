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
using UnityEngine.Experimental.Rendering;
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
	public class VotingManager
	{
		public enum Stage
		{
			PreVoting = 0,
			Voting = 1,
			ResultDecided = 2,
			EnterGame = 3,
		}
		public enum Result
		{
			Awaiting = 0,
			Tie = 1,
			OutrightWinner = 2,
		}
		[Serializable]
		public struct WeightedMap
		{
			public MapDefinition Map;
			public float Weight;
		}
		public delegate void OnVoteStageChanged(VotingManager.Stage stage);
		[Serializable]
		public struct VoteOptionIds
		{
			public DefinitionID GameType;
			public DefinitionID Map;
			public void Reset() { }
			public bool AreSet() { return default; }
			public override string ToString() { return default; }
		}
		private readonly int VOTE_DOWN_CAP;
		private const string RaceGameContextID = "RaceGameContext";
		private VotingManager.VoteOptionIds[] _cachedVoteOptionIds;
		private Network _network;
		private NetworkIdentifiers _networkIdentifiers;
		private ServicesManager _services;
		private SeasonsManager _seasonsManager;
		private bool _addedListeners;
		private Dictionary<string, int> _voteTally;
		private Random _rand;
		private NetworkSessionTime _voteFinishTime;
		private NetworkVoteStart _cachedHostVoteUpdate;
		private VotingManager.Stage _stage;
		private VotingManager.VoteOptionIds _cachedWinningIDs;
		private VotingManager.Result _result;
		private AtlasDefinitions _atlasDefinitions;
		private Dictionary<short, int> _votedDownMapTally;
		private List<NetworkPlayer> _AIPlayersWithNoVote;
		private Dictionary<short, int> _humanVoteTally;
		private MetagameDefinition _metagameDefinition;
		private float _timeUntilNextAIVote;
		private bool _allowAIVoting;
		private List<MapDefinition> _mapDefinitionListScratchList;
		private List<VotingManager.WeightedMap> _weightedMapScratchList;
		public VotingManager.OnVoteStageChanged VoteStageChanged;
		public VotingManager.VoteOptionIds[] CachedVotingOptions { get => default; }
		public VotingManager.Stage VotingManagerStage { get => default; set { } }
		public VotingManager.VoteOptionIds WinningIds { get => default; }
		public VotingManager.Result CachedResult { get => default; }
		public bool DisableAIVoting { get => default; set { } }
		public void Init(DependencyManager dependencyManager) { }
		public void DeInit() { }
		public void Update(IUpdateParams updateParams) { }
		public void VotingStarted() { }
		public bool TrySetVoteListeners(bool add) { return default; }
		public void SetVoteData(NetworkVoteStart voteStart) { }
		public void GetIdentifierFromKey(short key, out string outIdentifier) { outIdentifier = default; }
		public void GetKeyFromIdentifier(string identifier, out short outKey) { outKey = default; }
		public void VotingFinished() { }
		public VotingManager.VoteOptionIds GetWinningIds(NetworkVoteResult voteResult) { return default; }
		public void CastVote(DefinitionID mapID, NetworkPlayer networkPlayer) { }
		public float GetSecondsLeftToVote() { return default; }
		public void DebugLog(string log) { }
		public void DecideVoteOptions(EventInfo eventInfo) { }
		private void CastVote(short mapKey, NetworkPlayer networkPlayer) { }
		private List<MapDefinition> FilterMapsFromTournament(List<MapDefinition> mapDefinitions) { return default; }
		private void OnHostMigrationSynced(NetworkSessionTime resumeTime, uint delta) { }
		private void OnVoteStarted(NetworkVoteStart hostVoteStart) { }
		private void OnVoteUpdate(NetworkVoteUpdate voteUpdate) { }
		private void OnAllPlayersVoted(NetworkVoteUpdate voteUpdate, VoteEndReason voteEndReason) { }
		private bool IsVoteResultFinal() { return default; }
		private void SetVoteResult(VotingManager.VoteOptionIds voteWinner) { }
		private void OnVoteFinished(NetworkVoteResult voteResult) { }
		private void CastAIVote() { }
		private void SetNextAiVoteTime() { }
		private float FillWeightedMapList(List<MapDefinition> maps, List<VotingManager.WeightedMap> weightMapList) { return default; }
		private void SelectMapsForVoting(List<MapDefinition> maps, out MapDefinition outMap1, out MapDefinition outMap2) { outMap1 = default; outMap2 = default; }
		private int SelectWeightedMapIndex(float selectionValue, List<VotingManager.WeightedMap> weightedMaps) { return default; }
		private VotingManager.WeightedMap SelectWeightedMapAndRemove(float selectionValue, List<VotingManager.WeightedMap> weightedMaps) { return default; }
	}
}
