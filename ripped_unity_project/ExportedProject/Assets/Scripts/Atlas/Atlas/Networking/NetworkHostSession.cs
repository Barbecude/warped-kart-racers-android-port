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

namespace Atlas.Networking
{
	public class NetworkHostSession : NetworkSession
	{
		private readonly List<NetworkGameMode> _receivedLoadGameModes;
		private readonly List<uint> _resultDoneBySyncId;
		private readonly List<NetworkEventStanding> _finishedPlayersBuffer;
		private readonly List<uint> _migrationDoneBySyncId;
		public override void Update(IUpdateParams updateParams) { }
		public override void LateUpdate() { }
		public override void CastVote(NetworkPlayer fromPlayer, short data) { }
		public override void CastVotes(List<NetworkVote> votes) { }
		public override void RespondToUsableRequest(short usableDefinitionKey, NetworkPlayer toPlayer) { }
		public override void RequestGameModeLoaded() { }
		public override void RequestOwnedPlayerFinished(NetworkPlayer player, float splinePosition, uint finalScore, bool dnf, NetworkSessionTime timeStamp) { }
		private void UpdateFinish(List<NetworkEventStanding> standings, uint syncId, NetworkSessionTime timeStamp, bool dnf) { }
		public override void SetVoteOptions(short firstMapKey, short firstGameModeKey, short secondMapKey, short secondGameModeKey, int voteDurationInMs) { }
		public override void SetVoteResult(short mapKey, short gameModeKey) { }
		public override void RequestResultsFinished() { }
		public override void SendHostMigrationState() { }
		protected override void OnSessionPlayerDisconnected(Player player) { }
		private void SetVote(NetworkVote vote) { }
		private void AddAndCheckResultsDone(uint syncId) { }
		private void CheckResultsDone() { }
		private void CheckAndAdvanceFinish() { }
		private void InternalGameModeLoaded(NetworkGameMode networkGameMode) { }
		private void InternalSendVotesAndCheckAdvance() { }
		private void CheckAndAdvanceGameMode() { }
		private void CheckAndAdvanceHostMigration() { }
		private void OnClientCarUpdate(ClientUpdateHolder clientUpdate, uint syncId) { }
		private void OnClientVote(ClientUpdateHolder clientUpdate) { }
		private void OnClientStanding(ClientUpdateHolder clientUpdate) { }
		private void OnClientGameModeData(ClientUpdateHolder clientUpdate) { }
		private void OnClientRequestUsable(ClientUpdateHolder clientUpdate, uint syncId) { }
		private void OnClientUpdate(ClientUpdateHolder clientUpdate, uint syncId) { }
	}
}
