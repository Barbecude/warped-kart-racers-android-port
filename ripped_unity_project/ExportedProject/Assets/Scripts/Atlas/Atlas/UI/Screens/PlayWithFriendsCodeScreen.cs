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
	public class PlayWithFriendsCodeScreen : AtlasScreen<PlayWithFriendsCodeBehaviour, PlayWithFriendsCodeScreen.TransitionData>
	{
		public delegate void OptionSelected();
		public delegate void JoinRoomSelected(string roomCode);
		public class TransitionData : UIScreenParameters
		{
			public PlayWithFriendsCodeScreen.JoinRoomSelected JoinRoomSelected;
			public UnityEvent JoiningGroupFailed;
			public string RoomCode;
		}
		private const float StartHideCursorTime = 1f;
		private Keyboard _keyboard;
		private int _nextDigitIndex;
		private float _cursorFlashTimer;
		private string _inputtedCode;
		private bool _codeLockedAndExiting;
		private int _lastDigitButtonPressed;
		protected override void OnBeforeEnter() { }
		protected override void OnAfterEnter() { }
		protected override void OnBeforeExit() { }
		protected override void OnAfterExit() { }
		private bool IsPlatformThatNeedsPhysicalKeyboard() { return default; }
		protected override void OnUpdate(float dt) { }
		private void UpdateNextButton(bool codeValid) { }
		private void UpdateKeyboard(Keyboard keyboard) { }
		private void OnKeyReceived(char c) { }
		private void AddNewDigit(char value) { }
		private void RemoveLastDigit() { }
		private void RemoveAllDigits() { }
		private bool TryCode(string code, bool ignoreInvalid) { return default; }
		private bool IsDigit(char c) { return default; }
		private bool IsCodeFormatValid(string code) { return default; }
		private void OnDigitsButtonPressed() { }
		private void ShowVirtualKeyboardIfAvailable() { }
		private void HideVirtualKeyboardIfAvailable() { }
		private bool IsVirtualKeyboardActive() { return default; }
		private void UpdateVirtualKeyboard() { }
		private bool OnNextButtonPressed() { return default; }
		private void JoinGroupFailed() { }
		private void TryPaste() { }
		private void OnNumPadDigitPressed(int digit) { }
		private void OnNumPadPastePressed() { }
		private void OnNumPadBackSpacePressed() { }
		private void SetNumPadButtonsEnabled(bool enabled) { }
		private void SetButtonEnabled(UIAtlasButton button, bool enabled) { }
		private void UpdateNumPadState() { }
		private bool AreAllDigitsFilled() { return default; }
		private bool AreNoDigitsFilled() { return default; }
		private void OnPartyInvite(string lobbyCode) { }
	}
}
