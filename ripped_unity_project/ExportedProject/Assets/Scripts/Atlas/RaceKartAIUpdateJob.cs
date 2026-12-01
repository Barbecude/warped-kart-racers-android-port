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

namespace Atlas.Gameplay.Kart
{
	[Serializable]
	public struct RaceKartAIUpdateJob : IJob
	{
		public const float TrackVerticalDifferenceFactor = 6f;
		public RaceKartAIUpdateJobBurstParams Input;
		public float KartSpeed;
		public float4 KartPos;
		public float4 KartVelocity;
		public float4 KartRigidBodyRight;
		public float4 KartRigidBodyForward;
		public bool KartIsDrifting;
		public bool IsPlayer;
		public bool HasFinished;
		public float DeltaTime;
		public bool HopBoostAvailable;
		public bool WheelTouchGround;
		public bool Gliding;
		public float HopBoostProbability;
		public float StopDriftToHopBoostProbability;
		public float NumActiveUseables;
		public float LookAheadSpeedModifier;
		public float LookAheadFixedDistance;
		public float SteerThresholdMin;
		public float SteerThresholdMax;
		public bool IsLogicFreeze;
		public float SteerDelta;
		public float DriftThreshold;
		public float SteerMinToDrift;
		public float DriftMinSpeed;
		public float LngSpeed;
		public float DriftspeedMinModifer;
		public float DriftProbability;
		public float DriftStartSign;
		public float DriftSteerMax;
		public float DriftSteerNeutral;
		public float DriftSteerMin;
		public float DriftMaxSteerThreshold;
		public float ExitDriftOutTime;
		public float ExitDriftCosAngleThreshold;
		public float RateOfChangeCrossSection;
		public float CrossSectionChangeSign;
		public int HopRoll;
		public int GiveUpDriftToHopBoostRoll;
		public bool IsKartHopInvuln;
		public int DriftRoll;
		public bool CanUseUsable;
		public UsableType UsableTypeHolding;
		public int NumOtherKarts;
		public bool CheckStuckAI;
		public float StuckAISpeedThreshold;
		public float StuckAITimeToRespawn;
		public float RerouteTimeThreshold;
		public float ReroutePointThresholdSqDist;
		public NativeArray<int> UsableAvoidRolls;
		public NativeArray<float4> ActiveUsablePositions;
		public NativeArray<float4> ActiveUsableVelocities;
		public NativeArray<float4> OtherKartsPositions;
		public int TurdUsableIndexStart;
		public RaceSplineBurstData RaceSplineData;
		public KartAIUsablesParametersBurst KartAIUsablesParameters;
		public Random Rand;
		public NativeArray<RaceKartAIUpdateJobBurstParams> Result;
		public void Execute() { }
		private void TryHopBoost(float probability, ref RaceKartAIUpdateJobBurstParams output) { }
		private bool PassRoll(int roll, float chance) { return default; }
		private void ApplyHoppingUsables(KartAIUsablesParametersBurst usableParams, ref RaceKartAIUpdateJobBurstParams output) { }
		private void ApplySteering(int upperIndexPoly, int racePolylineIndex, float distToUpper, ref RaceKartAIUpdateJobBurstParams output) { }
		private bool IsDriftingStateRequirementsMet(float steerMinToDrift, float driftMinSpeed, float steer, float lngSpeed, float driftspeedMinModifer) { return default; }
		private void UpdateUseUsable(KartAIUsablesParametersBurst usableParams, ref RaceKartAIUpdateJobBurstParams output) { }
		private void CheckReroute(float dt, ref RaceKartAIUpdateJobBurstParams output) { }
		private void CheckForStuckAI(float dt, ref RaceKartAIUpdateJobBurstParams output) { }
	}
}
