using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Core.Settings
{
	public class DeviceQualitySettings
	{
		private class DeviceSpec
		{
			public List<string> FamilyList;
			public List<string> ProcessorTypeList;
			public List<string> GraphicsDeviceList;
			public List<string> DeviceModelList;
			public int MinMemoryMB;
			public int MaxMemoryMB;
			public int QualitySettings;
		}

		private const string CommentStart = "#";
		private const string DeviceSectionName = "Device";
		private const string FamilyParameterName = "Family";
		private const string ProcessorTypeParameterName = "ProcessorType";
		private const string GraphicsDeviceParameterName = "GraphicsDevice";
		private const string MinMemoryMBParameterName = "MinMemoryMB";
		private const string MaxMemoryMBParameterName = "MaxMemoryMB";
		private const string QualitySettingsParameterName = "QualitySetting";
		private const string DeviceModelParameterName = "DeviceModel";
		private const int MaxQualitySetting = 2;

		private List<DeviceSpec> _deviceSpecs;

		public void Init()
		{
			_deviceSpecs = new List<DeviceSpec>();
		}

		public void DeInit()
		{
			_deviceSpecs = null;
		}

		private static void GetDeviceInfo(out List<KeyValuePair<string, string>> deviceDetails)
		{
			deviceDetails = new List<KeyValuePair<string, string>>();
			deviceDetails.Add(new KeyValuePair<string, string>("System mem(MB)", SystemInfo.systemMemorySize.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics mem (MB)", SystemInfo.graphicsMemorySize.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics vendor", SystemInfo.graphicsDeviceVendor));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics device type", SystemInfo.graphicsDeviceType.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics device version", SystemInfo.graphicsDeviceVersion));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics device name", SystemInfo.graphicsDeviceName));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics device ID", SystemInfo.graphicsDeviceID.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Graphics shader level", SystemInfo.graphicsShaderLevel.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Max texture size", SystemInfo.maxTextureSize.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Device type", SystemInfo.deviceType.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Device model", SystemInfo.deviceModel));
			deviceDetails.Add(new KeyValuePair<string, string>("OS", SystemInfo.operatingSystem));
			deviceDetails.Add(new KeyValuePair<string, string>("OS family", SystemInfo.operatingSystemFamily.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Processor type", SystemInfo.processorType));
			deviceDetails.Add(new KeyValuePair<string, string>("Processor count", SystemInfo.processorCount.ToString()));
			deviceDetails.Add(new KeyValuePair<string, string>("Resolution", Screen.width.ToString() + " x " + Screen.height.ToString()));
		}

		public static void GetDeviceInfoCsv(out StringBuilder deviceInfo)
		{
			GetDeviceInfo(out List<KeyValuePair<string, string>> details);
			deviceInfo = new StringBuilder(1024);
			foreach (KeyValuePair<string, string> kv in details)
			{
				deviceInfo.Append(string.Format("{0},\"{1}\"\n", kv.Key, kv.Value));
			}
		}

		public static void LogDeviceSpecs()
		{
		}

		public static string GenerateDeviceSpecsString()
		{
			StringBuilder sb = new StringBuilder(2048);
			GetDeviceInfo(out List<KeyValuePair<string, string>> details);
			foreach (KeyValuePair<string, string> kv in details)
			{
				sb.Append(string.Format("{0}: {1}\n", kv.Key, kv.Value));
			}
			return sb.ToString();
		}

		public bool TryGetParametersForDevice(out int outQualitySettings)
		{
			string family;
			if (Application.platform == RuntimePlatform.Android)
			{
				family = "Android";
			}
			else if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.tvOS)
			{
				family = "iOS";
			}
			else if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
			{
				family = "macOS";
			}
			else
			{
				family = SystemInfo.operatingSystemFamily.ToString();
			}

			return TryGetParametersForDevice(
				family,
				SystemInfo.processorType ?? string.Empty,
				SystemInfo.graphicsDeviceName ?? string.Empty,
				SystemInfo.deviceModel ?? string.Empty,
				SystemInfo.systemMemorySize,
				out outQualitySettings);
		}

		public bool TryGetParametersForDevice(string family, string processorType, string graphicsDevice, string deviceModel, int memoryMB, out int outQualitySettings)
		{
			DeviceSpec matchedSpec = null;
			if (_deviceSpecs != null)
			{
				foreach (DeviceSpec spec in _deviceSpecs)
				{
					if (spec == null)
					{
						continue;
					}
					bool matches = true;
					if (spec.FamilyList.Count > 0)
					{
						matches &= IsAnyStringIn(spec.FamilyList, family);
					}
					if (spec.ProcessorTypeList.Count > 0)
					{
						matches &= IsAnyStringIn(spec.ProcessorTypeList, processorType);
					}
					if (spec.GraphicsDeviceList.Count > 0)
					{
						matches &= IsAnyStringIn(spec.GraphicsDeviceList, graphicsDevice);
					}
					if (spec.DeviceModelList.Count > 0)
					{
						matches &= IsAnyRegexIn(spec.DeviceModelList, deviceModel);
					}
					if (spec.MinMemoryMB > 0)
					{
						matches &= spec.MinMemoryMB <= memoryMB;
					}
					if (spec.MaxMemoryMB > 0)
					{
						matches &= memoryMB <= spec.MaxMemoryMB;
					}
					if (matches)
					{
						matchedSpec = spec;
					}
				}
			}
			outQualitySettings = matchedSpec != null ? matchedSpec.QualitySettings : MaxQualitySetting;
			return matchedSpec != null;
		}

		public void LoadFromConfigFileString(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return;
			}
			if (_deviceSpecs == null)
			{
				_deviceSpecs = new List<DeviceSpec>();
			}
			using (StringReader reader = new StringReader(data))
			{
				DeviceSpec currentSpec = null;
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					string trimmedLine = line.Trim();
					if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith(CommentStart, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (TryGetSection(trimmedLine, out string sectionName))
					{
						if (sectionName == DeviceSectionName)
						{
							currentSpec = new DeviceSpec
							{
								FamilyList = new List<string>(),
								ProcessorTypeList = new List<string>(),
								GraphicsDeviceList = new List<string>(),
								DeviceModelList = new List<string>()
							};
							_deviceSpecs.Add(currentSpec);
						}
						else
						{
							currentSpec = null;
						}
					}
					else if (currentSpec != null && TryGetParameterKeyAndValue(trimmedLine, out string key, out string val))
					{
						if (string.Equals(key, FamilyParameterName, StringComparison.OrdinalIgnoreCase))
						{
							currentSpec.FamilyList.Add(val);
						}
						else if (string.Equals(key, ProcessorTypeParameterName, StringComparison.OrdinalIgnoreCase))
						{
							currentSpec.ProcessorTypeList.Add(val);
						}
						else if (string.Equals(key, GraphicsDeviceParameterName, StringComparison.OrdinalIgnoreCase))
						{
							currentSpec.GraphicsDeviceList.Add(val);
						}
						else if (string.Equals(key, MinMemoryMBParameterName, StringComparison.OrdinalIgnoreCase))
						{
							int.TryParse(val, out currentSpec.MinMemoryMB);
						}
						else if (string.Equals(key, MaxMemoryMBParameterName, StringComparison.OrdinalIgnoreCase))
						{
							int.TryParse(val, out currentSpec.MaxMemoryMB);
						}
						else if (string.Equals(key, QualitySettingsParameterName, StringComparison.OrdinalIgnoreCase))
						{
							int.TryParse(val, out currentSpec.QualitySettings);
						}
						else if (string.Equals(key, DeviceModelParameterName, StringComparison.OrdinalIgnoreCase))
						{
							currentSpec.DeviceModelList.Add(val);
						}
					}
				}
			}
		}

		private bool TryGetSection(string trimmedLine, out string outSectionName)
		{
			if (trimmedLine.StartsWith("[", StringComparison.OrdinalIgnoreCase) && trimmedLine.EndsWith("]", StringComparison.OrdinalIgnoreCase))
			{
				outSectionName = trimmedLine.Substring(1, trimmedLine.Length - 2);
				return true;
			}
			outSectionName = string.Empty;
			return false;
		}

		private bool TryGetParameterKeyAndValue(string value, out string outParameterKey, out string outParameterValue)
		{
			int eqIdx = value.IndexOf('=');
			if (eqIdx < 1 || eqIdx >= value.Length - 1)
			{
				outParameterKey = string.Empty;
				outParameterValue = string.Empty;
				return false;
			}
			outParameterKey = value.Substring(0, eqIdx).Trim();
			outParameterValue = value.Substring(eqIdx + 1).Trim();
			return true;
		}

		private bool IsAnyStringIn(List<string> isStringListEntry, string inString)
		{
			if (isStringListEntry == null || inString == null)
			{
				return false;
			}
			for (int i = 0; i < isStringListEntry.Count; i++)
			{
				if (inString.IndexOf(isStringListEntry[i], StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		private bool IsAnyRegexIn(List<string> isRegexListEntry, string inString)
		{
			if (isRegexListEntry == null || inString == null)
			{
				return false;
			}
			for (int i = 0; i < isRegexListEntry.Count; i++)
			{
				Regex regex = new Regex(isRegexListEntry[i], RegexOptions.IgnoreCase);
				if (regex.Match(inString).Success)
				{
					return true;
				}
			}
			return false;
		}
	}
}
