using FMOD.Studio;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Core.Audio
{
	public class AudioEvent
	{
		private const string SnapshotString = "snapshot";

		private string _event;
		private bool _preload;
		private object _eventDescription;
		private EventInstance _instance;
		private bool _isOneshot;
		private bool _allowFadeout;
		private bool _overrideAttenuation;
		private float _overrideMinDistance;
		private float _overrideMaxDistance;

		// Local state used when running with minimal FMODUnity shims.
		private float _volume = 1f;
		private bool _isPlaying;
		private bool _isPaused;
		private Dictionary<string, float> _cachedParameters;

		public string EventPath => _event;
		public EventInstance EventInstance => _instance;
		public object EventDescription => _eventDescription;

		public AudioEvent()
		{
			_allowFadeout = true;
			_overrideMinDistance = -1f;
			_overrideMaxDistance = -1f;
		}

		public AudioEvent(string audioEvent, bool preload = false, bool preloadStallOnLoad = false)
			: this()
		{
			Init(audioEvent, preload, preloadStallOnLoad);
		}

		public void Init(string audioEvent, bool preload, bool preloadStallOnLoad)
		{
			if (!string.IsNullOrEmpty(audioEvent) && !audioEvent.Contains("event:"))
			{
				audioEvent = "event:/" + audioEvent;
			}

			_event = audioEvent;
			_preload = preload;

			if (_preload)
			{
				Lookup();
				if (FMODBridge.IsDescriptionValid(_eventDescription, _event))
				{
					FMODBridge.LoadSampleData(_eventDescription);
					FMODBridge.StudioSystemUpdate();
					if (preloadStallOnLoad)
					{
						const int LoadingState = 2;
						while (FMODBridge.GetSampleLoadingState(_eventDescription) == LoadingState)
						{
							Thread.Sleep(1);
						}
					}
				}
			}
		}

		public void DeInit()
		{
			Stop(false);
			FMODBridge.DetachInstanceFromGameObject(_instance);

			if (FMODBridge.IsDescriptionValid(_eventDescription, _event))
			{
				if (_instance.isValid())
				{
					_instance.release();
					_instance = default(EventInstance);
				}

				if (_preload)
				{
					FMODBridge.UnloadSampleData(_eventDescription);
				}
			}
			else if (_instance.isValid())
			{
				_instance.release();
				_instance = default(EventInstance);
			}

			_isPlaying = false;
			_isPaused = false;
		}

		public AudioEvent Play()
		{
			PlayInternal(null, null, 0f);
			return this;
		}

		public AudioEvent Play(Transform attachToTransform)
		{
			PlayInternal(attachToTransform, null, 0f);
			return this;
		}

		public AudioEvent Play(string startParameter, float startParameterValue)
		{
			PlayInternal(null, startParameter, startParameterValue);
			return this;
		}

		public AudioEvent Play(Transform attachToTransform, string startParameter, float startParameterValue)
		{
			PlayInternal(attachToTransform, startParameter, startParameterValue);
			return this;
		}

		private void PlayInternal(Transform attachToTransform, string startParameter, float startParameterValue)
		{
			if (!FMODBridge.IsDescriptionValid(_eventDescription, _event))
			{
				Lookup();
			}

			if (!FMODBridge.IsDescriptionValid(_eventDescription, _event))
			{
				return;
			}

			if (!_event.StartsWith(SnapshotString, System.StringComparison.OrdinalIgnoreCase))
			{
				_isOneshot = FMODBridge.IsOneshot(_eventDescription);
			}

			bool is3D = FMODBridge.Is3D(_eventDescription);

			if (!_instance.isValid())
			{
				_instance = default(EventInstance);
			}

			if (_isOneshot && _instance.isValid())
			{
				_instance.release();
				_instance = default(EventInstance);
			}

			if (!_instance.isValid())
			{
				_instance = FMODBridge.CreateInstance(_eventDescription, _event);
			}

			if (attachToTransform != null)
			{
				AttachToTransform(attachToTransform);
			}

			if (is3D && _overrideAttenuation && _instance.isValid())
			{
				FMODBridge.SetProperty(_instance, FMODBridge.PropertyMinimumDistance, _overrideMinDistance);
				FMODBridge.SetProperty(_instance, FMODBridge.PropertyMaximumDistance, _overrideMaxDistance);
			}

			if (!string.IsNullOrEmpty(startParameter))
			{
				SetCachedParameter(startParameter, startParameterValue);
				if (_instance.isValid())
				{
					FMODBridge.SetInstanceParameterByName(_instance, startParameter, startParameterValue, false);
				}
			}

			if (_instance.isValid())
			{
				_instance.start();
			}

			_isPlaying = true;
			_isPaused = false;
		}

		public void Pause()
		{
			if (_instance.isValid())
			{
				FMODBridge.SetPaused(_instance, true);
			}
			_isPaused = true;
		}

		public void UnPause()
		{
			if (_instance.isValid())
			{
				FMODBridge.SetPaused(_instance, false);
			}
			_isPaused = false;
		}

		public void SetVolume(float vol)
		{
			_volume = vol;
			if (_instance.isValid())
			{
				FMODBridge.SetVolume(_instance, vol);
			}
		}

		public AudioEvent Stop(bool immediate = false)
		{
			if (_instance.isValid())
			{
				FMODBridge.DetachInstanceFromGameObject(_instance);
				STOP_MODE stopMode = (immediate || !_allowFadeout) ? STOP_MODE.IMMEDIATE : STOP_MODE.ALLOWFADEOUT;
				_instance.stop(stopMode);
				_instance.release();
				_instance = default(EventInstance);
			}

			_isPlaying = false;
			_isPaused = false;
			return this;
		}

		public void Set3DDistance(float min, float max)
		{
			if (_instance.isValid())
			{
				FMODBridge.SetProperty(_instance, FMODBridge.PropertyMinimumDistance, min);
				FMODBridge.SetProperty(_instance, FMODBridge.PropertyMaximumDistance, max);
			}
		}

		public bool IsValid()
		{
			return _instance.isValid();
		}

		public AudioEvent SetParameter(string name, float value, bool ignoreseekspeed = false)
		{
			SetCachedParameter(name, value);
			if (_instance.isValid())
			{
				FMODBridge.SetInstanceParameterByName(_instance, name, value, ignoreseekspeed);
			}
			return this;
		}

		public float GetParameter(string name)
		{
			if (_instance.isValid() && FMODBridge.TryGetInstanceParameterByName(_instance, name, out float value))
			{
				return value;
			}
			if (_cachedParameters != null && name != null && _cachedParameters.TryGetValue(name, out float cached))
			{
				return cached;
			}
			return 0f;
		}

		public void SetGlobalParameter(string name, float value, bool ignoreseekspeed = false)
		{
			FMODBridge.SetGlobalParameterByName(name, value, ignoreseekspeed);
		}

		public void SetParameter(PARAMETER_ID id, float value, bool ignoreseekspeed = false)
		{
			if (_instance.isValid())
			{
				FMODBridge.SetInstanceParameterByID(_instance, id, value, ignoreseekspeed);
			}
		}

		public PARAMETER_ID GetParameterIdByName(string name)
		{
			if (FMODBridge.IsDescriptionValid(_eventDescription, _event))
			{
				return FMODBridge.GetEventParameterIdByName(_eventDescription, name);
			}
			return default(PARAMETER_ID);
		}

		public void SetAttenuation(float minDistance, float maxDistance)
		{
			_overrideAttenuation = true;
			_overrideMinDistance = minDistance;
			_overrideMaxDistance = maxDistance;
		}

		public void AllowFadeout(bool allowFadeout)
		{
			_allowFadeout = allowFadeout;
		}

		public bool IsPlaying()
		{
			if (_instance.isValid())
			{
				return FMODBridge.IsInstancePlaying(_instance);
			}
			return _isPlaying && !_isPaused;
		}

		private void AttachToTransform(Transform transform)
		{
			if (_instance.isValid() && transform != null)
			{
				FMODBridge.Set3DAttributes(_instance, transform);
				FMODBridge.AttachInstanceToGameObject(_instance, transform);
			}
		}

		private void Lookup()
		{
			_eventDescription = FMODBridge.GetEventDescription(_event);
		}

		private void SetCachedParameter(string name, float value)
		{
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			if (_cachedParameters == null)
			{
				_cachedParameters = new Dictionary<string, float>();
			}
			_cachedParameters[name] = value;
		}
	}
}
