using System;
using System.Diagnostics;
using Core.Services;

namespace Core.Networking
{
	public static class NetworkLog
	{
		public static Action<string> OnLog = delegate { };

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void Info(string message)
		{
			if (ServicesManager.IsLoggingEnabled())
			{
				OnLog?.Invoke(FormatLogMessage(message, "info"));
			}
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void Warning(string message)
		{
			if (ServicesManager.IsLoggingEnabled())
			{
				OnLog?.Invoke(FormatLogMessage(message, "warning"));
			}
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void Error(string message)
		{
			if (ServicesManager.IsLoggingEnabled())
			{
				OnLog?.Invoke(FormatLogMessage(message, "error"));
			}
		}

		private static string FormatLogMessage(string message, string level)
		{
			return "{Network} [" + level + "] " + message;
		}
	}
}
