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

namespace Atlas.Definitions
{
	public abstract class UsableDefinition : Definition
	{
		public enum UseType
		{
			ThrowForwards = 0,
			ThrowForward = 0,
			ThrowBackwards = 1,
			ThrowBackward = 1,
			Activate = 2,
			Propane = 3,
			TimeCheater = 4,
		}
		[Serializable]
		public struct GeneralUsableData
		{
			[SerializeField] private int _numberOfUses;
			[SerializeField] private float _lifeTime;
			[SerializeField] private int _equippingTime;
			[SerializeField] private int _activatingTime;
			[SerializeField] private int _reequipTime;
			[SerializeField] private string _onHitSplatId;
			[SerializeField] private string _inHandVisualsID;
			[SerializeField] private bool _keepInHandTransformValuesOnUse;
			[SerializeField] private bool _ignoreItemPickupAnimOnReequip;
			[SerializeField] private int _pickupTotalLimit;
			[SerializeField] private float _pickupCooldown;
			public int NumberOfUses { get => default; }
			public float LifeTime { get => default; }
			public int EquippingTime { get => default; }
			public int ActivatingTime { get => default; }
			public int ReequipTime { get => default; }
			public string OnHitSplatId { get => default; }
			public string InHandVisualsID { get => default; }
			public bool KeepInHandTransformValuesOnUse { get => default; }
			public int TotalPickupLimit { get => default; }
			public float PickupCooldown { get => default; }
			public bool IgnoreItemPickupAnimOnReequip { get => default; }
			public static UsableDefinition.GeneralUsableData CreateDefault() { return default; }
		}
		[Serializable]
		public struct DespawnVFXData
		{
			[SerializeField] private float _onDeSpawnVFXTimer;
			[SerializeField] private float _deSpawnVFXPosInterpolation;
			[SerializeField] private float _deSpawnVFXVelFactorKart;
			[SerializeField] private float _deSpawnVFXVelFactorUsable;
			[SerializeField] private float _stopTime;
			public float OnDeSpawnVFXTimer { get => default; }
			public float DespawnVFXLinearPositionInterpolant { get => default; }
			public float DespawnVFXVelFactorKart { get => default; }
			public float DespawnVFXVelFactorUsable { get => default; }
			public float StopTime { get => default; }
			public static UsableDefinition.DespawnVFXData CreateDefault() { return default; }
		}
		[SerializeField] private UsableDefinition.GeneralUsableData _generalData;
		[SerializeField] private Stat _hitOpponentWithStat;
		[SerializeField] private Stat _wasHitByStat;
		[SerializeField] private Stat _usedStat;
		public UsableDefinition.GeneralUsableData GeneralData { get => default; }
		public Stat HitOpponentWithStat { get => default; }
		public Stat WasHitByStat { get => default; }
		public Stat UsedStat { get => default; }
		public abstract UsableType UsableType { get; }
		public DefinitionID ID => DefinitionID;
		public abstract UsableDefinition.UseType PrimaryUseType();
	}
}
