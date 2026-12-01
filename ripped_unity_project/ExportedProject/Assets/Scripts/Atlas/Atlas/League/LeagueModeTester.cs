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

namespace Atlas.League
{
	public static class LeagueModeTester
	{
		[Serializable]
		public struct DecayData
		{
			public int newLeagueIndex;
			public LeagueDecayType decayType;
		}
		private static readonly int bronze;
		private static readonly int silver;
		private static readonly int gold;
		private static readonly int platinum;
		private static readonly int diamond;
		private static readonly int master;
		public static void TestMapGeneration(LeagueModeDefinition leagueMode) { }
		public static void TestPromotionsAndDemotions(LeagueModeDefinition def) { }
		public static void TestNextLeague(LeagueModeDefinition def) { }
		public static void TestPlacements(LeagueModeDefinition definition) { }
		public static void TestDecay(LeagueModeDefinition def) { }
		private static List<LeagueModeTester.DecayData> TestDecayForAllLeagues(LeagueModeDefinition definition, DateTime latestPlayedDate, DateTime currentWeek) { return default; }
		public static void TestStarConversion(LeagueModeDefinition def) { }
		public static void TestPodiumPlaceBrokenLeaderboard(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodiumPlaceBrokenLeaderboard2(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodiumPlaceBrokenLeaderboard3(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodium1stPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodium2ndPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodium6thPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodium11thPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodium12thPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestPodiumPlace(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager, int placement) { }
		public static void TestPodiumAsIs(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager) { }
		public static void TestDecayDemotion(LeaguePlayerSave save, SeasonsManager seasonsManager, SaveManager saveManager, int days) { }
		public static void ToggleTieWithAI(LeagueManager leagueManager) { }
	}
}
