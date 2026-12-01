using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Atlas
{
	// Base class in dump.cs is ElectricSquare.Build.TeamCityBuildInfo, which currently remains a dummy MonoBehaviour
	// in ElectricSquare.Build.Runtime (outside this module's write scope, with Atlas.Build.Runtime.asmdef referencing nothing).
	// Keep : ScriptableObject and mirror BuildInfo/TeamCityBuildInfo members locally for compatibility with BuildInfo.asset.
	public class AtlasBuildInfo : ScriptableObject
	{
		public const int INVALID_CHANGELIST = 0;

		private static readonly Regex STREAM_PATH_REGEX = new Regex("^//[^/]+/(.+)$", RegexOptions.Compiled);

		private static AtlasBuildInfo _current;

		[SerializeField]
		private long _timestamp;

		[SerializeField]
		private int _changelist;

		[SerializeField]
		private string _stream = "Unknown";

		[SerializeField]
		private int _shelf;

		[SerializeField]
		private string _flavour = "Invalid";

		public AtlasBuildInfo()
		{
			_stream = "Unknown";
			_flavour = "Invalid";
		}

		public static AtlasBuildInfo Current
		{
			get
			{
				if (_current == null)
				{
					_current = Resources.Load<AtlasBuildInfo>("BuildInfo");
					if (_current == null)
					{
						_current = CreateInstance<AtlasBuildInfo>();
					}
				}

				return _current;
			}
		}

		public DateTime Timestamp
		{
			get => DateTimeOffset.FromUnixTimeSeconds(_timestamp).UtcDateTime;
			set => _timestamp = new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)).ToUnixTimeSeconds();
		}

		public bool IsLocal => _changelist == INVALID_CHANGELIST;

		public int Changelist
		{
			get => _changelist;
			set => _changelist = value;
		}

		public string DisplayChangelist => _changelist == INVALID_CHANGELIST ? "offline-android" : _changelist.ToString();

		public string Stream
		{
			get => _stream;
			set => _stream = value;
		}

		public string DisplayStream
		{
			get
			{
				if (string.IsNullOrEmpty(_stream))
				{
					return "Unknown";
				}

				Match match = STREAM_PATH_REGEX.Match(_stream);
				return match.Success ? match.Groups[1].Value : _stream;
			}
		}

		public int Shelf
		{
			get => _shelf;
			set => _shelf = value;
		}

		public bool IsShelf => _shelf > 0;

		public string Flavour
		{
			get => _flavour;
			set => _flavour = value;
		}

		public string ToDisplayString()
		{
			return $"{DisplayStream} ({DisplayChangelist}) [{_flavour}]";
		}

		public override string ToString()
		{
			return ToDisplayString();
		}
	}
}
