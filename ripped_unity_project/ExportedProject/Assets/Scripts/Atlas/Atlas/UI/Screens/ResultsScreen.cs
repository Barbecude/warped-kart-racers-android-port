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
	public class ResultsScreen : AtlasScreen<ResultsScreenViewBehaviour, ResultsScreen.TransitionData>
	{
		[Serializable]
		public struct Result
		{
			public uint SyncId;
			public NetworkLoadout Loadout;
			public string Name;
			public static List<ResultsScreen.Result> FromNetworkResults(IList<NetworkResultsStanding> results, NetworkLobby lobby) { return default; }
			public static List<ResultsScreen.Result> FromTournament(NetworkTournament tournament, NetworkLobby lobby) { return default; }
			public static List<ResultsScreen.Result> FromLeague(NetworkPlayer player, List<LeagueLeaderboardData> data, AtlasDefinitions definitions, SaveManager saveManager) { return default; }
			private static Dictionary<uint, string> GenerateNameLookup(NetworkLobby lobby) { return default; }
			private static ResultsScreen.Result FromSyncId(uint syncId, NetworkLobby lobby, Dictionary<uint, string> names) { return default; }
		}
		public delegate void ContinueSelected();
		public class TransitionData : UIScreenParameters
		{
			public List<ResultsScreen.Result> Results;
			public ResultsScreen.ContinueSelected ContinueSelected;
			public bool ShouldScreenDismissLoadingTransition;
		}
		private const string HoorayUIAudioName = "event:/UI/Front_End/ResultHooray";
		private const string CelebrationFirejetsAudioName = "event:/Gameplay_SFX/FireJets2D";
		private const float TimeToPlayFireJets = 3.9f;
		private const float TimeToShowNextButton = 1f;
		private FrontEndScene _frontEndScene;
		private MultiplayerCeremonyBehaviour _multiplayerCeremonyBehaviour;
		private bool _waitingOnCameraFlyThru;
		private bool _cameraFlyThruHasFinished;
		private int _waitToSettleFrames;
		private WaitForSeconds _labelPopWait;
		private WaitForSeconds _continuePopWait;
		private Coroutine _labelPopCoroutine;
		private bool _waitingOnLoad;
		private float _playFirejetsAudioTimer;
		private float _showNextButtonTimer;
		protected override void OnBeforeEnter() { }
		protected override void OnUpdate(float dt) { }
		protected override void OnAfterExit() { }
		private void OnCameraFlyThruComplete() { }
		private void HideAllUI() { }
		private IEnumerator AnimateUIInRoutine() { return default; }
		private bool ContinuePressed() { return default; }
	}
}
