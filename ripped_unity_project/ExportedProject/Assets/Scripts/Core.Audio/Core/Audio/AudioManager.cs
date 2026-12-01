using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Core.Audio
{
	public struct PARAMETER_ID
	{
		public uint data1;
		public uint data2;
	}

	public class AudioManager
	{
		private bool _inited;
		private List<string> _loadedBanks;

		public virtual void Init()
		{
			if (!_inited)
			{
				FMODBridge.EnforceLibraryOrder();
				_loadedBanks = new List<string>();
				_inited = true;
			}
		}

		public virtual void DeInit()
		{
			if (!_inited)
			{
				return;
			}

			if (_loadedBanks != null)
			{
				for (int i = _loadedBanks.Count - 1; i >= 0; i--)
				{
					UnloadBank(_loadedBanks[i]);
				}
			}

			_loadedBanks = null;
			_inited = false;
		}

		public virtual void Update(float dt)
		{
		}

		public bool IsBankLoaded(string bankName)
		{
			if (!_inited || string.IsNullOrEmpty(bankName))
			{
				return false;
			}

			if (_loadedBanks != null)
			{
				for (int i = 0; i < _loadedBanks.Count; i++)
				{
					if (string.Equals(_loadedBanks[i], bankName, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}

			return FMODBridge.HasBankLoaded(bankName);
		}

		public void LoadBank(string bankName, bool preloadSamples)
		{
			if (!_inited || string.IsNullOrEmpty(bankName))
			{
				return;
			}

			if (!IsBankLoaded(bankName))
			{
				FMODBridge.LoadBank(bankName, preloadSamples);
				if (_loadedBanks == null)
				{
					_loadedBanks = new List<string>();
				}
				_loadedBanks.Add(bankName);
			}
		}

		public void UnloadBank(string bankName)
		{
			if (!_inited || string.IsNullOrEmpty(bankName))
			{
				return;
			}

			FMODBridge.UnloadBank(bankName);
			RemoveFromLoadedBanksList(bankName);
		}

		public bool AnyBanksLoading()
		{
			return _inited && FMODBridge.AnyBanksLoading();
		}

		public void WaitForLoad()
		{
			if (_inited)
			{
				FMODBridge.WaitForAllLoads();
			}
		}

		public void SetListenerCount(int listenerCount)
		{
			if (_inited)
			{
				FMODBridge.SetListenerCount(listenerCount);
			}
		}

		public void SetListenerTransform(int listenerIndex, Transform transform)
		{
			if (_inited)
			{
				FMODBridge.SetListenerLocation(listenerIndex, transform);
			}
		}

		public void SetParameter(string name, float value)
		{
			if (_inited)
			{
				FMODBridge.SetGlobalParameterByName(name, value, false);
			}
		}

		public bool TryGetParameterIdByName(string name, out PARAMETER_ID outParameterId)
		{
			if (_inited)
			{
				return FMODBridge.TryGetGlobalParameterIdByName(name, out outParameterId);
			}
			outParameterId = default(PARAMETER_ID);
			return false;
		}

		public PARAMETER_ID GetParameterIdByName(string name)
		{
			TryGetParameterIdByName(name, out PARAMETER_ID id);
			return id;
		}

		public void SetParameter(PARAMETER_ID id, float value, bool ignoreseekspeed = false)
		{
			if (_inited)
			{
				FMODBridge.SetGlobalParameterByID(id, value, ignoreseekspeed);
			}
		}

		public bool TryGetParameter(string name, out float value)
		{
			if (_inited)
			{
				return FMODBridge.TryGetGlobalParameterByName(name, out value);
			}
			value = 0f;
			return false;
		}

		public void PlayOneShot(string name)
		{
			if (_inited)
			{
				FMODBridge.PlayOneShot(name, Vector3.zero);
			}
		}

		public void PlayOneShot(string name, Vector3 position)
		{
			if (_inited)
			{
				FMODBridge.PlayOneShot(name, position);
			}
		}

		public void MuteAllEvents(bool pause)
		{
			FMODBridge.MuteAllEvents(pause);
			FMODBridge.StudioSystemUpdate();
		}

		private void RemoveFromLoadedBanksList(string bankName)
		{
			if (_loadedBanks == null || string.IsNullOrEmpty(bankName))
			{
				return;
			}

			for (int i = _loadedBanks.Count - 1; i >= 0; i--)
			{
				if (string.Equals(_loadedBanks[i], bankName, StringComparison.OrdinalIgnoreCase))
				{
					_loadedBanks.RemoveAt(i);
				}
			}
		}

		public void SetGlobalParameter(string name, float value, bool ignoreseekspeed = false)
		{
			FMODBridge.SetGlobalParameterByName(name, value, ignoreseekspeed);
		}
	}

	/// <summary>
	/// Bridges Core.Audio to full FMODUnity APIs via reflection when present,
	/// falling back safely when running against the stripped FMODCompatShim.
	/// </summary>
	internal static class FMODBridge
	{
		internal const int PropertyMinimumDistance = 3;
		internal const int PropertyMaximumDistance = 4;
		private const int LoadingStateLoaded = 3;
		private const int PlaybackStateStopped = 2;

		private static bool _resolved;

		private static MethodInfo _rmGetEventDescription;
		private static MethodInfo _rmLoadBank;
		private static MethodInfo _rmUnloadBank;
		private static MethodInfo _rmHasBankLoaded;
		private static MethodInfo _rmAnyBanksLoading;
		private static MethodInfo _rmWaitForAllLoads;
		private static MethodInfo _rmMuteAllEvents;
		private static MethodInfo _rmPlayOneShot;
		private static MethodInfo _rmAttachToGameObject;
		private static MethodInfo _rmDetachFromGameObject;
		private static MethodInfo _rmSetListenerLocation;
		private static PropertyInfo _rmStudioSystemProp;

		private static MethodInfo _ruEnforceLibraryOrder;
		private static MethodInfo _ruTo3DAttributesTransform;

		private static MethodInfo _edIsValid;
		private static MethodInfo _edLoadSampleData;
		private static MethodInfo _edUnloadSampleData;
		private static MethodInfo _edGetSampleLoadingState;
		private static MethodInfo _edIsOneshot;
		private static MethodInfo _edIs3D;
		private static MethodInfo _edCreateInstance;
		private static MethodInfo _edGetParameterDescriptionByName;

		private static MethodInfo _eiSetPaused;
		private static MethodInfo _eiSetVolume;
		private static MethodInfo _eiSetProperty;
		private static MethodInfo _eiSet3DAttributes;
		private static MethodInfo _eiSetParameterByName;
		private static MethodInfo _eiGetParameterByName;
		private static MethodInfo _eiSetParameterByID;
		private static MethodInfo _eiGetPlaybackState;

		private static MethodInfo _sysUpdate;
		private static MethodInfo _sysSetNumListeners;
		private static MethodInfo _sysSetParameterByName;
		private static MethodInfo _sysGetParameterByName;
		private static MethodInfo _sysSetParameterByID;
		private static MethodInfo _sysGetParameterDescriptionByName;

		private static Type _fmodParameterIdType;
		private static FieldInfo _fmodParamIdData1;
		private static FieldInfo _fmodParamIdData2;
		private static FieldInfo _paramDescIdField;

		private static readonly Dictionary<string, float> _fallbackGlobalParams = new Dictionary<string, float>();
		private static bool _hasRealStudioSystem;

		private static void EnsureResolved()
		{
			if (_resolved)
			{
				return;
			}
			_resolved = true;

			try
			{
				Type rmType = typeof(RuntimeManager);
				_rmGetEventDescription = rmType.GetMethod("GetEventDescription", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
				_rmLoadBank = rmType.GetMethod("LoadBank", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(bool) }, null);
				_rmUnloadBank = rmType.GetMethod("UnloadBank", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
				_rmHasBankLoaded = rmType.GetMethod("HasBankLoaded", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
				_rmAnyBanksLoading = rmType.GetMethod("AnyBanksLoading", BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
				_rmWaitForAllLoads = rmType.GetMethod("WaitForAllLoads", BindingFlags.Public | BindingFlags.Static, null, Type.EmptyTypes, null);
				_rmMuteAllEvents = rmType.GetMethod("MuteAllEvents", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(bool) }, null);
				_rmPlayOneShot = rmType.GetMethod("PlayOneShot", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(Vector3) }, null);
				_rmAttachToGameObject = rmType.GetMethod("AttachInstanceToGameObject", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(EventInstance), typeof(Transform), typeof(Rigidbody) }, null);
				if (_rmAttachToGameObject == null)
				{
					_rmAttachToGameObject = rmType.GetMethod("AttachInstanceToGameObject", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(EventInstance), typeof(Transform) }, null);
				}
				_rmDetachFromGameObject = rmType.GetMethod("DetachInstanceFromGameObject", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(EventInstance) }, null);
				_rmSetListenerLocation = rmType.GetMethod("SetListenerLocation", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(int), typeof(Transform) }, null);
				_rmStudioSystemProp = rmType.GetProperty("StudioSystem", BindingFlags.Public | BindingFlags.Static);

				Assembly fmodAsm = rmType.Assembly;
				Type ruType = fmodAsm.GetType("FMODUnity.RuntimeUtils");
				if (ruType != null)
				{
					_ruEnforceLibraryOrder = ruType.GetMethod("EnforceLibraryOrder", BindingFlags.Public | BindingFlags.Static);
					_ruTo3DAttributesTransform = ruType.GetMethod("To3DAttributes", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Transform) }, null);
				}

				Type edType = fmodAsm.GetType("FMOD.Studio.EventDescription");
				if (edType != null)
				{
					_edIsValid = edType.GetMethod("isValid", Type.EmptyTypes);
					_edLoadSampleData = edType.GetMethod("loadSampleData", Type.EmptyTypes);
					_edUnloadSampleData = edType.GetMethod("unloadSampleData", Type.EmptyTypes);
					_edGetSampleLoadingState = edType.GetMethod("getSampleLoadingState");
					_edIsOneshot = edType.GetMethod("isOneshot");
					_edIs3D = edType.GetMethod("is3D");
					_edCreateInstance = edType.GetMethod("createInstance");
					_edGetParameterDescriptionByName = edType.GetMethod("getParameterDescriptionByName");
				}

				Type eiType = typeof(EventInstance);
				_eiSetPaused = eiType.GetMethod("setPaused");
				_eiSetVolume = eiType.GetMethod("setVolume");
				_eiSetProperty = eiType.GetMethod("setProperty");
				_eiSet3DAttributes = eiType.GetMethod("set3DAttributes");
				_eiSetParameterByName = eiType.GetMethod("setParameterByName");
				_eiGetParameterByName = eiType.GetMethod("getParameterByName");
				_eiSetParameterByID = eiType.GetMethod("setParameterByID");
				_eiGetPlaybackState = eiType.GetMethod("getPlaybackState");

				Type sysType = fmodAsm.GetType("FMOD.Studio.System");
				if (sysType != null)
				{
					_sysUpdate = sysType.GetMethod("update", Type.EmptyTypes);
					_sysSetNumListeners = sysType.GetMethod("setNumListeners");
					_sysSetParameterByName = sysType.GetMethod("setParameterByName");
					_sysGetParameterByName = sysType.GetMethod("getParameterByName");
					_sysSetParameterByID = sysType.GetMethod("setParameterByID");
					_sysGetParameterDescriptionByName = sysType.GetMethod("getParameterDescriptionByName");
					_hasRealStudioSystem = _rmStudioSystemProp != null;
				}

				_fmodParameterIdType = fmodAsm.GetType("FMOD.Studio.PARAMETER_ID");
				if (_fmodParameterIdType != null)
				{
					_fmodParamIdData1 = _fmodParameterIdType.GetField("data1");
					_fmodParamIdData2 = _fmodParameterIdType.GetField("data2");
				}

				Type paramDescType = fmodAsm.GetType("FMOD.Studio.PARAMETER_DESCRIPTION");
				if (paramDescType != null)
				{
					_paramDescIdField = paramDescType.GetField("id");
				}
			}
			catch (Exception)
			{
				// Safe fallback when FMOD types are stubbed.
			}
		}

		internal static void EnforceLibraryOrder()
		{
			EnsureResolved();
			if (_ruEnforceLibraryOrder != null)
			{
				try { _ruEnforceLibraryOrder.Invoke(null, null); } catch (Exception) { }
			}
		}

		internal static object GetEventDescription(string eventPath)
		{
			EnsureResolved();
			if (_rmGetEventDescription != null && !string.IsNullOrEmpty(eventPath))
			{
				try { return _rmGetEventDescription.Invoke(null, new object[] { eventPath }); } catch (Exception) { }
			}
			return null;
		}

		internal static bool IsDescriptionValid(object eventDescription, string fallbackEventPath)
		{
			EnsureResolved();
			if (eventDescription != null && _edIsValid != null)
			{
				try { return (bool)_edIsValid.Invoke(eventDescription, null); } catch (Exception) { return false; }
			}
			return _rmGetEventDescription == null && !string.IsNullOrEmpty(fallbackEventPath);
		}

		internal static void LoadSampleData(object eventDescription)
		{
			EnsureResolved();
			if (eventDescription != null && _edLoadSampleData != null)
			{
				try { _edLoadSampleData.Invoke(eventDescription, null); } catch (Exception) { }
			}
		}

		internal static void UnloadSampleData(object eventDescription)
		{
			EnsureResolved();
			if (eventDescription != null && _edUnloadSampleData != null)
			{
				try { _edUnloadSampleData.Invoke(eventDescription, null); } catch (Exception) { }
			}
		}

		internal static int GetSampleLoadingState(object eventDescription)
		{
			EnsureResolved();
			if (eventDescription != null && _edGetSampleLoadingState != null)
			{
				try
				{
					object[] args = new object[] { null };
					_edGetSampleLoadingState.Invoke(eventDescription, args);
					if (args[0] != null)
					{
						return Convert.ToInt32(args[0]);
					}
				}
				catch (Exception) { }
			}
			return LoadingStateLoaded;
		}

		internal static bool IsOneshot(object eventDescription)
		{
			EnsureResolved();
			if (eventDescription != null && _edIsOneshot != null)
			{
				try
				{
					object[] args = new object[] { false };
					_edIsOneshot.Invoke(eventDescription, args);
					return args[0] is bool b && b;
				}
				catch (Exception) { }
			}
			return false;
		}

		internal static bool Is3D(object eventDescription)
		{
			EnsureResolved();
			if (eventDescription != null && _edIs3D != null)
			{
				try
				{
					object[] args = new object[] { false };
					_edIs3D.Invoke(eventDescription, args);
					return args[0] is bool b && b;
				}
				catch (Exception) { }
			}
			return false;
		}

		internal static EventInstance CreateInstance(object eventDescription, string fallbackEventPath)
		{
			EnsureResolved();
			if (eventDescription != null && _edCreateInstance != null)
			{
				try
				{
					object[] args = new object[] { default(EventInstance) };
					_edCreateInstance.Invoke(eventDescription, args);
					if (args[0] is EventInstance inst)
					{
						return inst;
					}
				}
				catch (Exception) { }
			}

			if (!string.IsNullOrEmpty(fallbackEventPath))
			{
				try { return RuntimeManager.CreateInstance(fallbackEventPath); } catch (Exception) { }
			}
			return default(EventInstance);
		}

		internal static void AttachInstanceToGameObject(EventInstance instance, Transform transform)
		{
			EnsureResolved();
			if (_rmAttachToGameObject != null && transform != null)
			{
				try
				{
					ParameterInfo[] p = _rmAttachToGameObject.GetParameters();
					if (p.Length == 3)
					{
						_rmAttachToGameObject.Invoke(null, new object[] { instance, transform, null });
					}
					else if (p.Length == 2)
					{
						_rmAttachToGameObject.Invoke(null, new object[] { instance, transform });
					}
				}
				catch (Exception) { }
			}
		}

		internal static void DetachInstanceFromGameObject(EventInstance instance)
		{
			EnsureResolved();
			if (_rmDetachFromGameObject != null && instance.isValid())
			{
				try { _rmDetachFromGameObject.Invoke(null, new object[] { instance }); } catch (Exception) { }
			}
		}

		internal static void Set3DAttributes(EventInstance instance, Transform transform)
		{
			EnsureResolved();
			if (_ruTo3DAttributesTransform != null && _eiSet3DAttributes != null && transform != null)
			{
				try
				{
					object attrs = _ruTo3DAttributesTransform.Invoke(null, new object[] { transform });
					if (attrs != null)
					{
						_eiSet3DAttributes.Invoke(instance, new[] { attrs });
					}
				}
				catch (Exception) { }
			}
		}

		internal static void SetPaused(EventInstance instance, bool paused)
		{
			EnsureResolved();
			if (_eiSetPaused != null)
			{
				try { _eiSetPaused.Invoke(instance, new object[] { paused }); } catch (Exception) { }
			}
		}

		internal static void SetVolume(EventInstance instance, float volume)
		{
			EnsureResolved();
			if (_eiSetVolume != null)
			{
				try { _eiSetVolume.Invoke(instance, new object[] { volume }); } catch (Exception) { }
			}
		}

		internal static void SetProperty(EventInstance instance, int propertyIndex, float value)
		{
			EnsureResolved();
			if (_eiSetProperty != null)
			{
				try
				{
					ParameterInfo[] p = _eiSetProperty.GetParameters();
					if (p.Length == 2)
					{
						object enumVal = Enum.ToObject(p[0].ParameterType, propertyIndex);
						_eiSetProperty.Invoke(instance, new object[] { enumVal, value });
					}
				}
				catch (Exception) { }
			}
		}

		internal static void SetInstanceParameterByName(EventInstance instance, string name, float value, bool ignoreSeekSpeed)
		{
			EnsureResolved();
			if (_eiSetParameterByName != null && !string.IsNullOrEmpty(name))
			{
				try { _eiSetParameterByName.Invoke(instance, new object[] { name, value, ignoreSeekSpeed }); } catch (Exception) { }
			}
		}

		internal static bool TryGetInstanceParameterByName(EventInstance instance, string name, out float value)
		{
			EnsureResolved();
			if (_eiGetParameterByName != null && !string.IsNullOrEmpty(name))
			{
				try
				{
					object[] args = new object[] { name, 0f };
					object res = _eiGetParameterByName.Invoke(instance, args);
					if (res == null || Convert.ToInt32(res) == 0)
					{
						value = args[1] is float f ? f : 0f;
						return true;
					}
				}
				catch (Exception) { }
			}
			value = 0f;
			return false;
		}

		internal static void SetInstanceParameterByID(EventInstance instance, PARAMETER_ID id, float value, bool ignoreSeekSpeed)
		{
			EnsureResolved();
			if (_eiSetParameterByID != null)
			{
				try
				{
					object fmodId = ToFmodParameterId(id);
					if (fmodId != null)
					{
						_eiSetParameterByID.Invoke(instance, new[] { fmodId, value, ignoreSeekSpeed });
					}
				}
				catch (Exception) { }
			}
		}

		internal static PARAMETER_ID GetEventParameterIdByName(object eventDescription, string name)
		{
			EnsureResolved();
			if (eventDescription != null && _edGetParameterDescriptionByName != null && !string.IsNullOrEmpty(name))
			{
				try
				{
					object[] args = new object[] { name, null };
					_edGetParameterDescriptionByName.Invoke(eventDescription, args);
					if (args[1] != null && _paramDescIdField != null)
					{
						return FromFmodParameterId(_paramDescIdField.GetValue(args[1]));
					}
				}
				catch (Exception) { }
			}
			return default(PARAMETER_ID);
		}

		internal static bool IsInstancePlaying(EventInstance instance)
		{
			EnsureResolved();
			if (_eiGetPlaybackState != null)
			{
				try
				{
					object[] args = new object[] { null };
					_eiGetPlaybackState.Invoke(instance, args);
					if (args[0] != null)
					{
						return Convert.ToInt32(args[0]) != PlaybackStateStopped;
					}
				}
				catch (Exception) { }
			}
			return instance.isValid();
		}

		internal static void LoadBank(string bankName, bool preloadSamples)
		{
			EnsureResolved();
			if (_rmLoadBank != null)
			{
				try { _rmLoadBank.Invoke(null, new object[] { bankName, preloadSamples }); } catch (Exception) { }
			}
		}

		internal static void UnloadBank(string bankName)
		{
			EnsureResolved();
			if (_rmUnloadBank != null)
			{
				try { _rmUnloadBank.Invoke(null, new object[] { bankName }); } catch (Exception) { }
			}
		}

		internal static bool HasBankLoaded(string bankName)
		{
			EnsureResolved();
			if (_rmHasBankLoaded != null)
			{
				try { return (bool)_rmHasBankLoaded.Invoke(null, new object[] { bankName }); } catch (Exception) { }
			}
			return false;
		}

		internal static bool AnyBanksLoading()
		{
			EnsureResolved();
			if (_rmAnyBanksLoading != null)
			{
				try { return (bool)_rmAnyBanksLoading.Invoke(null, null); } catch (Exception) { }
			}
			return false;
		}

		internal static void WaitForAllLoads()
		{
			EnsureResolved();
			if (_rmWaitForAllLoads != null)
			{
				try { _rmWaitForAllLoads.Invoke(null, null); } catch (Exception) { }
			}
		}

		internal static void MuteAllEvents(bool mute)
		{
			EnsureResolved();
			if (_rmMuteAllEvents != null)
			{
				try { _rmMuteAllEvents.Invoke(null, new object[] { mute }); } catch (Exception) { }
			}
		}

		internal static void PlayOneShot(string path, Vector3 position)
		{
			EnsureResolved();
			if (_rmPlayOneShot != null && !string.IsNullOrEmpty(path))
			{
				try { _rmPlayOneShot.Invoke(null, new object[] { path, position }); } catch (Exception) { }
				return;
			}

			if (!string.IsNullOrEmpty(path))
			{
				try
				{
					EventInstance inst = RuntimeManager.CreateInstance(path);
					if (inst.isValid())
					{
						inst.start();
						inst.release();
					}
				}
				catch (Exception) { }
			}
		}

		internal static void StudioSystemUpdate()
		{
			EnsureResolved();
			if (_hasRealStudioSystem && _sysUpdate != null)
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					if (sys != null)
					{
						_sysUpdate.Invoke(sys, null);
					}
				}
				catch (Exception) { }
			}
		}

		internal static void SetListenerCount(int count)
		{
			EnsureResolved();
			if (_hasRealStudioSystem && _sysSetNumListeners != null)
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					if (sys != null)
					{
						_sysSetNumListeners.Invoke(sys, new object[] { count });
					}
				}
				catch (Exception) { }
			}
		}

		internal static void SetListenerLocation(int listenerIndex, Transform transform)
		{
			EnsureResolved();
			if (_rmSetListenerLocation != null && transform != null)
			{
				try { _rmSetListenerLocation.Invoke(null, new object[] { listenerIndex, transform }); } catch (Exception) { }
			}
		}

		internal static void SetGlobalParameterByName(string name, float value, bool ignoreSeekSpeed)
		{
			EnsureResolved();
			if (!string.IsNullOrEmpty(name))
			{
				_fallbackGlobalParams[name] = value;
			}
			if (_hasRealStudioSystem && _sysSetParameterByName != null && !string.IsNullOrEmpty(name))
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					if (sys != null)
					{
						_sysSetParameterByName.Invoke(sys, new object[] { name, value, ignoreSeekSpeed });
					}
				}
				catch (Exception) { }
			}
		}

		internal static bool TryGetGlobalParameterByName(string name, out float value)
		{
			EnsureResolved();
			if (_hasRealStudioSystem && _sysGetParameterByName != null && !string.IsNullOrEmpty(name))
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					if (sys != null)
					{
						object[] args = new object[] { name, 0f };
						object res = _sysGetParameterByName.Invoke(sys, args);
						if (res == null || Convert.ToInt32(res) == 0)
						{
							value = args[1] is float f ? f : 0f;
							return true;
						}
					}
				}
				catch (Exception) { }
			}
			if (!string.IsNullOrEmpty(name) && _fallbackGlobalParams.TryGetValue(name, out float cached))
			{
				value = cached;
				return true;
			}
			value = 0f;
			return false;
		}

		internal static bool TryGetGlobalParameterIdByName(string name, out PARAMETER_ID outParameterId)
		{
			EnsureResolved();
			if (_hasRealStudioSystem && _sysGetParameterDescriptionByName != null && !string.IsNullOrEmpty(name))
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					if (sys != null)
					{
						object[] args = new object[] { name, null };
						object res = _sysGetParameterDescriptionByName.Invoke(sys, args);
						if ((res == null || Convert.ToInt32(res) == 0) && args[1] != null && _paramDescIdField != null)
						{
							outParameterId = FromFmodParameterId(_paramDescIdField.GetValue(args[1]));
							return true;
						}
					}
				}
				catch (Exception) { }
			}
			outParameterId = default(PARAMETER_ID);
			return false;
		}

		internal static void SetGlobalParameterByID(PARAMETER_ID id, float value, bool ignoreSeekSpeed)
		{
			EnsureResolved();
			if (_hasRealStudioSystem && _sysSetParameterByID != null)
			{
				try
				{
					object sys = _rmStudioSystemProp.GetValue(null, null);
					object fmodId = ToFmodParameterId(id);
					if (sys != null && fmodId != null)
					{
						_sysSetParameterByID.Invoke(sys, new[] { fmodId, value, ignoreSeekSpeed });
					}
				}
				catch (Exception) { }
			}
		}

		private static object ToFmodParameterId(PARAMETER_ID id)
		{
			if (_fmodParameterIdType == null || _fmodParamIdData1 == null || _fmodParamIdData2 == null)
			{
				return null;
			}
			object obj = Activator.CreateInstance(_fmodParameterIdType);
			_fmodParamIdData1.SetValue(obj, id.data1);
			_fmodParamIdData2.SetValue(obj, id.data2);
			return obj;
		}

		private static PARAMETER_ID FromFmodParameterId(object obj)
		{
			if (obj == null || _fmodParamIdData1 == null || _fmodParamIdData2 == null)
			{
				return default(PARAMETER_ID);
			}
			return new PARAMETER_ID
			{
				data1 = (uint)_fmodParamIdData1.GetValue(obj),
				data2 = (uint)_fmodParamIdData2.GetValue(obj)
			};
		}
	}
}
