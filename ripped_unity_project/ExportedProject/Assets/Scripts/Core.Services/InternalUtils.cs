using FlatBuffers;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Unity.Collections;
using UnityEngine;

namespace Core.Services
{
	public partial class Internal : Client
	{
		private static ByteBuffer ToByteBuffer(IntPtr buffer, int size)
		{
			if (buffer == IntPtr.Zero || size <= 0)
			{
				return new ByteBuffer(Array.Empty<byte>());
			}
			byte[] data = new byte[size];
			Marshal.Copy(buffer, data, 0, size);
			return new ByteBuffer(data);
		}

		private static Player AsPlayer(IntPtr buffer, int size)
		{
			return Player.GetRootAsPlayer(ToByteBuffer(buffer, size));
		}

		private static Group AsGroup(IntPtr buffer, int size)
		{
			return Group.GetRootAsGroup(ToByteBuffer(buffer, size));
		}

		private static Achievements AsAchievements(IntPtr buffer, int size)
		{
			return Achievements.GetRootAsAchievements(ToByteBuffer(buffer, size));
		}

		private static LeaderboardSets AsLeaderboardSets(IntPtr buffer, int size)
		{
			return LeaderboardSets.GetRootAsLeaderboardSets(ToByteBuffer(buffer, size));
		}

		private static LeaderboardScores AsLeaderboardScores(IntPtr buffer, int size)
		{
			return LeaderboardScores.GetRootAsLeaderboardScores(ToByteBuffer(buffer, size));
		}

		private static StringOffset[] CreateStringOffsets(FlatBufferBuilder builder, IEnumerable<string> ids)
		{
			if (ids == null) return Array.Empty<StringOffset>();
			List<StringOffset> offsets = new List<StringOffset>();
			foreach (string id in ids)
			{
				offsets.Add(builder.CreateString(id ?? string.Empty));
			}
			return offsets.ToArray();
		}

		private static StringOffset[] CreateStringOffsets(FlatBufferBuilder builder, NativeList<FixedString64Bytes> ids)
		{
			int len = ids.Length;
			StringOffset[] offsets = new StringOffset[len];
			for (int i = 0; i < len; i++)
			{
				offsets[i] = builder.CreateString(ids[i].ToString());
			}
			return offsets;
		}

		private static VectorOffset CreateProgressAchievementRequests(FlatBufferBuilder builder, Dictionary<string, float> progress)
		{
			if (progress == null || progress.Count == 0)
			{
				return ProgressAchievementsRequest.CreateDataVector(builder, Array.Empty<Offset<ProgressAchievementRequest>>());
			}
			Offset<ProgressAchievementRequest>[] offsets = new Offset<ProgressAchievementRequest>[progress.Count];
			int idx = 0;
			foreach (KeyValuePair<string, float> kv in progress)
			{
				StringOffset idOff = builder.CreateString(kv.Key);
				offsets[idx++] = ProgressAchievementRequest.CreateProgressAchievementRequest(builder, idOff, kv.Value);
			}
			return ProgressAchievementsRequest.CreateDataVector(builder, offsets);
		}

		private static VectorOffset CreateProgressAchievementRequests(FlatBufferBuilder builder, NativeHashMap<FixedString64Bytes, float> progress)
		{
			int count = progress.Count();
			if (count == 0)
			{
				return ProgressAchievementsRequest.CreateDataVector(builder, Array.Empty<Offset<ProgressAchievementRequest>>());
			}
			NativeKeyValueArrays<FixedString64Bytes, float> kvArrays = progress.GetKeyValueArrays(Allocator.Temp);
			try
			{
				Offset<ProgressAchievementRequest>[] offsets = new Offset<ProgressAchievementRequest>[kvArrays.Length];
				for (int i = 0; i < kvArrays.Length; i++)
				{
					StringOffset idOff = builder.CreateString(kvArrays.Keys[i].ToString());
					offsets[i] = ProgressAchievementRequest.CreateProgressAchievementRequest(builder, idOff, kvArrays.Values[i]);
				}
				return ProgressAchievementsRequest.CreateDataVector(builder, offsets);
			}
			finally
			{
				kvArrays.Dispose();
			}
		}

