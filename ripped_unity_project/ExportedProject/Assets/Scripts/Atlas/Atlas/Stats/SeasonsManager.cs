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

namespace Atlas.Stats
{
	public class SeasonsManager
	{
		private AtlasDefinitions _atlasDefinitions;
		private UnlockManager _unlockManager;
		private bool _usingDateRanges;
		private MetagameDefinition _metagameDefinition;
		private SaveManager _saveManager;
		private DateTime _currentDateTime;
		public int StarsAmountBeforeAwards { get => default; set { } }
		public DateTime CurrentDateTime { get => default; }
		public void Init(DependencyManager dependencyManager) { }
		private void SetCurrentDateTime(DateTime newTime) { }
		public void DeInit() { }
		public SeasonDefinition GetCurrentSeason() { return default; }
		private SeasonDefinition GetSeasonByDateRange() { return default; }
		public bool IsSeasonActive(SeasonDefinition seasonDefinition, DateTime dateTime) { return default; }
		public bool IsCurrentSeasonActive() { return default; }
		public DateRange GetActiveDateRange(SeasonDefinition seasonDefinition, DateTime dateTime) { return default; }
		public bool HasUnlockedAndSeenAllRewardsInSeason() { return default; }
		public bool IsContentAvailable(ContentDefinition contentDefinition) { return default; }
		public int GetStarsForSeason(SeasonDefinition seasonDefinition) { return default; }
		public void AddStarsToSeason(SeasonDefinition seasonDefinition, int starsToAdd) { }
		public int GetRewardThreshold(int index) { return default; }
		public DefinitionID GetRewardForIndex(SeasonDefinition seasonDefinition, int index) { return default; }
		public int GetNumberOfSeasonReruns() { return default; }
		private void CheckIfDateRangesOveralp() { }
		private void ValidateDefinitions() { }
		public void UpdateCurrentDateTime() { }
	}
}
