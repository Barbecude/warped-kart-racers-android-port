using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Atlas.Outlines;
using Core.Cameras;
using Core.Settings;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using QualitySettings = Core.Settings.QualitySettings;

namespace Atlas.Settings
{
	public class AtlasQualitySettings
	{
		public static readonly string QualitySettingsConfigFile = "/QualitySettings.cfg";
		public static readonly string QualitySettingsConfigStrippedFile = "/QualitySettingsStripped.cfg";
		public static readonly string DeviceQualitySettingsConfigFile = "/DeviceQualitySettings.cfg";
		public static readonly string DeviceQualitySettingsConfigStrippedFile = "/DeviceQualitySettingsStripped.cfg";

		public static readonly string LoadingSetting = "Loading";
		public static readonly string LoadingAsyncUploadTimeSliceParam = "AsyncUploadTimeSlice";
		public static readonly string LoadingBoostAsyncUploadTimeSliceParam = "BoostAsyncUploadTimeSlice";
		public static readonly string LoadingBackgroundLoadingPriorityParam = "BackgroundLoadingPriority";
		public static readonly string LoadingBoostBackgroundLoadingPriorityParam = "BoostBackgroundLoadingPriority";

		public static readonly string UpdateSetting = "Update";
		public static readonly string UpdateTargetFPSParam = "TargetFPS";
		public static readonly string UpdateVSyncCountParam = "VSyncCount";

		public static readonly string RenderingSetting = "Rendering";
		public static readonly string RenderingClearModeParam = "ClearMode";
		public static readonly string RenderingNativeScalingEnabledParam = "NativeScalingEnabled";
		public static readonly string RenderingNativeScalingMaxPixelsParam = "NativeScalingMaxPixels";
		public static readonly string RenderingNativeScalingFactorOverrideParam = "NativeScalingFactorOverride";
		public static readonly string RenderingSceneScalingEnabledParam = "SceneScalingEnabled";
		public static readonly string RenderingSceneScalingMaxWidthParam = "SceneScalingMaxWidth";
		public static readonly string RenderingSceneScalingMaxHeightParam = "SceneScalingMaxHeight";
		public static readonly string RenderingTextureQualityParam = "TextureQuality";
		public static readonly string RenderingMSAACountParam = "MSAACount";
		public static readonly string RenderingPPAATypeParam = "PPAAType";
		public static readonly string RenderingHDREnabledParam = "HDREnabled";
		public static readonly string RenderingLODBiasParam = "LODBias";
		public static readonly string RenderingLODMaxLevelParam = "LODMaxLevel";
		public static readonly string RenderingForceAnisoParam = "ForceAniso";

		public static readonly string PostProcessingSetting = "PostProcessing";
		public static readonly string PostProcessingBloomEnabledParam = "BloomEnabled";
		public static readonly string PostProcessingChromaticAberrationEnabledParam = "ChromaticAberrationEnabled";
		public static readonly string PostProcessingFilmGrainEnabledParam = "FilmGrainEnabled";
		public static readonly string PostProcessingDepthOfFieldEnabledParam = "DepthOfFieldEnabled";
		public static readonly string PostProcessingMotionBlurEnabledParam = "MotionBlurEnabled";
		public static readonly string PostProcessingPaniniProjectionEnabledParam = "PaniniProjectionEnabled";
		public static readonly string PostProcessingShadowsMidtonesHighlightsEnabledParam = "ShadowsMidtonesHighlightsEnabled";
		public static readonly string PostProcessingTonemappingEnabledParam = "TonemappingEnabled";
		public static readonly string PostProcessingVignetteEnabledParam = "VignetteEnabled";
		public static readonly string PostProcessingColorAdjustmentsEnabledParam = "ColorAdjustmentsEnabled";
		public static readonly string PostProcessingColorCurvesEnabledParam = "ColorCurvesEnabled";

		public static readonly string OutlinesSetting = "Outlines";
		public static readonly string OutlinesBaseLayerMipBiasParam = "BaseLayerMipBias";
		public static readonly string OutlinesFrontEndMipBiasParam = "FrontEndMipBias";
		public static readonly string OutlinesBaseLayerMipClampParam = "BaseLayerMipClamp";
		public static readonly string OutlinesFrontEndMipClampParam = "FrontEndMipClamp";

