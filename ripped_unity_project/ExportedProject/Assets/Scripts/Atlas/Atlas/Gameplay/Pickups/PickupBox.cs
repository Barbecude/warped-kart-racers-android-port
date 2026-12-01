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

namespace Atlas.Gameplay.Pickups
{
	public class PickupBox : ICollidableOwner
	{
		protected PickupBoxBehaviour _pickupBoxBehaviour;
		private PickupSpotBehaviour _pickupSpotBehaviour;
		private PickupBoxDefinition _pickupBoxDefinition;
		private PickupTableDefinition _playerPickupTableDefinition;
		private PickupTableDefinition _aiPickupTableDefinition;
		private HashSet<UsableType> _usableTypes;
		private float _respawnTimer;
		private bool _despawning;
		private bool _spawning;
		private bool _isIndividual;
		private int _battleMapAreaIndex;
		private Action<PickupBox, KartComposite> OnBoxHit;
		public PickupBoxBehaviour PickupBoxBehaviour { get => default; }
		public PickupSpotBehaviour PickupSpotBehaviour { get => default; }
		public PickupTableDefinition PlayerPickupTableDefinition { get => default; }
		public PickupTableDefinition AiPickupTableDefinition { get => default; }
		public float RespawnTimer { get => default; }
		public bool IsBoxAvailable { get => default; }
		public bool IsActive => IsBoxAvailable;
		public Transform transform => _pickupBoxBehaviour != null ? _pickupBoxBehaviour.transform : null;
		public HashSet<UsableType> UsableTypes { get => default; }
		public PickupBoxDefinition PickupBoxDefinition { get => default; }
		public int BattleMapAreaIndex { get => default; }
		public void Init(in PickupBoxBehaviour pickupBoxBehaviour, in PickupBoxDefinition pickupBoxDefinition, in PickupSpotBehaviour pickupSpotBehaviour, AtlasDefinitions definitions, int battleMapAreaIndex) { }
		public void DeInit() { }
		public void SpawnBox() { }
		public void DeSpawnBox() { }
		public void UpdateDeSpawnBox() { }
		public void DestroyBox() { }
		public void CountDownRespawnTimer(float deltaTime) { }
		public void ResetRespawnTimer() { }
		public void OnTriggerEnter(Collider collider) { }
		public void OnCollisionEnter(Collision collision) { }
		public void OnCollisionStay(Collision collision) { }
		public void OnCollisionExit(Collision collision) { }
		public void OnTriggerStay(Collider collider) { }
		public void OnTriggerExit(Collider collider) { }
	}
}
