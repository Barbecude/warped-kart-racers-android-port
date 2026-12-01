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
	public class AtlasScreen<TScreenBehaviour, TScreenParameters> : UIScreen<TScreenBehaviour, TScreenParameters, AtlasSharedScreenParams>
	{
		private GameObject _initiallySelectedGameObject;
		private InputFamily _currentFamily;
		public override void OnInputFamilyChanged(InputFamily family, InputGlyphMapping[] glyphMappings) { }
		protected IEnumerator ShowFullScreenTransition() { return default; }
		protected IEnumerator HideFullScreenTransition() { return default; }
		protected void ReLayoutLayoutAndContentSizeFitters(RectTransform rectTransform) { }
		protected void ReLayoutLayoutAndContentSizeFitters(Transform trans) { }
		protected void ReadyToHideLoadingScreenAfterInit() { }
		protected void SetScreenHandlePartyInvite(bool handlePartyInvite) { }
		protected void SelectGameObjectIfGamepad(GameObject gameObject) { }
		protected void SelectComponentIfGamepad(Component component) { }
		protected void SelectGameObject(GameObject gameObject) { }
		protected void SelectComponent(Component component) { }
		protected void ClearSelected() { }
		protected void ClearSelectedIfGamepad() { }
		protected bool HasCurrentSelected() { return default; }
		protected GameObject GetCurrentlySelectedObject() { return default; }
		protected bool IsCurrentSelectedGameObject(GameObject gameObject) { return default; }
		protected virtual bool CanProgressToNextScreen() { return default; }
		private bool HasGamepadOrKeyboardAttached() { return default; }
	}
}
