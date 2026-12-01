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
	public abstract class BaseLayerFTUEDefinition : Definition
	{
		[Serializable]
		public struct Section
		{
			public StringID SectionID;
			public StringID StartTrigger;
			public StringID EndTrigger;
			public bool InfiniteRetries;
			public int NumberOfRetries;
			public BaseLayerFTUEDefinition.Reaction OnFail;
			public StringID RespawnLocatorID;
			public List<StringID> AIRespawnLocatorIDs;
		}
		[Serializable]
		public struct TriggerPointReaction
		{
			public StringID TriggerPointID;
			public BaseLayerFTUEDefinition.Reaction Reaction;
		}
		[Serializable]
		public struct Reaction
		{
			public StringID SectionID;
			public float PauseOnEnter;
			[SerializeField] private List<BaseLayerFTUEDefinition.ToolTipTimeData> _toolTipSequence;
			[SerializeField] private List<BaseLayerFTUEDefinition.SequenceData> _timelineSequenceChain;
			public bool StartTrackingChallengeProgress;
			public List<HUDElement> HudElementsToEnable;
			public List<BaseLayerFTUEDefinition.SequenceData> TimeLineSequenceChain { get => default; }
			public List<BaseLayerFTUEDefinition.ToolTipTimeData> ToolTipSequence { get => default; }
		}
		[Serializable]
		public struct SequenceData
		{
			public FTUESequence Sequence;
			public bool DisableInputs;
			public float Time;
		}
		[Serializable]
		public struct ToolTipTimeData
		{
			public List<BaseLayerFTUEDefinition.ControllerFamilyLocKeyPair> LocalisationKeys;
			public ToolTipManager.ToolTipData ToolTipData;
			public float Time;
		}
		[Serializable]
		public struct ControllerFamilyLocKeyPair
		{
			public InputFamily ControllerFamily;
			public string LocKey;
		}
		[SerializeField] private bool _startWithChallengesActive;
		[SerializeField] private List<HUDElement> _hudElementsToDisableOnStartUp;
		[SerializeField] private List<BaseLayerFTUEDefinition.TriggerPointReaction> _triggerPointReactions;
		[SerializeField] private StringID _backOverStartLineRespawnLocatorID;
		public abstract BaseLayerFTUEType BaseLayerFtueType { get; }
		public abstract List<ToolTipManager.ToolTipData> ToolTipDatas { get; }
		public bool StartWithChallengesActive { get => default; }
		public List<HUDElement> HudElementsToDisableOnStartUp { get => default; }
		public List<BaseLayerFTUEDefinition.TriggerPointReaction> TriggerReactions { get => default; }
		public StringID BackOverStartLineRespawnLocatorID { get => default; }
		protected void AddTriggerPointReactionToolTipTimeDatas(List<ToolTipManager.ToolTipData> toolTipDatas) { }
	}
}