		public static readonly string ShadowsSetting = "Shadows";
		public static readonly string ShadowsDropShadowsEnabledParam = "DropShadowsEnabled";
		public static readonly string ShadowsDynamicShadowsEnabledParam = "DynamicShadowsEnabled";
		public static readonly string ShadowsDynamicShadowsDistanceModifierParam = "DynamicShadowsDistanceModifier";
		public static readonly string ShadowsDynamicShadowsResolutionParam = "DynamicShadowsResolution";
		public static readonly string ShadowsDynamicShadowsCascadesParam = "DynamicShadowsCascades";

		public static readonly string CullingSetting = "Culling";
		public static readonly string CullingNearDistParam = "NearDist";
		public static readonly string CullingMidDistParam = "MidDist";
		public static readonly string CullingFarDistParam = "FarDist";
		public static readonly string CullingWheelDistParam = "WheelDist";
		public static readonly string CullingSteeringWheelDistParam = "SteeringWheelDist";
		public static readonly string CullingAntennaDistParam = "AntennaDist";

		public static readonly string VFXSetting = "VFX";
		public static readonly string VFXDriftEnabledParam = "DriftEnabled";
		public static readonly string VFXKickupEnabledParam = "KickupEnabled";
		public static readonly string VFXTyreSmokeEnabledParam = "TyreSmokeEnabled";

		public static readonly string DebugSetting = "Debug";
		public static readonly string DebugHideCharactersParam = "HideCharacters";
		public static readonly string DebugCMNearClipParam = "CMNearClip";
		public static readonly string DebugCMFarClipParam = "CMFarClip";

		public static readonly string AudioSetting = "Audio";
		public static readonly string FullPlayerEngine = "FullPlayerEngine";
		public static readonly string VoiceOver = "VoiceOver";
		public static readonly string AIVoiceOver = "AIVoiceOver";
		public static readonly string Terrain = "Terrain";
		public static readonly string AIEngines = "AIEngines";
		public static readonly string Collisions = "Collisions";
		public static readonly string Reverbs = "Reverbs";
		public static readonly string Ambiences = "Ambiences";
		public static readonly string Weapons = "Weapons";
		public static readonly string SOS = "SOS";
		public static readonly string MapSounds = "MapSounds";
		public static readonly string NoSounds = "NoSounds";

		private const string NearCullingLayer = "NearCulling";
		private const string MidCullingLayer = "MidCulling";
		private const string FarCullingLayer = "FarCulling";
		private const string NearOutlineCullingLayer = "NearOutlineCulling";
		private const string MidOutlineCullingLayer = "MidOutlineCulling";
		private const string WheelsLayer = "Wheels";
		private const string SteeringWheelLayer = "SteeringWheel";
		private const string AntennaLayer = "Antenna";
		private const int MaxTextureQuality = 3;

		private static readonly int[] BackgroundLoadingPriorityMap = new int[]
		{
			(int)ThreadPriority.Low,
			(int)ThreadPriority.BelowNormal,
			(int)ThreadPriority.Normal,
			(int)ThreadPriority.High
		};

