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
	public class LeagueLeaderboardScreen : AtlasScreen<LeagueLeaderboardBehaviour, LeagueLeaderboardScreen.TransitionData>
	{
		public delegate void NextSelected();
		public class TransitionData : UIScreenParameters
		{
			public GameDefinitions Definitions;
			public LeagueLeaderboardScreen.NextSelected NextSelected;
			public FrontEndScene FrontEndScene;
			public bool IsPostPodium;
		}
		public delegate void RewardPanelClicked(int rewardID, bool isUnlocked, UILeagueRewardBehaviour[] rewards);
		private FrontEndScene _frontEndScene;
		private LeagueManager _leagueManager;
		private List<UITweenLeaf> _entriesToTween;
		private const string SlideOutTweenKey = "slideout";
		private const string SlideInTweenKey = "slidein";
		private Coroutine _slideOutCoroutine;
		private Coroutine _slideInCoroutine;
		private List<LeagueLeaderboardData> _currentLeaderboardData;
		private List<LeagueLeaderboardData> _previousLeaderboardData;
		protected override void OnBeforeEnter() { }
		private void ShowStarsBox() { }
		private void PrepareAnimation() { }
		protected override void OnStartEnter() { }
		protected override bool RequiresBeforeEnterCoroutine() { return default; }
		protected override IEnumerator OnBeforeEnterCoroutine() { return default; }
		protected override void OnAfterEnter() { }
		private void SelectButton(UIAtlasButton button) { }
		private IEnumerator BuildOptions() { return default; }
		private void SetRowData(List<LeagueLeaderboardData> data) { }
		private void HideEqualSigns() { }
		private bool NextPressed() { return default; }
		private void SetupLeagueRank() { }
		private void SetupTimeRemaining() { }
		private void SetupRewards() { }
		private Action OnRewardPanelClicked(int rewardID, bool isUnlocked, UILeagueRewardBehaviour[] rewards) { return default; }
		protected override void OnAfterExit() { }
		private void Animate() { }
		private IEnumerator PlaySlideOut(float delayCount) { return default; }
		private void OnCompleteSlideOut() { }
		private IEnumerator PlaySlideIn(float delayCount) { return default; }
		private void SetPreviousPositions() { }
		private bool AnyLeaderboardChanges() { return default; }
	}
}
