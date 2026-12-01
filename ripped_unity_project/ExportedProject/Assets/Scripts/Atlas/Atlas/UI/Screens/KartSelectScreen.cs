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
	public class KartSelectScreen : AtlasScreen<KartSelectBehaviour, KartSelectScreen.TransitionData>
	{
		public enum TabOrder
		{
			Kart = 0,
			Wheels = 1,
			Glider = 2,
			Antenna = 3,
			Boost = 4,
		}
		public delegate void ContinueSelected();
		public delegate void LoadoutTypeSelected(FrontEndContextLoadoutState.LoadoutType loadoutType, DefinitionID definitionID);
		public class TransitionData : UIScreenParameters
		{
			public KartSelectScreen.ContinueSelected ContinueSelected;
			public KartSelectScreen.LoadoutTypeSelected LoadoutTypeSelected;
		}
		private static readonly DefinitionID FTUEStage_7_KartSelect_ID;
		private static readonly DefinitionID NoAntennaDefinitionID;
		private static readonly DefinitionID NoBoostDefinitionID;
		private CoroutineRunner _coroutineRunner;
		private AssetManager _assetManager;
		private AtlasDefinitions _atlasDefinitions;
		private SeasonsManager _seasonsManager;
		private GameDefinitions _definitions;
		private AssetManagerHandle _prefabHandle;
		private GameObject _gridIconPrefab;
		private List<LoadoutMetagameData> _loadoutMetagameDatas;
		private FrontEndScene _frontEndScene;
		private bool _hasDoneInitialPose;
		private Dictionary<DefinitionID, WheelsMetagameData> _wheelMetagameData;
		private LoadoutRepresentationViewBehaviour _stockWheelRep;
		private KartLoadout _kartLoadout;
		private KartTabData _currentKartTabData;
		private KartSelectScreen.TabOrder _startTab;
		private Dictionary<UIAtlasButton, int> _queuedTabAnims;
		protected override void OnBeforeEnter() { }
		protected override void OnUpdate(float dt) { }
		protected override bool RequiresBeforeEnterCoroutine() { return default; }
		protected override IEnumerator OnBeforeEnterCoroutine() { return default; }
		protected override void OnStartEnter() { }
		protected override void OnAfterEnter() { }
		private void OnTabChanged(TabController.TabPanel previousTab, TabController.TabPanel newTab) { }
		private void PlayCurrentTabAnimations() { }
		private IEnumerator SetupData() { return default; }
		private void SetVisualsForCanProgress(bool canProgress) { }
		private bool ContinuePressed() { return default; }
		private void GridButtonPressed(LoadoutRepresentationViewBehaviour loadoutRepresentationViewBehaviour, FrontEndContextLoadoutState.LoadoutType loadoutType, bool changeNamePanel) { }
		private void SetSelected(UIAtlasButton button, bool setSelectedGamePadComponent) { }
		private void SetNumPages(TabController.TabPanel kartSelectTabSetup, int numItems) { }
		private void SetLastSelectedLoadout(KartSelectScreen.TabOrder tab, LoadoutRepresentationViewBehaviour loadoutRepresentationViewBehaviour) { }
		protected override void OnBeforeDestroyed() { }
		protected override void OnAfterExit() { }
		protected override bool CanProgressToNextScreen() { return default; }
		private KartTabData GetKartTabData(KartSelectScreen.TabOrder tab) { return default; }
		private void SetLastSelectedLoadoutRepViewBehaviour(KartSelectScreen.TabOrder tab, LoadoutRepresentationViewBehaviour loadoutRepViewBehaviour) { }
	}
}
