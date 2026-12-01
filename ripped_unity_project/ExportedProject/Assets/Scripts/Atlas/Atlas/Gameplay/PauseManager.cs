using System;
using Atlas.Audio;
using Atlas.Networking;
using Atlas.UI;
using Core.Application;
using Core.Contexts;

namespace Atlas.Gameplay
{
	public class PauseManager
	{
		private enum Request
		{
			None = 0,
			Pause = 1,
			Unpause = 2,
		}

		public Action OnQuit;
		public Action OnRestart;

		private AtlasUIManager _uiManager;
		private MusicManager _musicManager;
		private Network _network;
		private ContextManager _contextManager;
		private ApplicationBehaviour _applicationBehaviour;
		private bool _isGameplayPaused;
		private bool _isPauseMenuShowing;
		private Request _request;
		private bool _inited;

		public bool IsPaused => _isGameplayPaused;

		public bool IsGameplayPaused()
		{
			return _isGameplayPaused;
		}

		public bool IsPauseMenuShowing()
		{
			return _isPauseMenuShowing;
		}

		public void Init(AtlasUIManager uiManager, AtlasAudioManager audioManager)
		{
			_uiManager = uiManager;
			_inited = true;
		}

		public void Init(AtlasUIManager uiManager, Network network, MusicManager musicManager, ContextManager contextManager, ApplicationBehaviour applicationBehaviour)
		{
			_uiManager = uiManager;
			_network = network;
			_musicManager = musicManager;
			_contextManager = contextManager;
			_applicationBehaviour = applicationBehaviour;
			_inited = true;
		}

		public void DeInit()
		{
			_uiManager = null;
			_network = null;
			_musicManager = null;
			_contextManager = null;
			_applicationBehaviour = null;
			_inited = false;
			_isGameplayPaused = false;
			_isPauseMenuShowing = false;
			_request = Request.None;
		}

		public void UserPause()
		{
			Pause(true);
		}

		public void Pause(bool showPauseMenu, bool hostMigration = false, bool isFTUE = false)
		{
			if (!_inited)
			{
				return;
			}
			_isGameplayPaused = true;
			_isPauseMenuShowing = showPauseMenu;
			SetSystemsPaused(!hostMigration, false);
		}

		public void UnPause(bool isFTUE = false)
		{
			if (!_inited)
			{
				return;
			}
			_isGameplayPaused = false;
			_isPauseMenuShowing = false;
			SetSystemsPaused(false, false);
		}

		public void LateUpdate()
		{
			if (_request == Request.Pause)
			{
				_request = Request.None;
				Pause(true);
			}
			else if (_request == Request.Unpause)
			{
				_request = Request.None;
				UnPause();
			}
		}

		public void SetNetworkTimePause(bool pause)
		{
		}

		private void SetSystemsPaused(bool pausedDeltaTime, bool pauseNetwork)
		{
		}
	}
}
