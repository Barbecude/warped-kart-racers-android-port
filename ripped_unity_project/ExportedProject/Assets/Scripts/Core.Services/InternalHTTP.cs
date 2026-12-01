using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using UnityEngine.Networking;

namespace Core.Services
{
	public partial class Internal : Client
	{
		public static class HTTP
		{
			public enum Method
			{
				GET = 0,
				POST = 1,
				PUT = 2,
				DELETE = 3,
			}

			public class Request
			{
				public readonly Method Method;
				public readonly string Uri;
				public object Json;
				public byte[] Stream;
				public string UserName;
				public string Password;
				public bool ClearCookies;
				public Dictionary<string, string> Headers;

				public Request(Method method, string uri)
				{
					Method = method;
					Uri = uri;
					Headers = new Dictionary<string, string>();
				}
			}

			public class Response
			{
				public byte[] Data;
				public TimeSpan Duration;
				public HttpStatusCode Code;
				public Dictionary<string, string> Headers;

				public string DataAsString()
				{
					if (Data == null || Data.Length == 0)
					{
						return string.Empty;
					}
					return Encoding.UTF8.GetString(Data);
				}

				public T DataAsObject<T>()
				{
					string str = DataAsString();
					if (string.IsNullOrEmpty(str))
					{
						return default(T);
					}
					return JsonConvert.DeserializeObject<T>(str);
				}
			}

			public const string ContentTypeJson = "application/json";
			public const string ContentTypeStream = "application/octet-stream";

			// Note: UniTask<HTTP.Response> is omitted because UniRx.Async only exposes non-generic UniTask.
			// SendSync / SendWithCallback provide offline-safe UnityWebRequest execution without async UniTask<T>.
			public static void Send(Request request, Action<Response, Exception> onComplete)
			{
				if (request == null)
				{
					onComplete?.Invoke(null, new ArgumentNullException(nameof(request)));
					return;
				}

				LogRequest(request);
				DateTime start = DateTime.Now;
				UnityWebRequest http = null;
				try
				{
					if (request.ClearCookies)
					{
						UnityWebRequest.ClearCookieCache();
					}

					byte[] body = null;
					string contentType = null;
					if (request.Json != null)
					{
						body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(request.Json));
						contentType = ContentTypeJson;
					}
					else if (request.Stream != null)
					{
						body = request.Stream;
						contentType = ContentTypeStream;
					}

					http = new UnityWebRequest(request.Uri, request.Method.ToString());
					http.downloadHandler = new DownloadHandlerBuffer();
					if (body != null)
					{
						http.uploadHandler = new UploadHandlerRaw(body) { contentType = contentType };
					}
					if (request.Headers != null)
					{
						foreach (KeyValuePair<string, string> kv in request.Headers)
						{
							http.SetRequestHeader(kv.Key, kv.Value);
						}
					}
					if (HasBasicAuth(request))
					{
						http.SetRequestHeader("Authorization", "Basic " + GetBasicAuthBase64(request));
					}

					UnityWebRequestAsyncOperation op = http.SendWebRequest();
					op.completed += delegate
					{
						try
						{
							if (http.result == UnityWebRequest.Result.ConnectionError)
							{
								ServicesException ex = new ServicesException(ErrorCode.InvalidArgument);
								LogResponse(ex);
								onComplete?.Invoke(null, ex);
							}
							else
							{
								Response resp = new Response
								{
									Duration = DateTime.Now - start,
									Code = (HttpStatusCode)http.responseCode,
									Headers = http.GetResponseHeaders(),
									Data = http.downloadHandler != null ? http.downloadHandler.data : Array.Empty<byte>()
								};
								LogResponse(resp);
								onComplete?.Invoke(resp, null);
							}
						}
						finally
						{
							http.Dispose();
						}
					};
				}
				catch (Exception ex)
				{
					http?.Dispose();
					LogResponse(ex);
					onComplete?.Invoke(null, ex);
				}
			}

			private static void LogRequest(Request request)
			{
				if (request == null) return;
				string payload = request.Json != null ? JsonConvert.SerializeObject(request.Json) : string.Empty;
				LogManaged(LogLevel.Debug, string.Format("=> HTTP {0} {1} {2}", request.Method, request.Uri, payload));
			}

			private static void LogResponse(Response response)
			{
				if (response == null) return;
				LogManaged(LogLevel.Error, string.Format("<= HTTP {0} {1}", response.Code, response.DataAsString()));
			}

			private static void LogResponse(Exception ex)
			{
				if (ex == null) return;
				LogManaged(LogLevel.Error, string.Format("<= HTTP {0}", ex));
			}

			public static bool HasBasicAuth(Request request)
			{
				return request != null
					&& !string.IsNullOrEmpty(request.UserName)
					&& !string.IsNullOrEmpty(request.Password);
			}

			public static string GetBasicAuthBase64(Request request)
			{
				if (request == null) return string.Empty;
				byte[] raw = Encoding.UTF8.GetBytes(request.UserName + ":" + request.Password);
				return Convert.ToBase64String(raw);
			}
		}
	}
}
