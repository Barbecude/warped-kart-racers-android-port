using System;
using System.IO;
using System.Text.RegularExpressions;
using Unity.Profiling;
using UnityEngine;

namespace Core.Services
{
	public class ServicesManager
	{
		private const float PartyInviteInvalidateTime = 300f;
		private const string _partyCodeQueryName = "partycode";
		private const string _partyCodeLocalPath = "/games/warped-kart-racers/";

		public const int SaveStorageSize = 409600;
		public const int SaveCount = 3;
		public const string AssociatedDomain = "electricsquare.com";

		private bool _wasLateUpdated;
		private string _photonAppVersion;
		private string _lastReceivedPartyCode;
		private float _timeSinceReceivedPartyCode;

		private static Action<string, uint, IntPtr, uint, bool> OnMatchDataReceived;

		public readonly TimeSpan DefaultMatchmakingCountdownTimeout = TimeSpan.FromSeconds(30);

		public Action<Client> OnClientCreated;
		public Action<string> OnPartyInvite;

		private static readonly ProfilerMarker _earlyUpdateProfilerMarker = new ProfilerMarker("ServicesManager.EarlyUpdate()");
		private static readonly ProfilerMarker _updateProfilerMarker = new ProfilerMarker("ServicesManager.Update()");
		private static readonly ProfilerMarker _lateUpdateProfilerMarker = new ProfilerMarker("ServicesManager.LateUpdate()");

		public Client Client { get; private set; }

		public string AppVersion => _photonAppVersion;

		public string LastReceivedPartyCode => _lastReceivedPartyCode;

		public ServicesManager()
		{
			DefaultMatchmakingCountdownTimeout = TimeSpan.FromSeconds(20);
			OnClientCreated = delegate { };
			OnPartyInvite = delegate { };
		}

		public void Init(string photonAppVersion)
		{
			_photonAppVersion = photonAppVersion ?? string.Empty;

			// Android Offline Mode: local storage directory for the 3 save slots (400 KB each)
			string saveDir = Path.Combine(UnityEngine.Application.persistentDataPath, "OfflineSaves");
			Directory.CreateDirectory(saveDir);

			Client = Client.Create();

			string iCloudContainer = _photonAppVersion.Contains("testflight")
				? "iCloud.com.electricsquare.atlas-testflight-save"
				: "iCloud.com.electricsquare.atlas-save";

			Client.Config config = new Client.Config
			{
				GuestName = GetGuestName(),
				iCloudContainer = iCloudContainer,
				SaveCount = SaveCount,
				SaveStorageSize = SaveStorageSize,
				MaxAsyncRequests = 10,
				Timeout = TimeSpan.FromSeconds(10),
				PhotonLogLevel = GetPhotonLogLevel(),
				PhotonAppId = "e80669df-8700-49f6-a63d-7a6310d34e00",
				PhotonAppVersion = _photonAppVersion,
				PhotonRegion = PhotonRegion.Best,
				PhotonMatchTTL = TimeSpan.FromSeconds(30),
				PhotonGroupTTL = TimeSpan.FromSeconds(30),
				PhotonMatchmakingTimeout = TimeSpan.FromSeconds(30),
				PhotonMatchmakingMatchStartTimeout = DefaultMatchmakingCountdownTimeout,
				PhotonTimeResyncInterval = TimeSpan.FromSeconds(30),
				PhotonDisconnectTimeout = TimeSpan.FromSeconds(10),
				PhotonIncomingUnreliableCommandLimit = 10,
				PhotonOutgoingCommandLimit = 10,
				PhotonQuickResentAttempts = 3,
				PhotonRelayOnly = false,
				PhotonUseTCP = false,
				PhotonUseAlternativePorts = false,
				PhotonCompression = false,
				PhotonTrafficStats = false,
				UseApplePlatform = false, // Disabled for offline Android
				LogConsole = IsLoggingEnabled(),
				LogConsoleVariants = true,
				LogConsoleErrorsAsWarninings = false,
				LogConsoleInfoFunc = Debug.Log,
				LogConsoleWarningFunc = Debug.LogWarning,
				LogConsoleErrorFunc = Debug.LogError,
				LogTruncation = false,
				LogFormatted = true,
				EditorPersistLocalPlayerId = EditorPersistLocalPlayerId(),
				IgnoreNetworkRechability = false,
				OnMatchDataManaged = OnMatchData,
				CreateGroupCode = string.Empty,
				GroupIdLength = 6,
				ReplicatorSerializationRate = 10
			};

			Client.Initialise(config);
			Client.OnLinked += OnLinked;
			OnClientCreated?.Invoke(Client);
		}

