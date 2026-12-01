using System;
using System.Collections.Generic;
using Atlas.Definitions;
using Atlas.Save;
using Atlas.Stats;
using Core.Analytics;
using Core.Services;

namespace Atlas.Analytics
{
	public class AtlasAnalyticsManager
	{
		private static readonly string[] TrackCampaignProgress;
		public const string ConsentSaveKey = "AM_Consent";
		public const string SeasonRotation = "SeasonRotationShown";
		public const string RecentSeason = "RecentSeason";
		public const string RecentSeasonStage = "RecentSeasonStage";
		public const string WaitingForFirstProgress = "WaitingForFirstProgress";
		public const string SeasonStartDate = "SeasonStartDate";

		private readonly string AWSAPIKey;
		private const string AWSApplicationId = "49653210-6028-4704-a05a-3cecdcff2de9";
		private const string AWSInvokeURL = "https://2bzyv485f6.execute-api.us-east-2.amazonaws.com/live";
		private const string AWSEventsURL = "https://2bzyv485f6.execute-api.us-east-2.amazonaws.com/live/applications/49653210-6028-4704-a05a-3cecdcff2de9/events";
		private static readonly TimeSpan NewSessionAfterInactiveTime = TimeSpan.FromMinutes(30);

		public event Action OnNewSessionStarted;

		private ServicesManager _servicesManager;
		private SaveManager _saveManager;
		private AtlasStats _atlasStats;
		private AtlasDefinitions _atlasDefinitions;
		private AnalyticsManager _manager;
		private AtlasAnalyticsEvents _events;
		private List<AtlasAnalyticsEvents.CampaignProgress> _reusableCampaignProgressList;
		private string _sessionGUID;
		private int _onEnterVolumeVO;
		private int _onEnterVolumeMusic;
		private int _onEnterVolumeSFX;
		private DateTime _lastActive;
		private bool _inited;

		public bool IsInited => _inited;
		public AnalyticsManager Manager => _manager;
		public AtlasAnalyticsEvents Events => _events;

		public void Init(AtlasBuildInfo buildInfo)
		{
			_sessionGUID = Guid.NewGuid().ToString();
			_lastActive = DateTime.UtcNow;
			_inited = true;
			OnNewSessionStarted?.Invoke();
		}

		public void Update() { }

		public void Init(ServicesManager servicesManager, SaveManager saveManager, AtlasStats atlasStats, AtlasDefinitions atlasDefinitions)
		{
			_servicesManager = servicesManager;
			_saveManager = saveManager;
			_atlasStats = atlasStats;
			_atlasDefinitions = atlasDefinitions;
			_reusableCampaignProgressList = new List<AtlasAnalyticsEvents.CampaignProgress>();
			_sessionGUID = Guid.NewGuid().ToString();
			_lastActive = DateTime.UtcNow;
			_inited = true;
			OnNewSessionStarted?.Invoke();
		}

		public void DeInit()
		{
			_inited = false;
			_servicesManager = null;
			_saveManager = null;
			_atlasStats = null;
			_atlasDefinitions = null;
		}
	}
}
