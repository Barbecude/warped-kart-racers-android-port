using System;

namespace Core.Networking
{
	[Serializable]
	public readonly struct NetworkSessionTime
	{
		public readonly int Value;
		public readonly bool IsValid;
		public static bool LogErrorsAsWarnings;
		private readonly int _epoch;
		private readonly NetworkSessionId _sessionId;

		public uint ValueUnsigned => (uint)Value;

		static NetworkSessionTime()
		{
			LogErrorsAsWarnings = false;
		}

		public NetworkSessionTime(NetworkSessionId sessionId, int epoch, int value)
		{
			Value = value;
			IsValid = true;
			_epoch = epoch;
			_sessionId = sessionId;
		}

		public NetworkSessionTime(NetworkSessionId sessionId)
		{
			Value = 0;
			IsValid = false;
			_epoch = 0;
			_sessionId = sessionId;
		}

		public uint Delta(NetworkSessionTime newTime)
		{
			return (uint)Math.Abs(Value - newTime.Value);
		}

		public static NetworkSessionTime operator -(NetworkSessionTime time, int value)
		{
			return time.IsValid
				? new NetworkSessionTime(time._sessionId, time._epoch, time.Value - value)
				: CreateInvalid(time._sessionId);
		}

		public static NetworkSessionTime operator +(NetworkSessionTime time, int value)
		{
			return time.IsValid
				? new NetworkSessionTime(time._sessionId, time._epoch, time.Value + value)
				: CreateInvalid(time._sessionId);
		}

		public static NetworkSessionTime operator -(NetworkSessionTime a, NetworkSessionTime b)
		{
			return IsValidComparison(a, b)
				? new NetworkSessionTime(a._sessionId, a._epoch, a.Value - b.Value)
				: CreateInvalid(a._sessionId);
		}

		public static NetworkSessionTime operator +(NetworkSessionTime a, NetworkSessionTime b)
		{
			return IsValidComparison(a, b)
				? new NetworkSessionTime(a._sessionId, a._epoch, a.Value + b.Value)
				: CreateInvalid(a._sessionId);
		}

		public static bool operator >=(NetworkSessionTime a, NetworkSessionTime b)
		{
			if (!IsValidComparison(a, b))
			{
				return false;
			}
			if (HasTimeWrapped(a))
			{
				ToUnsigned(a, b, out uint aa, out uint bb);
				return aa >= bb;
			}
			return a.Value >= b.Value;
		}

		public static bool operator <=(NetworkSessionTime a, NetworkSessionTime b)
		{
			if (!IsValidComparison(a, b))
			{
				return false;
			}
			if (HasTimeWrapped(a))
			{
				ToUnsigned(a, b, out uint aa, out uint bb);
				return aa <= bb;
			}
			return a.Value <= b.Value;
		}

		public static bool operator >(NetworkSessionTime a, NetworkSessionTime b)
		{
			if (!IsValidComparison(a, b))
			{
				return false;
			}
			if (HasTimeWrapped(a))
			{
				ToUnsigned(a, b, out uint aa, out uint bb);
				return aa > bb;
			}
			return a.Value > b.Value;
		}

		public static bool operator <(NetworkSessionTime a, NetworkSessionTime b)
		{
			if (!IsValidComparison(a, b))
			{
				return false;
			}
			if (HasTimeWrapped(a))
			{
				ToUnsigned(a, b, out uint aa, out uint bb);
				return aa < bb;
			}
			return a.Value < b.Value;
		}

		public override string ToString()
		{
			return Value.ToString();
		}

		public string ToFormattedTimeString()
		{
			int elapsed = Value - _epoch;
			int minutes = elapsed / 60000;
			int rem = elapsed % 60000;
			int seconds = rem / 1000;
			int millis = rem % 1000;
			return string.Format("{0:D2}:{1:D2}.{2:D3}", minutes, seconds, millis);
		}

		private static void ToUnsigned(NetworkSessionTime a, NetworkSessionTime b, out uint aa, out uint bb)
		{
			aa = (uint)a.Value;
			bb = (uint)b.Value;
		}

		public static bool HasTimeWrapped(NetworkSessionTime time)
		{
			return time.Value < time._epoch;
		}

		private static bool IsValidComparison(NetworkSessionTime a, NetworkSessionTime b)
		{
			if (!a.IsValid || !b.IsValid)
			{
				LogError(string.Format("Comparing invalid time is not allowed. A_Valid: {0} B_Valid: {1}", a.IsValid, b.IsValid));
				return false;
			}
			if (a._sessionId == b._sessionId && a._epoch == b._epoch)
			{
				return true;
			}
			LogError(string.Format("Comparing time from 2 different sessions is not allowed. Sessions: {0} {1} Epoch: {2} {3}", a._sessionId, b._sessionId, a._epoch, b._epoch));
			return false;
		}

		private static NetworkSessionTime CreateInvalid(NetworkSessionId sessionId)
		{
			return new NetworkSessionTime(sessionId);
		}

		private static void LogError(string message)
		{
			if (LogErrorsAsWarnings)
			{
				NetworkLog.Warning(message);
			}
			else
			{
				NetworkLog.Error(message);
			}
		}
	}
}