		public bool HasAccessPointSupport()
		{
			// Apple Game Center Access Point is iOS-only; disabled for offline Android
			return false;
		}

		public void ShowAccessPoint()
		{
			if (HasAccessPointSupport() && Client != null)
			{
				Client.ShowGameCenterAccessPoint(GameCenterAccessPointLocation.TopLeading, true, true);
			}
		}

		public void HideAccessPoint()
		{
			if (Client != null)
			{
				Client.HideGameCenterAccessPoint();
			}
		}

		private static LogLevel GetPhotonLogLevel()
		{
			return LogLevel.Off;
		}

		public static bool IsLoggingEnabled()
		{
			return false;
		}

		private string GetGuestName()
		{
			string deviceName = SystemInfo.deviceName;
			return string.IsNullOrEmpty(deviceName) ? "Player" : deviceName;
		}

		private static void OnMatchData(string fromPlayerId, uint fromPlayerSyncId, IntPtr buffer, uint size, byte reliable)
		{
			OnMatchDataReceived?.Invoke(fromPlayerId, fromPlayerSyncId, buffer, size, reliable != 0);
		}

		public void AddMatchDataFunc(Action<string, uint, IntPtr, uint, bool> func)
		{
			OnMatchDataReceived += func;
		}

		public void RemoveMatchDataFunc(Action<string, uint, IntPtr, uint, bool> func)
		{
			OnMatchDataReceived -= func;
		}

		public void DeInit()
		{
			if (Client != null)
			{
				Client.OnLinked -= OnLinked;
				Client.Finalise();
				Client = null;
			}
			OnMatchDataReceived = null;
		}

		public void EarlyUpdate()
		{
			_earlyUpdateProfilerMarker.Begin();
			Client?.ReceiveAllData();
			_earlyUpdateProfilerMarker.End();
		}

		public void Update()
		{
			_updateProfilerMarker.Begin();
			if (!string.IsNullOrEmpty(_lastReceivedPartyCode))
			{
				_timeSinceReceivedPartyCode += Time.unscaledDeltaTime;
				if (_timeSinceReceivedPartyCode >= PartyInviteInvalidateTime)
				{
					ClearLastReceivedPartyCode();
				}
			}
			Client?.UpdateReplicatorData();
			Client?.Update();
			_updateProfilerMarker.End();
		}

		public void LateUpdate()
		{
			_lateUpdateProfilerMarker.Begin();
			if (!_wasLateUpdated)
			{
				_wasLateUpdated = true;
				OnFirstLateUpdate();
			}
			Client?.SendAllData();
			_lateUpdateProfilerMarker.End();
		}

		public void SharePartyInvite(string prefixMessage, string partyCode)
		{
			string url = string.Concat(prefixMessage, "https://electricsquare.com/games/warped-kart-racers/?partycode=", partyCode);
			Client?.Share((FixedString512Bytes)url, 0, 0);
		}

		public void ClearLastReceivedPartyCode()
		{
			_lastReceivedPartyCode = null;
			_timeSinceReceivedPartyCode = 0f;
		}

		private void OnLinked(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return;
			}

			Uri uri;
			try
			{
				uri = new Uri(url);
			}
			catch (UriFormatException)
			{
				return;
			}

			if (uri.LocalPath != _partyCodeLocalPath)
			{
				return;
			}

			string query = uri.Query;
			if (string.IsNullOrEmpty(query))
			{
				return;
			}

			Match match = Regex.Match(query, @"\?partycode=[0-9][0-9][0-9][0-9][0-9][0-9]");
			if (match != null && match.Success && match.Length == query.Length)
			{
				string[] parts = query.Split('=');
				if (parts.Length >= 2)
				{
					_lastReceivedPartyCode = parts[1];
					_timeSinceReceivedPartyCode = 0f;
					OnPartyInvite?.Invoke(_lastReceivedPartyCode);
				}
			}
		}

		private void OnFirstLateUpdate()
		{
			// Offline Android: authenticate offline local player immediately without GameKit blocking.
			if (Client != null && !Client.IsLocalPlayerAuthenticated())
			{
				Client.AuthenticateLocalPlayer();
			}
		}

		private static bool EditorPersistLocalPlayerId()
		{
			return true;
		}

		public static string GetOfflineSavePath(uint slotIndex)
		{
			return Path.Combine(UnityEngine.Application.persistentDataPath, "OfflineSaves", $"slot_{slotIndex}.sav");
		}
	}
}
