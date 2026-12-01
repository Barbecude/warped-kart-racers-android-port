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
	public class MapDefinition : ContentDefinition
	{
		[SerializeField] private DefinitionID _proxyOfMapID;
		[SerializeField] private int _freePlayOrder;
		[SerializeField] private bool _playerFacing;
		[SerializeField] private List<SceneInfo> _sceneInfoList;
		[SerializeField] private AssetManagerSpriteRef _largeMapSpriteRef;
		[SerializeField] private AssetManagerAtlasedSpriteRef _smallMapSpriteRef;
		[SerializeField] private AssetManagerAtlasedSpriteRef _smallMinimapSpriteRef;
		[SerializeField] private AssetManagerSpriteRef _largeMinimapSpriteRef;
		[SerializeField] private DefinitionRef<GameContextDefinition> _gameContextDefinitionDefinitionRef;
		[SerializeField] private string _musicEvent;
		[SerializeField] private bool _musicUseAlternativeIntro;
		[SerializeField] private bool _preferred;
		public DefinitionID ProxyOfMapID { get => default; }
		public int FreePlayOrder { get => default; }
		public bool PlayerFacing { get => default; }
		public List<SceneInfo> SceneInfoList { get => default; }
		public AssetManagerSpriteRef LargeMapSpriteRef { get => default; }
		public AssetManagerAtlasedSpriteRef SmallMapSpriteRef { get => default; }
		public AssetManagerAtlasedSpriteRef SmallMinimapSpriteRef { get => default; }
		public AssetManagerSpriteRef LargeMinimapSpriteRef { get => default; }
		public DefinitionRef<GameContextDefinition> GameContextDefinitionDefinitionRef { get => default; }
		public string MusicEvent { get => default; }
		public bool MusicUseAlternativeIntro { get => default; }
		public bool Preferred { get => default; }
	}
}