		private static readonly MethodInfo SetPPAATypeMethod = typeof(CameraManager).GetMethod(
			"SetPPAAType",
			BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo UpdateLayerSettingsMethod = typeof(CameraManager).GetMethod(
			"UpdateLayerSettings",
			BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

		private QualitySettings _qualitySettings;
		private int _qualityLevel;
		private string _deviceSpecs;
		private CameraManager _cameraManager;
		private Camera _clearCamera;
		private int _ppAAType;
		private float _nearDist;
		private float _midDist;
		private float _farDist;
		private float _wheelDist;
		private float _steeringWheelDist;
		private float _antennaDist;
		private int _asyncUploadTimeSlice;
		private int _boostAsyncUploadTimeSlice;
		private int _backgroundLoadingPriority;
		private int _boostBackgroundLoadingPriority;
		private float _frontEndOutlineMipClamp;
		private float _baseLayerOutlineMipClamp;
		private bool _usingBaseLayerSettings;
		private int _sleepSuspenders;
		private int _nativeScreenWidth;
		private int _nativeScreenHeight;
		private int _currentResolutionWidth;
		private int _currentResolutionHeight;
		private bool _dropShadowsEnabled;
		private bool _cachedSupportsHDR;
		private ColorGradingMode _cachedGradingMode;
		private float _cachedDynamicShadowDistance;
		private int _cachedDynamicShadowCascadeCount;
		private AnisotropicFiltering _cachedAnisotropicFiltering;
		private int _cachedAsyncUploadTimeSlice;
		private FieldInfo _mainLightShadowmapResolutionFieldInfo;
		private List<ScriptableRendererFeature> _rendererFeatures;
		private OutlineFeature _outlineFeature;

		private readonly Dictionary<string, List<KeyValuePair<Action, Action<string>>>> _compatActionCallbacks =
			new Dictionary<string, List<KeyValuePair<Action, Action<string>>>>();

		public static bool DebugHideCharacters;

		public int NativeResolutionWidth => _nativeScreenWidth;
		public int NativeResolutionHeight => _nativeScreenHeight;
		public int CurrentResolutionWidth => _currentResolutionWidth;
		public int CurrentResolutionHeight => _currentResolutionHeight;
		public bool DropShadowsEnabled => _dropShadowsEnabled;

		public AtlasQualitySettings()
		{
			_qualityLevel = QualitySettings.InvalidQualityLevel;
			_asyncUploadTimeSlice = 2;
			_boostAsyncUploadTimeSlice = 10;
			_boostBackgroundLoadingPriority = 3;
			_dropShadowsEnabled = true;
		}

		public IEnumerator Init(int forceQualitySetting = -1)
		{
			_nativeScreenWidth = Screen.currentResolution.width;
			_nativeScreenHeight = Screen.currentResolution.height;
			_currentResolutionWidth = _nativeScreenWidth;
			_currentResolutionHeight = _nativeScreenHeight;

			_qualitySettings = new QualitySettings();
			_qualitySettings.Init();

			DeviceQualitySettings deviceQualitySettings = new DeviceQualitySettings();
			deviceQualitySettings.Init();

			_deviceSpecs = DeviceQualitySettings.GenerateDeviceSpecsString();

			string qualitySettingsPath = Application.streamingAssetsPath + QualitySettingsConfigFile;
			string qualitySettingsFileData = null;
			yield return ReadConfigFile(qualitySettingsPath, data => qualitySettingsFileData = data);
			if (!string.IsNullOrEmpty(qualitySettingsFileData))
			{
				_qualitySettings.LoadFromConfigFileString(qualitySettingsFileData);
			}

			string deviceSettingsPath = Application.streamingAssetsPath + DeviceQualitySettingsConfigFile;
			string deviceSettingsFileData = null;
			yield return ReadConfigFile(deviceSettingsPath, data => deviceSettingsFileData = data);
			if (!string.IsNullOrEmpty(deviceSettingsFileData))
			{
				deviceQualitySettings.LoadFromConfigFileString(deviceSettingsFileData);
			}

			UniversalRenderPipelineAsset urpAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
			if (urpAsset != null)
			{
				_cachedSupportsHDR = urpAsset.supportsHDR;
				_cachedGradingMode = urpAsset.colorGradingMode;
				_cachedDynamicShadowDistance = urpAsset.shadowDistance;
				_cachedDynamicShadowCascadeCount = urpAsset.shadowCascadeCount;
				_mainLightShadowmapResolutionFieldInfo = typeof(UniversalRenderPipelineAsset).GetField(
					"m_MainLightShadowmapResolution",
					BindingFlags.Instance | BindingFlags.NonPublic);
				ScriptableRenderer renderer = urpAsset.scriptableRenderer;
				if (renderer != null)
				{
					PropertyInfo featuresProp = renderer.GetType().GetProperty(
						"rendererFeatures",
						BindingFlags.Instance | BindingFlags.NonPublic);
					if (featuresProp != null)
					{
						_rendererFeatures = featuresProp.GetValue(renderer) as List<ScriptableRendererFeature>;
					}
				}
			}

			_cachedAnisotropicFiltering = UnityEngine.QualitySettings.anisotropicFiltering;
			_cachedAsyncUploadTimeSlice = UnityEngine.QualitySettings.asyncUploadTimeSlice;
			_outlineFeature = GetRenderingFeature<OutlineFeature>();

			_qualitySettings.RegisterOnSettingChanged(LoadingSetting, ApplyLoadingSettings);
			_qualitySettings.RegisterOnSettingChanged(UpdateSetting, ApplyUpdateSettings);
			_qualitySettings.RegisterOnSettingChanged(RenderingSetting, ApplyRenderingSettings);
			_qualitySettings.RegisterOnSettingChanged(OutlinesSetting, ApplyOutlinesSettings);
			_qualitySettings.RegisterOnSettingChanged(ShadowsSetting, ApplyShadowSettings);
			_qualitySettings.RegisterOnSettingChanged(CullingSetting, ApplyCullingSettings);
			_qualitySettings.RegisterOnSettingChanged(DebugSetting, ApplyDebugSettings);

			int selectedQuality = 0;
			if (_qualitySettings.IsQualityLevelValid(forceQualitySetting))
			{
				selectedQuality = forceQualitySetting;
			}
			else if (deviceQualitySettings.TryGetParametersForDevice(out int detectedQuality))
			{
				selectedQuality = detectedQuality;
			}

			deviceQualitySettings.DeInit();

			_qualityLevel = selectedQuality;
			_qualitySettings.SetQualityLevel(_qualityLevel, false);

			ApplyLoadingSettings(LoadingSetting);
			ApplyUpdateSettings(UpdateSetting);
			ApplyRenderingSettings(RenderingSetting);
			ApplyOutlinesSettings(OutlinesSetting);
			ApplyShadowSettings(ShadowsSetting);
			ApplyCullingSettings(CullingSetting);
			ApplyDebugSettings(DebugSetting);
		}

		private static IEnumerator ReadConfigFile(string path, Action<string> onLoaded)
		{
			if (string.IsNullOrEmpty(path))
			{
				onLoaded?.Invoke(null);
				yield break;
			}

			if (path.Contains("://"))
			{
				using (UnityWebRequest request = UnityWebRequest.Get(path))
				{
					yield return request.SendWebRequest();
					if (request.result == UnityWebRequest.Result.Success)
					{
						onLoaded?.Invoke(request.downloadHandler.text);
					}
					else
					{
						onLoaded?.Invoke(null);
					}
				}
				yield break;
			}

			if (File.Exists(path))
			{
				try
				{
					onLoaded?.Invoke(File.ReadAllText(path));
				}
				catch (Exception ex)
				{
					Debug.LogWarning("AtlasQualitySettings failed reading config '" + path + "': " + ex.Message);
					onLoaded?.Invoke(null);
				}
			}
			else
			{
				onLoaded?.Invoke(null);
			}
		}

		public void DeInit()
		{
			if (_qualitySettings != null)
			{
				_qualitySettings.UnRegisterOnSettingChanged(LoadingSetting, ApplyLoadingSettings);
				_qualitySettings.UnRegisterOnSettingChanged(UpdateSetting, ApplyUpdateSettings);
				_qualitySettings.UnRegisterOnSettingChanged(RenderingSetting, ApplyRenderingSettings);
				_qualitySettings.UnRegisterOnSettingChanged(OutlinesSetting, ApplyOutlinesSettings);
				_qualitySettings.UnRegisterOnSettingChanged(ShadowsSetting, ApplyShadowSettings);
				_qualitySettings.UnRegisterOnSettingChanged(CullingSetting, ApplyCullingSettings);
				_qualitySettings.UnRegisterOnSettingChanged(DebugSetting, ApplyDebugSettings);
				_qualitySettings.DeInit();
				_qualitySettings = null;
			}

			_compatActionCallbacks.Clear();
			_cameraManager = null;
			_clearCamera = null;
			_qualityLevel = QualitySettings.InvalidQualityLevel;

			UniversalRenderPipelineAsset urpAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
			if (urpAsset != null)
			{
				urpAsset.supportsHDR = _cachedSupportsHDR;
				urpAsset.colorGradingMode = _cachedGradingMode;
				urpAsset.shadowDistance = _cachedDynamicShadowDistance;
				urpAsset.shadowCascadeCount = _cachedDynamicShadowCascadeCount;
			}

			UnityEngine.QualitySettings.anisotropicFiltering = _cachedAnisotropicFiltering;
			UnityEngine.QualitySettings.asyncUploadTimeSlice = _cachedAsyncUploadTimeSlice;
		}

		public void SetBaseLayerSettings()
		{
			_usingBaseLayerSettings = true;
			SetMipClampSettings();
		}

		public void SetFrontEndSettings()
		{
			_usingBaseLayerSettings = false;
			SetMipClampSettings();
		}

		private void SetMipClampSettings()
		{
			if (_outlineFeature != null && _outlineFeature.settings != null)
			{
				_outlineFeature.settings.mipClamp = _usingBaseLayerSettings
					? _baseLayerOutlineMipClamp
					: _frontEndOutlineMipClamp;
			}
		}

		public static void BeginBoostLoadingBeforeSettingsLoaded()
		{
			UnityEngine.QualitySettings.asyncUploadTimeSlice = 10;
			SetBackgroundLoadingPriority(3);
		}

		private static void SetBackgroundLoadingPriority(int priority)
		{
			if (priority < 0 || priority >= BackgroundLoadingPriorityMap.Length)
			{
				priority = 0;
			}
			Application.backgroundLoadingPriority = (ThreadPriority)BackgroundLoadingPriorityMap[priority];
		}

		public void BeginBoostLoading()
		{
			UnityEngine.QualitySettings.asyncUploadTimeSlice = _boostAsyncUploadTimeSlice;
			SetBackgroundLoadingPriority(_boostBackgroundLoadingPriority);
		}

		public void EndBoostLoading()
		{
			UnityEngine.QualitySettings.asyncUploadTimeSlice = _asyncUploadTimeSlice;
			SetBackgroundLoadingPriority(_backgroundLoadingPriority);
		}

		public void BeginSuspendDeviceSleep()
		{
			if (_sleepSuspenders == 0)
			{
				SetSuspendDeviceSleep(true);
			}
			_sleepSuspenders++;
		}

		private void SetSuspendDeviceSleep(bool suspendSleep)
		{
			Screen.sleepTimeout = suspendSleep ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
		}

		public void EndSuspendDeviceSleep()
		{
			_sleepSuspenders--;
			if (_sleepSuspenders == 0)
			{
				SetSuspendDeviceSleep(false);
			}
		}

		public void RegisterOnSettingChanged(string settingName, Action<string> action)
		{
			_qualitySettings?.RegisterOnSettingChanged(settingName, action);
		}

		public void RegisterOnSettingChanged(string settingName, Action action)
		{
			if (action == null || _qualitySettings == null)
			{
				return;
			}

			Action<string> wrapper = _ => action();
			if (!_compatActionCallbacks.TryGetValue(settingName, out List<KeyValuePair<Action, Action<string>>> list))
			{
				list = new List<KeyValuePair<Action, Action<string>>>();
				_compatActionCallbacks[settingName] = list;
			}
			list.Add(new KeyValuePair<Action, Action<string>>(action, wrapper));
			_qualitySettings.RegisterOnSettingChanged(settingName, wrapper);
		}

		public void UnRegisterOnSettingChanged(string settingName, Action<string> action)
		{
			_qualitySettings?.UnRegisterOnSettingChanged(settingName, action);
		}

		public void UnRegisterOnSettingChanged(string settingName, Action action)
		{
			if (action == null || _qualitySettings == null)
			{
				return;
			}

			if (_compatActionCallbacks.TryGetValue(settingName, out List<KeyValuePair<Action, Action<string>>> list))
			{
				for (int i = list.Count - 1; i >= 0; i--)
				{
					if (list[i].Key == action)
					{
						_qualitySettings.UnRegisterOnSettingChanged(settingName, list[i].Value);
						list.RemoveAt(i);
					}
				}
			}
		}

		public void ApplyLoadingSettings(string settingName)
		{
			if (_qualitySettings == null)
			{
				return;
			}

			_qualitySettings.TryGetIntParameter(LoadingSetting, LoadingAsyncUploadTimeSliceParam, ref _asyncUploadTimeSlice);
			_qualitySettings.TryGetIntParameter(LoadingSetting, LoadingBoostAsyncUploadTimeSliceParam, ref _boostAsyncUploadTimeSlice);
			_qualitySettings.TryGetIntParameter(LoadingSetting, LoadingBackgroundLoadingPriorityParam, ref _backgroundLoadingPriority);
			_qualitySettings.TryGetIntParameter(LoadingSetting, LoadingBoostBackgroundLoadingPriorityParam, ref _boostBackgroundLoadingPriority);

			UnityEngine.QualitySettings.asyncUploadTimeSlice = _asyncUploadTimeSlice;
			SetBackgroundLoadingPriority(_backgroundLoadingPriority);
		}

		public void ApplyUpdateSettings(string settingName)
		{
			if (_qualitySettings == null)
			{
				return;
			}

			int targetFPS = 60;
			int vSyncCount = 1;
			_qualitySettings.TryGetIntParameter(UpdateSetting, UpdateTargetFPSParam, ref targetFPS);
			_qualitySettings.TryGetIntParameter(UpdateSetting, UpdateVSyncCountParam, ref vSyncCount);
			Application.targetFrameRate = targetFPS;
			UnityEngine.QualitySettings.vSyncCount = vSyncCount;
		}

		public void ApplyRenderingSettings(string settingName)
		{
			UniversalRenderPipelineAsset urpAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;

			bool nativeScalingEnabled = false;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetBoolParameter(RenderingSetting, RenderingNativeScalingEnabledParam, ref nativeScalingEnabled);
			}

			float nativeFactorOverride = 1f;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetFloatParameter(RenderingSetting, RenderingNativeScalingFactorOverrideParam, ref nativeFactorOverride);
			}

			int width = _nativeScreenWidth;
			int height = _nativeScreenHeight;

			if (nativeScalingEnabled)
			{
				if (nativeFactorOverride > 0f)
				{
					width = Mathf.Max(1, (int)Mathf.Abs(nativeFactorOverride * _nativeScreenWidth));
					height = Mathf.Max(1, (int)Mathf.Abs(nativeFactorOverride * _nativeScreenHeight));
				}
				else
				{
					int maxPixels = int.MaxValue;
					if (_qualitySettings != null)
					{
						_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingNativeScalingMaxPixelsParam, ref maxPixels);
					}

					string deviceModel = SystemInfo.deviceModel;
					if (deviceModel != null && (deviceModel.Equals("iPhone9,2") || deviceModel.Equals("iPhone9,4")))
					{
						maxPixels = 1000500;
					}

					if (_nativeScreenWidth * _nativeScreenHeight > maxPixels)
					{
						int pct = 99;
						while (pct > 0)
						{
							width = Mathf.RoundToInt((pct / 100f) * _nativeScreenWidth);
							height = Mathf.RoundToInt((pct / 100f) * _nativeScreenHeight);
							if (width * height <= maxPixels)
							{
								break;
							}
							pct--;
						}
					}
				}
			}

