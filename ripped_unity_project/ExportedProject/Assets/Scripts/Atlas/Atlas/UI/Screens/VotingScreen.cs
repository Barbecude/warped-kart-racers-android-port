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
	public class VotingScreen : AtlasScreen<VotingScreenBehaviour, VotingScreen.TransitionData>
	{
		public delegate void OnVoteSelected(DefinitionID choice);
		public delegate void OnVoteAnimationFinished();
		public class VotingPlayerInfo
		{
			public uint Id;
			public string Name;
			public CharacterRepresentationViewBehaviour CharacterRep;
		}
		public class TransitionData : UIScreenParameters
		{
			public VotingScreen.OnVoteSelected OnVoteCast;
			public VotingScreen.OnVoteAnimationFinished OnVoteAnimationFinished;
			public VotingManager.VoteOptionIds[] VotingOptions;
			public VotingManager VotingManager;
		}
		private static readonly uint DEFAULT_SYNC_ID;
		private AssetManager _assetManager;
		private CoroutineRunner _coroutineRunner;
		private AtlasDefinitions _definitions;
		private Coroutine _setDataRoutine;
		private VotingManager _votingManager;
		private Network _network;
		private VotingScreen.VotingPlayerInfo[] _votingPlayerInfos;
		private AssetManagerHandle _prefabHandle;
		private GameObject _voteIconPrefab;
		private List<CanvasGroup> _canvasGroupsToFade;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		private void SetMapData(VotingScreenBehaviour.VoteOptions voteOption, DefinitionID mapID, DefinitionID typeID) { }
		private IEnumerator SetupData() { return default; }
		private void VoteMade(VotingScreenBehaviour.VoteChoice voteChoice) { }
		private void HideInput() { }
		private void OnHostMigrationStarted(bool isHost) { }
		protected override void OnUpdate(float dt) { }
		protected override void OnAfterExit() { }
		private void OnVoteUpdate(NetworkVoteUpdate voteUpdate) { }
		private void SetNewVote(NetworkVote vote) { }
		private int GetVoteInfoIndex(uint syncID) { return default; }
		private void OnVoteStageChanged(VotingManager.Stage stage) { }
		private void ShowTie() { }
		private void ShowWinner() { }
		private void SetTitleText(string text) { }
		private void OnTweenComplete() { }
		private void PopOffVotes() { }
	}
}
