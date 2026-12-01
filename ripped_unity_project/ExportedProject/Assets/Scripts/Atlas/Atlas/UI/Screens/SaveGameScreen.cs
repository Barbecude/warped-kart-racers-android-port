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
	public class SaveGameScreen : AtlasScreen<SaveGameScreenBehaviour, SaveGameScreen.TransitionData>
	{
		public delegate void SoftReboot();
		public class TransitionData : UIScreenParameters
		{
			public SaveGameScreen.SoftReboot SoftReboot;
		}
		private SaveManager _saveManager;
		private AtlasDefinitions _atlasDefinitions;
		private CoroutineRunner _coroutineRunner;
		private Coroutine _coroutine;
		private ServicesManager _servicesManager;
		private LeagueManager _leagueManager;
		private GameObject _selectedObject;
		protected override void OnBeforeEnter() { }
		protected override void OnBeforeExit() { }
		protected override bool CanProgressToNextScreen() { return default; }
		private uint NumValidSlots() { return default; }
		private void SetSlotData(uint slot) { }
		private void RefreshSlots() { }
		private void OnControllerDeletePressed() { }
		private int FindCurrentlySelectedSaveSlotIndex() { return default; }
		private int GetUnlockedLoadoutAmount(ReadOnlyCollection<IDefinition> definitions, SaveData saveData) { return default; }
		private void OnDeleteButtonPressed(uint slot) { }
		private void ConfirmDeleteUnusedPrompt(uint slot) { }
		private void ConfirmDeleteCurrentPrompt(uint slot) { }
		private void ConfirmDeleteLastPrompt(uint slot) { }
		private IEnumerator DeleteUnusedSlot(uint slot) { return default; }
		private IEnumerator DeleteLastSlot(uint slot) { return default; }
		private IEnumerator DeleteCurrentSlot(uint slot) { return default; }
		private void OnUnUsedSlotSelected(uint slot) { }
		private void OnUsedSlotSelected(uint slot) { }
		private IEnumerator OnLoadSlotSelected(uint slot) { return default; }
		private IEnumerator OnStartNewSlotSelected(uint slot) { return default; }
		private IEnumerator EndTask(uint slot) { return default; }
		private bool IsBlockingSaveTaskPending() { return default; }
		private bool CanStartNewTask() { return default; }
		private void OnLanguageChanged(string IETFLanguageTag) { }
	}
}
