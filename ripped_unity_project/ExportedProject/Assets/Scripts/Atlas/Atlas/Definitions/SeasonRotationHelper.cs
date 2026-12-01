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

namespace Atlas.Definitions
{
	public class SeasonRotationHelper
	{
		private const int _daysInAWeek = 7;
		public static SeasonDefinition GetCurrentEpisode(List<SeasonDefinition> seasons, RotationTypeDefinition type, DateTime dateTime, DateTime startDate, string defaultSeasonID, int numberOfWeeks) { return default; }
		public static bool IsRotationActive(DateTime dateTime, DateTime startDate) { return default; }
		private static SeasonDefinition GetEpisodeByWeek(List<SeasonDefinition> seasons, DateTime dateTime, DateTime startDate) { return default; }
		private static SeasonDefinition GetEpisodeByNumberOfWeeks(List<SeasonDefinition> seasons, DateTime dateTime, DateTime startDate, int numberOfWeeks) { return default; }
		private static SeasonDefinition GetEpisodeByMonth(List<SeasonDefinition> seasons, DateTime dateTime, DateTime startDate) { return default; }
		public static DateRange GetEpisodeDateRange(List<SeasonDefinition> seasons, RotationTypeDefinition rotationType, DateTime dateTime, DateTime startDate, int numberOfWeeks) { return default; }
		private static DateRange GetMonthlyDateRange(DateTime dateTime) { return default; }
		private static DateRange GetNumberOfWeekDateRange(DateTime startDate, DateTime dateTime, int numberOfWeeks) { return default; }
		public static int GetNumberOfReruns(DateTime date, DateTime startDate, RotationTypeDefinition type, int seasonCount) { return default; }
		private static int GetMonthlyReruns(DateTime date, DateTime startDate, int seasonCount) { return default; }
		private static int GetNumberOfWeeksReruns(DateTime date, DateTime startDate) { return default; }
		private static int GetWeeklyReruns(DateTime date, DateTime startDate) { return default; }
		public static List<SeasonDefinition> GetSeasonDefinitions(List<RotationEntry> rotationEntries) { return default; }
	}
}
