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

namespace Atlas.Contexts
{
	public class FrontEndContextLoadoutState : State<FrontEndContextLoadoutState.LoadoutStateData, FrontEndContextLoadoutState.LoadoutTransitionData>
	{
		public enum LoadoutType
		{
			Character = 0,
			Kart = 1,
			Glider = 2,
			Antenna = 3,
			Wheels = 4,
			Boost = 5,
		}
		public class LoadoutStateData : StateData
		{
			public KartLoadout LocalPlayerLoadout;
			public KartLoadout LoadoutOnEntry;
			public bool DelegatesAdded;
			public override void Reset() { }
		}
		public class LoadoutTransitionData : TransitionData
		{
			public bool StartOnCharacterSelect;
			public EventInfo SelectedEventInfo;
		}
		private Action<EventInfo> OnKartSelected;
		private Action<Type, bool, TransitionData> OnBackPressed;
		private Action<KartLoadout> TryFixLoadout;
		private AtlasUIManager _uiManager;
		private TopBarManager _topBarManager;
		private AtlasDefinitions _atlasDefinitions;
		private FrontEndScene _frontEndScene;
		private UnlockManager _unlockManager;
		private SaveManager _saveManager;
		private Network _network;
		private ServicesManager _services;
		private MatchMakingManager _matchMakingManager;
		public void Init(DependencyManager dependencyManager, FrontEndScene frontEndScene) { }
		protected override void OnDeInit() { }
		protected override void OnEnter() { }
		protected override void OnExit() { }
		private bool ShowCharacterSelect() { return default; }
		private void ShowRankRewardScreen() { }
		private void OnLoadoutTypeSelected(FrontEndContextLoadoutState.LoadoutType loadoutType, DefinitionID definitionID) { }
		private void OnMatchStarted(Match match) { }
		private void SinglePlayerFallback() { }
		private bool CharacterSelectBackPressed() { return default; }
		private void DeclineToQuitLobby() { }
		private void BackOutOfState() { }
		private void ShowKartSelect() { }
		private bool KartSelectBackPressed() { return default; }
		private void KartSelected() { }
	}
}