		private static string GetDisplayName(NativeFunc func)
		{
			return func != null ? func.Method.Name : string.Empty;
		}

		private static byte ToByte(bool value)
		{
			return (byte)(value ? 1 : 0);
		}

		private static bool ToBool(byte value)
		{
			return value != 0;
		}

		public static unsafe uint HashImpl(FixedString64Bytes str)
		{
			return ServicesHash(str.GetUnsafePtr());
		}

		private void LogDebug(string message) { Log(LogLevel.Debug, message); }
		private void LogInfo(string message) { Log(LogLevel.Info, message); }
		private void LogWarn(string message) { Log(LogLevel.Warn, message); }
		private void LogError(string message) { Log(LogLevel.Error, message); }

		private void Log(LogLevel logLevel, string message)
		{
			if (this.logLevel <= logLevel)
			{
				LogManaged(logLevel, message);
			}
		}

		internal static void LogManaged(LogLevel logLevel, string message)
		{
			UnityLog(logLevel, "[" + logLevel + "] " + message);
		}

		private static void UnityLog(LogLevel logLevel, string message)
		{
			LogLevel effectiveLevel = logLevel;
			if ((userConfig.LogConsoleErrorsAsWarninings && logLevel == LogLevel.Error) || logLevel == LogLevel.Critical)
			{
				effectiveLevel = LogLevel.Warn;
			}

			if (userConfig.LogFormatted)
			{
				int tid = Thread.CurrentThread.ManagedThreadId;
				string ts = DateTime.UtcNow.ToStringSafe("HH:mm:ss.fff");
				message = string.Format("[({0}:{1}) {2}] {3}", pid, tid.ToString("D2"), ts, message);
			}

			if (userConfig.LogTruncation && message != null)
			{
				const int maxLen = 500;
				const string suffix = "...";
				if (message.Length > maxLen - suffix.Length)
				{
					string truncated = message.Substring(0, Math.Min(message.Length, maxLen - suffix.Length));
					if (truncated.Length != message.Length)
					{
						message = truncated + suffix;
					}
				}
			}

			if (userConfig.LogConsole)
			{
				Action<object> fn;
				if (!userConfig.LogConsoleVariants)
				{
					fn = userConfig.LogConsoleInfoFunc;
				}
				else if (effectiveLevel == LogLevel.Warn)
				{
					fn = userConfig.LogConsoleWarningFunc;
				}
				else if (effectiveLevel == LogLevel.Error || effectiveLevel == LogLevel.Critical)
				{
					fn = userConfig.LogConsoleErrorFunc;
				}
				else
				{
					fn = userConfig.LogConsoleInfoFunc;
				}
				fn?.Invoke(message);
			}

			lastLog = message;
			client?.OnLog?.Invoke(message);
		}

		private static HTTP.Request CreateXlIndexRequest(string name, HTTP.Method method, object data)
		{
			string uri = "https://sandbox-api01.clanofthecloud.mobi/v1/index/private/" + name;
			HTTP.Request req = new HTTP.Request(method, uri);
			req.Headers["x-apikey"] = userConfig.XLKey ?? string.Empty;
			req.Headers["x-apisecret"] = userConfig.XLSecret ?? string.Empty;
			req.Json = data;
			return req;
		}

		public override global::UniTask SetIndex(string name, string id, Dictionary<string, object> properties, object payload)
		{
			if (!string.IsNullOrEmpty(userConfig.XLKey) && !string.IsNullOrEmpty(userConfig.XLSecret))
			{
				XLIndexSetRequest reqData = new XLIndexSetRequest
				{
					id = id,
					properties = properties,
					payload = payload
				};
				HTTP.Request req = CreateXlIndexRequest(name, HTTP.Method.POST, reqData);
				// Offline Android: avoid unhandled remote network failures when offline.
				if (GetNetworkReachability() != NetworkReachability.NotReachable)
				{
					HTTP.Send(req, null);
				}
			}
			return default(global::UniTask);
		}
	}
}
