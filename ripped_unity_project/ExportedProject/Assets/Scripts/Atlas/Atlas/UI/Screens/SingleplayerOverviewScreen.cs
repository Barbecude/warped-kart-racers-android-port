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
	public class SingleplayerOverviewScreen : AtlasScreen<SingleplayerOverviewBehaviour, SingleplayerOverviewScreen.TransitionData>
	{
		public delegate bool ContinueSelected(DefinitionID campaignId, DefinitionID completedChapterID);
		public class TransitionData : UIScreenParameters
		{
			public SingleplayerOverviewScreen.ContinueSelected ContinueSelected;
			public DefinitionID CompletedCampaignID;
		}
		[Serializable]
		public struct QueuedAnim
		{
			public uint TypePriority;
			public uint AnimPriority;
			public UIAtlasButton Button;
			public int AnimHash;
		}
		private static readonly DefinitionID FTUEStage_14_UnlockingTheGame_ID;
		private static readonly float ANIM_WAIT_TIME;
		private float _currentAnimWaitTime;
		public static readonly Dictionary<int, uint> AnimPriorities;
		private List<SingleplayerOverviewScreen.QueuedAnim> _queuedAnimList;
		private bool _unlockAnimQueued;
		private int _numCTAAnimsQueued;
		protected override void OnBeforeEnter() { }
		private void SetupArcadePanel(AtlasDefinitions atlasDefinitions) { }
		protected override void OnUpdate(float dt) { }
		private void SetLockedMaterial(CampaignPanelButtonBehaviour campaignPanelButton) { }
		private void LockButton(CampaignPanelButtonBehaviour campaignPanelButton) { }
		private void ButtonPressed(DefinitionID campaignId) { }
		private void LockedButtonPressed(DefinitionID campaignId) { }
		private void SetupLeagueBadgeRepresentation(LeagueButtonBehaviour leagueButton, bool leagueUnlocked) { }
	}
}
