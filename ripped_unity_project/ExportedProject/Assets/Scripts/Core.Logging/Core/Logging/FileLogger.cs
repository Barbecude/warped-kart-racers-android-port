using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Core.Logging
{
	public class FileLogger : MonoBehaviour
	{
		private StreamWriter _writer;
		private readonly object _lock = new object();

		private void OnEnable()
		{
			try
			{
				string logsDir = Path.Combine(Application.persistentDataPath, "Logs");
				Directory.CreateDirectory(logsDir);
				string logPath = Path.Combine(logsDir, "player.log");
				_writer = new StreamWriter(logPath, false, Encoding.UTF8)
				{
					AutoFlush = true
				};
				Application.logMessageReceivedThreaded += HandleLogMessage;
			}
			catch (Exception)
			{
				_writer = null;
			}
		}

		private void OnDisable()
		{
			Application.logMessageReceivedThreaded -= HandleLogMessage;
			CloseWriter();
		}

		private void OnDestroy()
		{
			Application.logMessageReceivedThreaded -= HandleLogMessage;
			CloseWriter();
		}

		private void HandleLogMessage(string condition, string stackTrace, LogType type)
		{
			lock (_lock)
			{
				if (_writer == null)
				{
					return;
				}
				_writer.Write('[');
				_writer.Write(type.ToString());
				_writer.Write("] ");
				_writer.WriteLine(condition);
				if ((type == LogType.Exception || type == LogType.Error || type == LogType.Assert) && !string.IsNullOrEmpty(stackTrace))
				{
					_writer.WriteLine(stackTrace);
				}
			}
		}

		private void CloseWriter()
		{
			lock (_lock)
			{
				if (_writer != null)
				{
					_writer.Dispose();
					_writer = null;
				}
			}
		}
	}
}
