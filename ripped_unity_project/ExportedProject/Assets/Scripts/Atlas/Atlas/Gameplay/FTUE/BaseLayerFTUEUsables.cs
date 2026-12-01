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

namespace Atlas.Gameplay.FTUE
{
	public class BaseLayerFTUEUsables : BaseLayerFTUEManager
	{
		public enum Section
		{
			None = 0,
			PickupUsable = 1,
			UseUsable = 2,
			HitPlayer = 3,
		}
		private UsableManager _usableManager;
		private HitVolumeBehaviour _enterStartPickupUsables;
		private HitVolumeBehaviour _enterEndPickupUsables;
		private HitVolumeBehaviour _enterEndUseUsableSection;
		private HitVolumeBehaviour _enterEndHitPlayerSection;
		private HitVolumeBehaviour _pickupUsableSequenceHitVolume;
		private BaseLayerFTUEUsables.Section _state;
		public FTUEUsablesDefinition FtueUsablesDefinition { get => default; }
		public override void Init(BaseLayerFTUEDefinition baseLayerFtueDefinition, GameContextBase gameContextBase, GameContextBaseInProgressState inProgressState, GameContextBaseOutroState outroState, MapBehaviour mapBehaviour) { }
		public override void DeInit() { }
		public override void OnEnterInProgressScreen(GameInProgressScreen gameInProgressScreen) { }
		private void OnEnterPickupUsableStartTrigger(Collider collider, HitVolumeBehaviour triggerVolume) { }
		private void OnEnterPickupUsableEndTrigger(Collider collider, HitVolumeBehaviour triggerVolume) { }
		private void OnFailPickupUsable() { }
		private void OnEnterUseUsableEndTrigger(Collider collider, HitVolumeBehaviour triggerVolume) { }
		private void OnFailedUseUsableSection() { }
		private void OnEnterHitPlayerEndTrigger(Collider collider, HitVolumeBehaviour triggerVolume) { }
		private void OnFailedHitPlayerSection() { }
		private void OnPickup(GameContextPlayer player, UsableDefinition usable, int usesRemaining) { }
		private void CompletePickupCondition() { }
		private void StartUseUsableSection() { }
		private void OnUse(GameContextPlayer player, UsableDefinition usable, int usesremaining) { }
		private void CompleteUseUsableCondition() { }
		private void StartHitPlayerSection() { }
		private void OnHit(GameContextPlayer hitplayer, GameContextPlayer throwingplayer, UsableDefinition usable) { }
		private void CompleteHitPlayerCondition() { }
	}
}
