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

namespace Atlas.FrontEnd
{
	public class FTUEManager
	{
		public const string ItemStageID = "FTUEStage_2_Items";
		private static readonly DefinitionID[] DefaultUnlockIds;
		private AtlasDefinitions _atlasDefinitions;
		private UnlockManager _unlockManager;
		private ServicesManager _servicesManager;
		private AchievementManager _achievementManager;
		private DailyChallengeManager _dailyChallengeManager;
		private AtlasAnalyticsManager _analyticsManager;
		private List<FTUEStageDefinition> _orderedFTUEstageDefinitions;
		private bool _skipFTUE;
		private bool _hasInited;
		public bool SkipFTUE { set { } }
		public void Init(ServicesManager servicesManager, UnlockManager unlockManager, AtlasDefinitions atlasDefinitions, AchievementManager achievementManager, DailyChallengeManager dailyChallengeManager, AtlasAnalyticsManager analyticsManager) { }
		public void Reset() { }
		public void DeInit() { }
		public FTUEStageDefinition GetCurrentStage() { return default; }
		private void MarkStageAsUnlocked(FTUEStageDefinition stageDefinition, bool unlock) { }
		public void MarkStageAsUnlocked(DefinitionID stageDefinitionID, bool unlock) { }
		private void MarkStageAsCompleted(FTUEStageDefinition stageDefinition, bool completed, bool isDebug, bool skipping) { }
		public void MarkStageAsCompleted(DefinitionID stageDefinitionID, bool completed, bool isDebug) { }
		public void EvaluateStages() { }
		public void EvaluateStage(FTUEStageDefinition stageDefinition) { }
		public void EvaluateStage(DefinitionID stageDefinitionID) { }
		public bool IsStageUnlocked(FTUEStageDefinition stageDefinition) { return default; }
		public bool IsStageUnlocked(DefinitionID stageDefinitionID) { return default; }
		public bool IsStageComplete(FTUEStageDefinition stageDefinition) { return default; }
		private bool IsStageComplete(DefinitionID itemStageID) { return default; }
		public bool IsStageUnlockedButNotComplete(FTUEStageDefinition stageDefinition) { return default; }
		public bool IsStageUnlockedButNotComplete(DefinitionID stageDefinitionID) { return default; }
		public bool IsStageUnlockedAndComplete(FTUEStageDefinition stageDefinition) { return default; }
		public bool IsStageUnlockedAndComplete(DefinitionID stageDefinitionID) { return default; }
		private bool ShouldSkipFTUE() { return default; }
	}
}
