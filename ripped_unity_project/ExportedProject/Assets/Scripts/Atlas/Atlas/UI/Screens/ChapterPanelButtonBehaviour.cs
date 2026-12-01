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
	public class ChapterPanelButtonBehaviour : MonoBehaviour
	{
		[SerializeField] private UIAtlasButton _button;
		[SerializeField] private UIIrregularElement _backgroundImage;
		[SerializeField] private UIIrregularElement _highlightImage;
		[SerializeField] private Image _overlayImage;
		[SerializeField] private Image _ipImage;
		[SerializeField] private UIFlagsBehaviour _flagsBehaviour;
		[SerializeField] private GameObject _completedGameObjectRoot;
		[SerializeField] private UISlantElement _challengePanel;
		[SerializeField] private Color _completeColor;
		[SerializeField] private GameObject _comingSoonGameObject;
		[SerializeField] private List<MaskableGraphic> _graphicsToTransitionToColour;
		[SerializeField] private Material _lockedUIMaterial;
		private Material _lockedMaterialInstance;
		public UIAtlasButton Button { get => default; }
		public UIIrregularElement BackgroundImage { get => default; }
		public UIIrregularElement HighlightImage { get => default; }
		public Image OverlayImage { get => default; }
		public Image IpImage { get => default; }
		public UIFlagsBehaviour FlagsBehaviour { get => default; }
		public GameObject CompletedGameObjectRoot { get => default; }
		public GameObject ComingSoonGameObject { get => default; }
		public List<MaskableGraphic> GraphicsToTransitionToColour { get => default; }
		public void Set(int challengeCompletedCount, int totalChallengeCount, Sprite backgroundSprite, Sprite overlaySprite, Sprite ipImage, bool unlocked, bool unseen) { }
		public void TransitionToFromGreyscale(float greyscaleAmount, float duration) { }
		public void TransitionToColour(float duration) { }
		public void TransitionToGreyscale(float duration) { }
	}
}
