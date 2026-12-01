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

namespace Atlas.UI
{
	public abstract class ModalManager<TUIScreen, TModalScreenViewBehaviour>
	{
		private bool _inited;
		protected AtlasSharedScreenParams _sharedScreenParams;
		protected TUIScreen _screen;
		protected string _screenID;
		protected AtlasScreenLayer _atlasScreenLayer;
		protected List<ModalData> _dataList;
		protected ModalData _currentShowing;
		public bool IsInited { get => default; }
		public TUIScreen Screen { get => default; set { } }
		public TModalScreenViewBehaviour ModalScreenViewBehaviour { get => default; }
		public bool HasScreen { get => default; }
		public virtual void Init(AtlasSharedScreenParams sharedScreenParams, string screenID, AtlasScreenLayer atlasScreenLayer) { }
		public void DeInit() { }
		protected void ShowScreen(UIScreenParameters transitionData) { }
		public void Update(float dt) { }
		public virtual bool CanShowModal() { return default; }
		public void HideCurrentModal() { }
		public void QueueModal(ModalData modalData) { }
		public bool QueueModalIfNotAlready(ModalData modalData) { return default; }
		private bool TryGetHighestPriortyDataIndex(out int outDataIndex) { outDataIndex = default; return default; }
		public bool IsModalQueuedOrShowing() { return default; }
		public bool IsModalQueuedOrShowing(string id) { return default; }
		public bool IsModalShowing() { return default; }
		public void DismissAndRemoveQueued(string ID) { }
		public void RemoveAllQueuedAndShowing(bool callDismiss) { }
		public void ClearQueuedMessages() { }
		protected virtual void OnModalHidden(ModalData modalData) { }
		private void ShowModal(ModalData modalData) { }
		private void HideScreen() { }
		protected void DebugLog(string log) { }
		protected abstract void ShowScreenBase();
	}
}