			if (width > 0 && height > 0)
			{
				Screen.SetResolution(width, height, true);
				_currentResolutionWidth = width;
				_currentResolutionHeight = height;
			}

			bool sceneScalingEnabled = false;
			int sceneMaxWidth = 256;
			int sceneMaxHeight = 256;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetBoolParameter(RenderingSetting, RenderingSceneScalingEnabledParam, ref sceneScalingEnabled);
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingSceneScalingMaxWidthParam, ref sceneMaxWidth);
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingSceneScalingMaxHeightParam, ref sceneMaxHeight);
			}

			float scale = 1f;
			if (sceneScalingEnabled && _currentResolutionWidth > 0 && _currentResolutionHeight > 0)
			{
				float wScale = (float)sceneMaxWidth / _currentResolutionWidth;
				float hScale = (float)sceneMaxHeight / _currentResolutionHeight;
				if (wScale < 1f || hScale < 1f)
				{
					scale = Mathf.Min(wScale, hScale);
				}
			}

			float renderScale = Mathf.Abs(1f - scale) >= 0.01f ? scale : 1f;

			int msaaCount = 1;
			bool hdrEnabled = false;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingMSAACountParam, ref msaaCount);
				_qualitySettings.TryGetBoolParameter(RenderingSetting, RenderingHDREnabledParam, ref hdrEnabled);
			}

			if (urpAsset != null)
			{
				urpAsset.renderScale = renderScale;
				urpAsset.msaaSampleCount = msaaCount;
				urpAsset.supportsHDR = hdrEnabled;
				urpAsset.colorGradingMode = hdrEnabled ? ColorGradingMode.HighDynamicRange : ColorGradingMode.LowDynamicRange;
			}

			int textureQuality = MaxTextureQuality;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingTextureQualityParam, ref textureQuality);
			}
			int targetTextureLimit = Mathf.Clamp(MaxTextureQuality - textureQuality, 0, MaxTextureQuality);
			if (UnityEngine.QualitySettings.masterTextureLimit != targetTextureLimit)
			{
				UnityEngine.QualitySettings.masterTextureLimit = targetTextureLimit;
			}

			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingPPAATypeParam, ref _ppAAType);
			}

			UpdateCameraSetings();

			float lodBias = 1f;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetFloatParameter(RenderingSetting, RenderingLODBiasParam, ref lodBias);
			}
			UnityEngine.QualitySettings.lodBias = lodBias;

			int lodMaxLevel = 0;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingLODMaxLevelParam, ref lodMaxLevel);
			}
			UnityEngine.QualitySettings.maximumLODLevel = lodMaxLevel;

			bool forceAniso = false;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetBoolParameter(RenderingSetting, RenderingForceAnisoParam, ref forceAniso);
			}
			UnityEngine.QualitySettings.anisotropicFiltering = forceAniso
				? AnisotropicFiltering.ForceEnable
				: AnisotropicFiltering.Enable;

			UpdateClearCameraSettings();
		}

		public void ApplyOutlinesSettings(string settingName)
		{
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetFloatParameter(OutlinesSetting, OutlinesBaseLayerMipClampParam, ref _baseLayerOutlineMipClamp);
				_qualitySettings.TryGetFloatParameter(OutlinesSetting, OutlinesFrontEndMipClampParam, ref _frontEndOutlineMipClamp);
			}
			SetMipClampSettings();
		}

		public void ApplyShadowSettings(string settingName)
		{
			bool dynamicShadowsEnabled = true;
			float distanceModifier = 1f;
			int resolution = 2048;
			int cascades = 4;

			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetBoolParameter(ShadowsSetting, ShadowsDropShadowsEnabledParam, ref _dropShadowsEnabled);
				_qualitySettings.TryGetBoolParameter(ShadowsSetting, ShadowsDynamicShadowsEnabledParam, ref dynamicShadowsEnabled);
				_qualitySettings.TryGetFloatParameter(ShadowsSetting, ShadowsDynamicShadowsDistanceModifierParam, ref distanceModifier);
				_qualitySettings.TryGetIntParameter(ShadowsSetting, ShadowsDynamicShadowsResolutionParam, ref resolution);
				_qualitySettings.TryGetIntParameter(ShadowsSetting, ShadowsDynamicShadowsCascadesParam, ref cascades);
			}

			UniversalRenderPipelineAsset urpAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
			if (urpAsset != null)
			{
				float effectiveModifier = dynamicShadowsEnabled ? distanceModifier : 0f;
				urpAsset.shadowDistance = effectiveModifier * _cachedDynamicShadowDistance;
				if (_mainLightShadowmapResolutionFieldInfo != null)
				{
					object enumVal = _mainLightShadowmapResolutionFieldInfo.FieldType.IsEnum
						? Enum.ToObject(_mainLightShadowmapResolutionFieldInfo.FieldType, resolution)
						: resolution;
					_mainLightShadowmapResolutionFieldInfo.SetValue(urpAsset, enumVal);
				}
				urpAsset.shadowCascadeCount = Mathf.Clamp(cascades, 1, 4);
			}
		}

		public void ApplyCullingSettings(string settingName)
		{
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingNearDistParam, ref _nearDist);
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingMidDistParam, ref _midDist);
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingFarDistParam, ref _farDist);
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingWheelDistParam, ref _wheelDist);
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingSteeringWheelDistParam, ref _steeringWheelDist);
				_qualitySettings.TryGetFloatParameter(CullingSetting, CullingAntennaDistParam, ref _antennaDist);
			}

			UpdateCameraSetings();
		}

		public void ApplyDebugSettings(string settingName)
		{
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetBoolParameter(DebugSetting, DebugHideCharactersParam, ref DebugHideCharacters);
			}
		}

		public void SetDrawOutlinesAfterTransparencyPass(bool enabled, bool forceNewSetup)
		{
			if (_outlineFeature != null && _outlineFeature.settings != null)
			{
				_outlineFeature.settings.afterTransparencyPass = enabled;
			}
		}

		public string CreateSettingsString()
		{
			return _qualitySettings != null ? _qualitySettings.CreateSettingsString() : string.Empty;
		}

		public void SetCameraManager(CameraManager cameraManager)
		{
			_cameraManager = cameraManager;
			if (_cameraManager == null)
			{
				return;
			}

			_clearCamera = _cameraManager.NullCamera;
			UpdateCameraSetings();
			UpdateClearCameraSettings();
		}

		private T GetRenderingFeature<T>() where T : ScriptableRendererFeature
		{
			if (_rendererFeatures == null)
			{
				return null;
			}

			for (int i = 0; i < _rendererFeatures.Count; i++)
			{
				if (_rendererFeatures[i] is T typed)
				{
					return typed;
				}
			}

			return null;
		}

		private void UpdateCameraSetings()
		{
			if (_cameraManager == null)
			{
				return;
			}

			if (SetPPAATypeMethod != null)
			{
				SetPPAATypeMethod.Invoke(_cameraManager, new object[] { _ppAAType, false });
			}

			UpdateCameraLayerSetting(NearCullingLayer, _nearDist, false);
			UpdateCameraLayerSetting(MidCullingLayer, _midDist, false);
			UpdateCameraLayerSetting(FarCullingLayer, _farDist, false);
			UpdateCameraLayerSetting(NearOutlineCullingLayer, _nearDist, false);
			UpdateCameraLayerSetting(MidOutlineCullingLayer, _midDist, false);
			UpdateCameraLayerSetting(WheelsLayer, _wheelDist, false);
			UpdateCameraLayerSetting(SteeringWheelLayer, _steeringWheelDist, false);
			UpdateCameraLayerSetting(AntennaLayer, _antennaDist, true);
		}

		private void UpdateCameraLayerSetting(string layerName, float distance, bool applyNow)
		{
			if (UpdateLayerSettingsMethod != null)
			{
				UpdateLayerSettingsMethod.Invoke(_cameraManager, new object[] { layerName, distance, applyNow });
				return;
			}

			Camera cam = _cameraManager.ActiveCamera;
			if (cam == null)
			{
				return;
			}

			int layer = LayerMask.NameToLayer(layerName);
			if (layer >= 0 && layer < 32)
			{
				float[] distances = cam.layerCullDistances;
				distances[layer] = distance;
				if (applyNow)
				{
					cam.layerCullDistances = distances;
				}
			}
		}

		private void UpdateClearCameraSettings()
		{
			if (_clearCamera == null)
			{
				return;
			}

			int clearMode = 0;
			if (_qualitySettings != null)
			{
				_qualitySettings.TryGetIntParameter(RenderingSetting, RenderingClearModeParam, ref clearMode);
			}

			_clearCamera.backgroundColor = Color.black;
			if (clearMode == 2)
			{
				_clearCamera.clearFlags = CameraClearFlags.SolidColor;
				_clearCamera.backgroundColor = Color.magenta;
			}
			else if (clearMode == 1)
			{
				_clearCamera.clearFlags = CameraClearFlags.SolidColor;
			}
			else if (clearMode == 0)
			{
				_clearCamera.clearFlags = CameraClearFlags.Nothing;
			}
		}

		public bool TrySetQualityLevel(int qualityLevel, bool notifyOnlyChanged)
		{
			if (_qualitySettings == null || !_qualitySettings.IsQualityLevelValid(qualityLevel))
			{
				return false;
			}

			_qualityLevel = qualityLevel;
			_qualitySettings.SetQualityLevel(_qualityLevel, notifyOnlyChanged);
			return true;
		}

		public int GetQualityLevel()
		{
			return _qualityLevel;
		}

		public bool TryGetFloatParameter(string settingName, string parameterName, ref float refValue)
		{
			return _qualitySettings != null && _qualitySettings.TryGetFloatParameter(settingName, parameterName, ref refValue);
		}

		public bool TryGetIntParameter(string settingName, string parameterName, ref int refValue)
		{
			return _qualitySettings != null && _qualitySettings.TryGetIntParameter(settingName, parameterName, ref refValue);
		}

		public bool TryGetBoolParameter(string settingName, string parameterName, ref bool refValue)
		{
			return _qualitySettings != null && _qualitySettings.TryGetBoolParameter(settingName, parameterName, ref refValue);
		}
	}
}
