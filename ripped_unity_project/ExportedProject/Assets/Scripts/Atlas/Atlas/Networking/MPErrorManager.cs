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

namespace Atlas.Networking
{
	public class MPErrorManager
	{
		private Network _network;
		private ServicesManager _services;
		private MessageBoxManager _messageBoxManager;
		private ContextManager _contextManager;
		private LocalisationManager _localisationManager;
		private AtlasAnalyticsManager _analyticsManager;
		private bool _sessionHasErrored;
		private bool _isAwaitingExitContextChange;
		private bool _waitForCurrentContextChange;
		private string _reasonCode;
		private int _code;
		private string _titleLocKey;
		private string _bodyLocKey;
		public void Init(Network network, ServicesManager services, MessageBoxManager messageBoxManager, ContextManager contextManager, LocalisationManager localisationManager, AtlasAnalyticsManager analyticsManager) { }
		public void DeInit() { }
		public void Update() { }
		private void OnSessionCreated(NetworkSession session) { }
		private void OnSessionDestroyed(NetworkSession session) { }
		private void OnDisconnected(DisconnectCause reasonCode) { }
		public void ShowErrorMessage(string reasonCode, int code, string titleLocKey, string messageLocKey) { }
		public void ReturnToModeSelectAndShowFatalErrorMessage(string reasonCode, int code, string titleLocKey, string bodyLocKey) { }
		public void ReturnToModeSelectAndShowFatalErrorMessage(string reasonCode, int code) { }
		public void ResetErroredState() { }
		private void ShowErrorMessageBox(string reasonCode, int code, string titleLocKey, string messageLocKey) { }
	}
}
