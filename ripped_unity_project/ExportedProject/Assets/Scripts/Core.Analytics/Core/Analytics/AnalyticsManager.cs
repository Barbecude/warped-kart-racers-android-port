using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace Core.Analytics
{
	public class AnalyticsManager
	{
		public struct Event
		{
			public string Name;
			public string SessionGUID;
			public long TimeStamp;
			public List<CustomParams> Params;
		}

		public struct CustomParams
		{
			public string Key;
			public int IntValue;
			public string StringValue;

			public CustomParams(string key, string value)
			{
				Key = key;
				IntValue = 0;
				StringValue = value ?? string.Empty;
			}

			public CustomParams(string key, int value)
			{
				Key = key;
				IntValue = value;
				StringValue = null;
			}
		}

		private static readonly TimeSpan AWSMinimumSecondsBetweenRequests = new TimeSpan(0, 0, 5);
		private const int EventBatchEndOverSize = 262144;
		private const int EventBatchEndOverCount = 100;
		private const int EventQueueMaxCount = 100;
		private const int EventBatchInitialCapacity = 288358;
		private const int ReusableByteBufferSize = 393216;
		private const int QueueInitialCapacity = 25;
		private const int CustomParamListPoolInitialCapacity = 25;
		private const int CustomParamListPoolGrowSize = 25;
		private const int CustomParamListInitialCapacity = 8;
		private const int EventHistoryCapacity = 10;
		private const int EventDataFormatVersion = 1;
		private const string PlayerPrefsSaveKey = "AM_SAVE";

		private string _awsAPIKey;
		private string _awsEventsURL;
		private StringBuilder _activeEventBatchStringBuilder;
		private Stack<List<CustomParams>> _customParamListPool;
		private int _customParamListsCreated;
		private List<Event> _queuedEvents;
		private List<Event> _postedEventHistory;
		private DateTime _dateTimeSinceLastAWSRequest;
		private UnityWebRequestAsyncOperation _awsPostAsyncOperation;
		private int _sendingEventCount;
		private int _successSentEventBatchCount;
		private int _failedSentEventBatchCount;
		private int _totalSentPostBodySize;
		private int _totalPostBodySizeBeforeCompression;
		private bool _allowStoringEvents;
		private bool _allowSendingEvents;
		private bool _compressedPostBody;
		private bool _storeEventHistory;
		private bool _sendNextBatchOfQueuedEvents;
		private string _lastPostedEventName;
		private byte[] _reusableByteBuffer;
		private Stopwatch _timeSpentBuildingAndPostingEvents;

		public int SuccessSentEventBatchCount => _successSentEventBatchCount;
		public int FailedSentEventBatchCount => _failedSentEventBatchCount;
		public int TotalSentPostBodySize => _totalSentPostBodySize;
		public int TotalPostBodySizeBeforeCompression => _totalPostBodySizeBeforeCompression;
		public double TotalTimeBuildingAndPostingEventsMs => _timeSpentBuildingAndPostingEvents != null ? _timeSpentBuildingAndPostingEvents.Elapsed.TotalMilliseconds : 0.0;
		public bool IsSendingEventBatch => _awsPostAsyncOperation != null;
		public int QueuedEventCount => _queuedEvents != null ? _queuedEvents.Count : 0;
		public int PostedEventHistoryCount => _postedEventHistory != null ? _postedEventHistory.Count : 0;
		public bool AllowStoringEvents { get => _allowStoringEvents; set => _allowStoringEvents = value; }
		public bool AllowSendingEvents { get => _allowSendingEvents; set => _allowSendingEvents = value; }
		public bool CompressPostBody { get => _compressedPostBody; set => _compressedPostBody = value; }
		public bool StoreEventHistory { get => _storeEventHistory; set => _storeEventHistory = value; }
		public int CustomParamListsCreated => _customParamListsCreated;
		public int CustomParamListPoolSize => _customParamListPool != null ? _customParamListPool.Count : 0;
		public string LastPostedEventName => _lastPostedEventName;

		public AnalyticsManager()
		{
			_dateTimeSinceLastAWSRequest = DateTime.MinValue;
			_allowStoringEvents = true;
			_allowSendingEvents = true;
			_compressedPostBody = true;
		}

		public void Init(string AWSEventsURL, string AWSApiKey, bool storeEventHistory)
		{
			_awsAPIKey = AWSApiKey;
			_awsEventsURL = AWSEventsURL;
			_customParamListPool = new Stack<List<CustomParams>>();
			_customParamListsCreated = 0;
			FillCustomParamListPool(CustomParamListPoolInitialCapacity);
			_queuedEvents = new List<Event>(QueueInitialCapacity);
			_postedEventHistory = new List<Event>(EventHistoryCapacity);
			_activeEventBatchStringBuilder = new StringBuilder(EventBatchInitialCapacity);
			_allowStoringEvents = false;
			_allowSendingEvents = false;
			_storeEventHistory = storeEventHistory;
			_reusableByteBuffer = new byte[ReusableByteBufferSize];
			_timeSpentBuildingAndPostingEvents = new Stopwatch();
		}

		public void DeInit()
		{
			_reusableByteBuffer = null;
			_awsPostAsyncOperation = null;
			_awsEventsURL = null;
			_awsAPIKey = null;
			_customParamListPool = null;
			_activeEventBatchStringBuilder = null;
			_queuedEvents = null;
			_postedEventHistory = null;
		}

		public void Update()
		{
			UpdatePendingBatches();
			UpdateSendingEventBatch();
		}

		public void PostEvent(string name, string sessionGUID, List<CustomParams> customParams)
		{
			if (!_allowStoringEvents || _queuedEvents == null)
			{
				return;
			}

			long unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			List<CustomParams> pooledParams = null;
			if (customParams != null)
			{
				pooledParams = GetCustomParmListFromPool();
				pooledParams.AddRange(customParams);
			}

			if (_queuedEvents.Count >= EventQueueMaxCount)
			{
				if (_queuedEvents[0].Params != null)
				{
					ReturnCustomParmListToPool(_queuedEvents[0].Params);
				}
				_queuedEvents.RemoveAt(0);
			}

			_queuedEvents.Add(new Event
			{
				Name = name,
				SessionGUID = sessionGUID,
				TimeStamp = unixTime,
				Params = pooledParams
			});
			_lastPostedEventName = name;
		}

		public void RequestSendNextBatchOfQueuedEvents()
		{
			_sendNextBatchOfQueuedEvents = true;
			UpdatePendingBatches();
		}

		public void ClearData()
		{
			if (_queuedEvents != null)
			{
				foreach (Event evt in _queuedEvents)
				{
					if (evt.Params != null)
					{
						ReturnCustomParmListToPool(evt.Params);
					}
				}
				_queuedEvents.Clear();
			}

			if (_activeEventBatchStringBuilder != null)
			{
				_activeEventBatchStringBuilder.Clear();
			}

			ClearSavedQueuedEvents();
		}

		public bool CanSendEventBatchNow()
		{
			if (!_allowSendingEvents || _awsPostAsyncOperation != null || string.IsNullOrEmpty(_awsEventsURL))
			{
				return false;
			}

			if (DateTime.UtcNow - _dateTimeSinceLastAWSRequest < AWSMinimumSecondsBetweenRequests)
			{
				return false;
			}

			return Application.internetReachability != NetworkReachability.NotReachable;
		}

		public void SaveQueuedEvents()
		{
			if (_queuedEvents == null || _queuedEvents.Count == 0)
			{
				return;
			}

			using (MemoryStream ms = new MemoryStream())
			using (BinaryWriter writer = new BinaryWriter(ms))
			{
				writer.Write(EventDataFormatVersion);
				writer.Write(_queuedEvents.Count);
				foreach (Event evt in _queuedEvents)
				{
					writer.Write(evt.Name ?? string.Empty);
					writer.Write(evt.SessionGUID ?? string.Empty);
					writer.Write(evt.TimeStamp);

					if (evt.Params == null)
					{
						writer.Write(0);
						continue;
					}

					writer.Write(evt.Params.Count);
					foreach (CustomParams param in evt.Params)
					{
						writer.Write(param.Key ?? string.Empty);
						if (param.StringValue == null)
						{
							writer.Write(false);
							writer.Write(param.IntValue);
						}
						else
						{
							writer.Write(true);
							writer.Write(param.StringValue);
						}
					}
				}

				writer.Flush();
				PlayerPrefs.SetString(PlayerPrefsSaveKey, Convert.ToBase64String(ms.ToArray()));
				PlayerPrefs.Save();
			}
		}

		public void LoadAndClearSavedQueuedEvents()
		{
			if (!PlayerPrefs.HasKey(PlayerPrefsSaveKey) || _queuedEvents == null)
			{
				return;
			}

			string base64 = PlayerPrefs.GetString(PlayerPrefsSaveKey);
			if (string.IsNullOrEmpty(base64))
			{
				return;
			}

			PlayerPrefs.DeleteKey(PlayerPrefsSaveKey);
			PlayerPrefs.Save();

			try
			{
				byte[] data = Convert.FromBase64String(base64);
				using (MemoryStream ms = new MemoryStream(data))
				using (BinaryReader reader = new BinaryReader(ms))
				{
					reader.ReadInt32(); // Format version
					int eventCount = reader.ReadInt32();
					for (int i = 0; i < eventCount; i++)
					{
						string name = reader.ReadString();
						string sessionGuid = reader.ReadString();
						long timestamp = reader.ReadInt64();
						int paramCount = reader.ReadInt32();

						List<CustomParams> paramList = null;
						if (paramCount > 0)
						{
							paramList = GetCustomParmListFromPool();
							for (int j = 0; j < paramCount; j++)
							{
								string key = reader.ReadString();
								bool isString = reader.ReadBoolean();
								if (isString)
								{
									paramList.Add(new CustomParams(key, reader.ReadString()));
								}
								else
								{
									paramList.Add(new CustomParams(key, reader.ReadInt32()));
								}
							}
						}

						_queuedEvents.Add(new Event
						{
							Name = name,
							SessionGUID = sessionGuid,
							TimeStamp = timestamp,
							Params = paramList
						});
					}
				}
			}
			catch (Exception)
			{
				// Ignore corrupt offline saved analytics payload.
			}
		}

		public void ClearSavedQueuedEvents()
		{
			if (PlayerPrefs.HasKey(PlayerPrefsSaveKey))
			{
				PlayerPrefs.DeleteKey(PlayerPrefsSaveKey);
			}
		}

		public bool TryGetQueuedOrHistoryEvent(int index, out Event outEvent, out bool outSent)
		{
			if (index >= 0 && _queuedEvents != null && index < _queuedEvents.Count)
			{
				outEvent = _queuedEvents[_queuedEvents.Count - 1 - index];
				outSent = false;
				return true;
			}

			int historyIndex = index - (_queuedEvents != null ? _queuedEvents.Count : 0);
			if (historyIndex >= 0 && _postedEventHistory != null && historyIndex < _postedEventHistory.Count)
			{
				outEvent = _postedEventHistory[historyIndex];
				outSent = true;
				return true;
			}

			outEvent = default(Event);
			outSent = false;
			return false;
		}

		private void FillCustomParamListPool(int addCount)
		{
			for (int i = 0; i < addCount; i++)
			{
				_customParamListPool.Push(new List<CustomParams>(CustomParamListInitialCapacity));
			}
			_customParamListsCreated += addCount;
		}

		private List<CustomParams> GetCustomParmListFromPool()
		{
			if (_customParamListPool.Count < 1)
			{
				FillCustomParamListPool(CustomParamListPoolGrowSize);
			}
			return _customParamListPool.Pop();
		}

		private void ReturnCustomParmListToPool(List<CustomParams> customParamList)
		{
			if (customParamList == null)
			{
				return;
			}
			customParamList.Clear();
			_customParamListPool.Push(customParamList);
		}

		private void ReturnPooledObjects(Event evt)
		{
			if (evt.Params != null)
			{
				ReturnCustomParmListToPool(evt.Params);
			}
		}

		private void StartEventBatch()
		{
			_activeEventBatchStringBuilder.AppendLine("{ \"events\": [");
		}

		private void AddEventToBatch(Event evt, bool firstInBatch)
		{
			if (!firstInBatch)
			{
				_activeEventBatchStringBuilder.AppendLine(",");
			}

			_activeEventBatchStringBuilder.AppendLine("{");
			_activeEventBatchStringBuilder.Append("\"event_id\": \"");
			_activeEventBatchStringBuilder.Append(Guid.NewGuid());
			_activeEventBatchStringBuilder.AppendLine("\",");
			_activeEventBatchStringBuilder.Append("\"event_name\": \"");
			_activeEventBatchStringBuilder.Append(evt.Name);
			_activeEventBatchStringBuilder.AppendLine("\",");
			_activeEventBatchStringBuilder.Append("\"event_type\": \"");
			_activeEventBatchStringBuilder.Append(evt.SessionGUID);
			_activeEventBatchStringBuilder.AppendLine("\",");
			_activeEventBatchStringBuilder.Append("\"event_timestamp\": ");
			_activeEventBatchStringBuilder.Append(evt.TimeStamp);
			_activeEventBatchStringBuilder.AppendLine(",");
			_activeEventBatchStringBuilder.AppendLine("\"event_data\":");
			_activeEventBatchStringBuilder.AppendLine("{");

			if (evt.Params != null && evt.Params.Count > 0)
			{
				int count = evt.Params.Count;
				for (int i = 0; i < count; i++)
				{
					CustomParams p = evt.Params[i];
					_activeEventBatchStringBuilder.Append("\"");
					_activeEventBatchStringBuilder.Append(p.Key);
					_activeEventBatchStringBuilder.Append("\": ");
					if (p.StringValue != null)
					{
						_activeEventBatchStringBuilder.Append("\"");
						_activeEventBatchStringBuilder.Append(p.StringValue);
						_activeEventBatchStringBuilder.Append("\"");
					}
					else
					{
						_activeEventBatchStringBuilder.Append(p.IntValue);
					}

					if (i < count - 1)
					{
						_activeEventBatchStringBuilder.AppendLine(",");
					}
					else
					{
						_activeEventBatchStringBuilder.AppendLine();
					}
				}
			}

			_activeEventBatchStringBuilder.AppendLine("}");
			_activeEventBatchStringBuilder.AppendLine("}");
		}

		private void EndEventBatch()
		{
			_activeEventBatchStringBuilder.AppendLine("] }");
		}

		private bool SendEventBatch(byte[] body, bool gzipCompressed)
		{
			UnityWebRequest webRequest = CreatePOSTRequest(_awsEventsURL, body, gzipCompressed);
			return SendEventBatch(webRequest);
		}

		private bool SendEventBatch(UnityWebRequest webRequest)
		{
			if (webRequest == null)
			{
				return false;
			}
			webRequest.SetRequestHeader("x-api-key", _awsAPIKey);
			_dateTimeSinceLastAWSRequest = DateTime.UtcNow;
			_awsPostAsyncOperation = webRequest.SendWebRequest();
			return _awsPostAsyncOperation != null;
		}

		private UnityWebRequest CreatePOSTRequest(string url, byte[] body, bool gzipCompressed)
		{
			if (string.IsNullOrEmpty(url))
			{
				return null;
			}
			UnityWebRequest request = new UnityWebRequest(url, "POST");
			request.uploadHandler = new UploadHandlerRaw(body);
			request.downloadHandler = new DownloadHandlerBuffer();
			request.SetRequestHeader("Content-Type", "application/json");
			if (gzipCompressed)
			{
				request.SetRequestHeader("Content-Encoding", "gzip");
			}
			return request;
		}

		private void UpdatePendingBatches()
		{
			if (!_sendNextBatchOfQueuedEvents)
			{
				return;
			}

			if (_queuedEvents != null && _queuedEvents.Count > 0 && CanSendEventBatchNow())
			{
				_timeSpentBuildingAndPostingEvents.Start();
				StartEventBatch();

				int eventCount = 0;
				while (eventCount < EventBatchEndOverCount &&
					   eventCount < _queuedEvents.Count &&
					   _activeEventBatchStringBuilder.Length <= EventBatchEndOverSize)
				{
					AddEventToBatch(_queuedEvents[eventCount], eventCount == 0);
					eventCount++;
				}

				EndEventBatch();
				string batchStr = _activeEventBatchStringBuilder.ToString();
				_activeEventBatchStringBuilder.Clear();

				byte[] payload;
				bool gzipCompressed = false;
				if (_compressedPostBody && _reusableByteBuffer != null && Encoding.UTF8.GetMaxByteCount(batchStr.Length) <= _reusableByteBuffer.Length)
				{
					int utf8ByteCount = Encoding.UTF8.GetBytes(batchStr, 0, batchStr.Length, _reusableByteBuffer, 0);
					using (MemoryStream ms = new MemoryStream(Mathf.CeilToInt(utf8ByteCount * 0.5f)))
					{
						using (GZipStream gz = new GZipStream(ms, CompressionMode.Compress))
						{
							gz.Write(_reusableByteBuffer, 0, utf8ByteCount);
						}
						payload = ms.ToArray();
					}
					_totalPostBodySizeBeforeCompression += utf8ByteCount;
					gzipCompressed = true;
				}
				else
				{
					payload = Encoding.UTF8.GetBytes(batchStr);
					_totalPostBodySizeBeforeCompression += payload.Length;
				}

				_totalSentPostBodySize += payload.Length;
				_sendingEventCount = eventCount;
				SendEventBatch(payload, gzipCompressed);
				_timeSpentBuildingAndPostingEvents.Stop();
			}

			_sendNextBatchOfQueuedEvents = false;
		}

		private void UpdateSendingEventBatch()
		{
			if (_awsPostAsyncOperation == null || !_awsPostAsyncOperation.isDone)
			{
				return;
			}

			UnityWebRequest request = _awsPostAsyncOperation.webRequest;
			if (request != null && request.result == UnityWebRequest.Result.Success)
			{
				_successSentEventBatchCount++;
				RemoveAndArchiveQueuedEvents(_sendingEventCount);
			}
			else
			{
				_failedSentEventBatchCount++;
			}

			_sendingEventCount = 0;
			_awsPostAsyncOperation = null;
		}

		private void RemoveAndArchiveQueuedEvents(int oldestEventCount)
		{
			if (_queuedEvents == null)
			{
				return;
			}

			int removeCount = _queuedEvents.Count < oldestEventCount ? _queuedEvents.Count : oldestEventCount;
			if (_storeEventHistory && _postedEventHistory != null)
			{
				for (int i = 0; i < removeCount; i++)
				{
					Event evt = _queuedEvents[i];
					if (_postedEventHistory.Count >= EventHistoryCapacity)
					{
						int lastIndex = _postedEventHistory.Count - 1;
						if (_postedEventHistory[lastIndex].Params != null)
						{
							ReturnCustomParmListToPool(_postedEventHistory[lastIndex].Params);
						}
						_postedEventHistory.RemoveAt(lastIndex);
					}
					_postedEventHistory.Insert(0, evt);
				}
			}
			else
			{
				for (int i = 0; i < removeCount; i++)
				{
					ReturnPooledObjects(_queuedEvents[i]);
				}
			}

			_queuedEvents.RemoveRange(0, removeCount);
		}
	}
}
