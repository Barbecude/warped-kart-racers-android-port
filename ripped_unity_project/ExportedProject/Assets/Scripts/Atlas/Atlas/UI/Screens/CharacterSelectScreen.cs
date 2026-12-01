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
	public class CharacterSelectScreen : AtlasScreen<CharacterSelectScreenBehaviour, CharacterSelectScreen.TransitionData>
	{
		public delegate void ButtonSelected();
		public delegate void CharacterSelected(FrontEndContextLoadoutState.LoadoutType loadoutType, DefinitionID definitionID);
		public class TransitionData : UIScreenParameters
		{
			public CharacterSelectScreen.ButtonSelected ContinueSelected;
			public CharacterSelectScreen.CharacterSelected CharacterSelected;
			public CharacterSelectScreen.ButtonSelected CharacterInfoSelected;
			public IPDefinition RestrictedIPDefinition;
		}
		private static readonly DefinitionID FTUEStage_6_CharacterSelect_1_ID;
		private static readonly DefinitionID FTUEStage_12_CharacterSelect_2_ID;
		private AssetManager _assetManager;
		private UnlockManager _unlockManager;
		private AtlasDefinitions _atlasDefinitions;
		private SeasonsManager _seasonsManager;
		private AssetManagerHandle _prefabHandle;
		private GameObject _gridIconPrefab;
		private List<CharacterDefinition> _characterDefinitions;
		private Random _rand;
		private CharacterDefinition _lastSelectedOwnerCharacterDefinition;
		private CharacterDefinition _lastSpokenOwnerCharacterDefinition;
		private CharacterRepresentationViewBehaviour _lastSelectedViewBehaviour;
		private GameObject _lastSelectedGameObject;
		private GameObject _lastCenteredGameObject;
		private Dictionary<DefinitionID, List<CharacterMetagameData>> _skinMetagameDatas;
		private Dictionary<TabController.TabPanel, List<CharacterRepresentationViewBehaviour>> _orderedCharReps;
		private DefinitionID _charDefIDOnEntry;
		private IPTabData _currentIPTabData;
		private FrontEndScene _frontEndScene;
		private Dictionary<UIAtlasButton, int> _queuedTabAnims;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		protected override bool RequiresBeforeEnterCoroutine() { return default; }
		protected override IEnumerator OnBeforeEnterCoroutine() { return default; }
		protected override void OnUpdate(float dt) { }
		private void PlayCurrentTabAnimations() { }
		private IEnumerator SetupData() { return default; }
		private bool ContinuePressed() { return default; }
		protected override void OnAfterExit() { }
		private void CharacterButtonPressed(CharacterDefinition ownerCharacterDefinition, GameObject buttonObject, CharacterRepresentationViewBehaviour characterRepresentationViewBehaviour) { }
		private void SetSkin() { }
		private void KartPartLoaded(DefinitionID definitionId, GameObject loadedPrefab, KartPart part, KartComposite kart) { }
		private void PlayCharacterVO(DefinitionID characterID) { }
		private void SetVisualsForCanProgress(bool canProgress) { }
		private void SkinButtonPressed(bool up) { }
		private void SetSelected(UIAtlasButton button, bool forcePress) { }
		private void OnTabChanged(TabController.TabPanel previousTab, TabController.TabPanel newTab) { }
		protected override bool CanProgressToNextScreen() { return default; }
	}
}
