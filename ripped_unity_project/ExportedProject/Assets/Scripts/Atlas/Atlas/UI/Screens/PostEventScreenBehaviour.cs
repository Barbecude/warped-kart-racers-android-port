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
	public class PostEventScreenBehaviour : AtlasUIScreenBehaviour
	{
		public class PostEventSettings
		{
			[SerializeField] private float _minAwardVisibleTime;
			[SerializeField] private float _XPFillSpeed;
			[SerializeField] private float _pauseBeforeFirstAward;
			[SerializeField] private float _pauseBeforeFollowingAwards;
			[SerializeField] private float _XPFillMultiplier;
			[SerializeField] private float _XPScaleStartSize;
			[SerializeField] private float _XPScaleTime;
			[SerializeField] private float _XPWaitTime;
			[SerializeField] private float _XPSlideTime;
			[SerializeField] private float _awardSlideInTime;
			[SerializeField] private Ease _awardSlideInEasing;
			[SerializeField] private float _awardSlideOutTime;
			[SerializeField] private Ease _awardSlideOutEasing;
			[SerializeField] private float _rankJumpAmount;
			[SerializeField] private float _rankJumpDuration;
			[SerializeField] private float _rankJumpScale;
			[SerializeField] private float _rankWaitBeforeTransition;
			[SerializeField] private float _skipSpeed;
			[SerializeField] private AtlasTweenAnimations.SpinZoomParams _spinZoomParams;
			[SerializeField] private int _awardAmount1;
			[SerializeField] private int _awardAmount2;
			[SerializeField] private int _awardAmount3;
			private float _currentSpeedMultiplier;
			public float MinAwardVisibleTime { get => default; }
			public float XPFillSpeed { get => default; }
			public float PauseBeforeFirstAward { get => default; }
			public float PauseBeforeFollowingAwards { get => default; }
			public float XPFillMultiplier { get => default; }
			public float XPSlideTime { get => default; }
			public float XPScaleTime { get => default; }
			public float XPWaitTime { get => default; }
			public float XPScaleStartSize { get => default; }
			public float AwardSlideInTime { get => default; }
			public Ease AwardSlideInEasing { get => default; }
			public float AwardSlideOutTime { get => default; }
			public Ease AwardSlideOutEasing { get => default; }
			public float RankJumpAmount { get => default; }
			public float RankJumpDuration { get => default; }
			public float RankJumpScale { get => default; }
			public float RankWaitBeforeTransition { get => default; }
			public float CurrentSpeedMultiplier { get => default; }
			public int awardAmount1 { get => default; }
			public int awardAmount2 { get => default; }
			public int awardAmount3 { get => default; }
			public AtlasTweenAnimations.SpinZoomParams SpinZoomParams { get => default; }
			public void SkipSet() { }
		}
		[SerializeField] private PostEventScreenBehaviour.PostEventSettings _postEventSettings;
		[SerializeField] private TMP_Text _awardDescription;
		[SerializeField] private GameObject _placementAwardContainer;
		[SerializeField] private TMP_Text _placementDescription;
		[SerializeField] private Image _placementAwardImage;
		[SerializeField] private GameObject _challengeAwardContainer;
		[SerializeField] private GameObject _starsAwardContainer;
		[SerializeField] private GameObject _dailyChallengeAwardContainer;
		[SerializeField] private GameObject _goldMedalAwardContainer;
		[SerializeField] private GameObject _silverMedalAwardContainer;
		[SerializeField] private GameObject _bronzeMedalAwardContainer;
		[SerializeField] private GameObject _noMedalAwardContainer;
		[SerializeField] private UIXPBehaviour _awardXPBehaviour;
		[SerializeField] private UIXPBehaviour _pointerXPBehaviour;
		[SerializeField] private GameObject _pointerXPParent;
		[SerializeField] private SlantFillBar _fillBar;
		[SerializeField] private UIRewardBehaviour _reward;
		[SerializeField] private UIAtlasButton _playAgainButton;
		[SerializeField] private CharacterRepresentationViewBehaviour _characterName;
		[SerializeField] private Animator _characterRankUpAnimator;
		[SerializeField] private Image _nextCharacterRankIcon;
		[SerializeField] private CanvasGroup _infoBoxCanvasGroup;
		[SerializeField] private RectTransform _infoBoxParent;
		[SerializeField] private RectTransform _infoTargetLeft;
		[SerializeField] private RectTransform _infoTargetCentre;
		[SerializeField] private RectTransform _infoTargetRight;
		[SerializeField] private CanvasGroup _xpCanvasGroup;
		[SerializeField] private RectTransform _xpParent;
		[SerializeField] private RectTransform _xpIconOnBar;
		[SerializeField] private UIAtlasButton _skipButton;
		[SerializeField] private DailyChallengesWidgetBehaviour _dailyChallengesWidgetBehaviour;
		public PostEventScreenBehaviour.PostEventSettings Settings { get => default; }
		public TMP_Text AwardDescription { get => default; }
		public GameObject PlacementAwardContainer { get => default; }
		public TMP_Text PlacementDescription { get => default; }
		public Image PlacementAwardImage { get => default; }
		public GameObject ChallengeAwardContainer { get => default; }
		public GameObject StarsAwardContainer { get => default; }
		public GameObject DailyChallengeAwardContainer { get => default; }
		public GameObject GoldMedalAwardContainer { get => default; }
		public GameObject SilverMedalAwardContainer { get => default; }
		public GameObject BronzeMedalAwardContainer { get => default; }
		public GameObject NoMedalAwardContainer { get => default; }
		public UIXPBehaviour AwardXPBehaviour { get => default; }
		public UIXPBehaviour PointerXPBehaviour { get => default; }
		public GameObject PointerXPParent { get => default; }
		public SlantFillBar FillBar { get => default; }
		public UIRewardBehaviour Reward { get => default; }
		public UIAtlasButton PlayAgainButton { get => default; }
		public CharacterRepresentationViewBehaviour CharacterName { get => default; }
		public Animator CharacterRankUpAnimator { get => default; }
		public Image NextCharacterRankIcon { get => default; }
		public CanvasGroup InfoBoxCanvasGroup { get => default; }
		public RectTransform InfoBoxParent { get => default; }
		public RectTransform InfoTargetLeft { get => default; }
		public RectTransform InfoTargetCentre { get => default; }
		public RectTransform InfoTargetRight { get => default; }
		public CanvasGroup XpCanvasGroup { get => default; }
		public RectTransform XpParent { get => default; }
		public RectTransform XpIconOnBar { get => default; }
		public UIAtlasButton SkipButton { get => default; }
		public DailyChallengesWidgetBehaviour DailyChallengesWidgetBehaviour { get => default; }
	}
}
