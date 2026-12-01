using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace Core.Settings
{
	public class QualitySettings
	{
		private class Setting
		{
			public string name;
			public List<Value> setValues;
			public List<Parameter> parameters;
			public SettingQuality[] qualityList;
			public event Action<string> onChangedEvent;

			public void OnChange()
			{
				onChangedEvent?.Invoke(name);
			}
		}

		private struct SettingQuality
		{
			public int level;
			public Value[] values;
		}

		public struct Parameter
		{
			public string name;
			public Value value;
			public float minValue;
			public float maxValue;
			public int decimalPlaces;
			public List<float> validValues;
		}

		public struct Value
		{
			public float value;
			public bool isBool;
			public bool isInt;
		}

		private enum SectionType
		{
			None = 0,
			Setting = 1,
			SettingQuality = 2,
		}

		public const int InvalidQualityLevel = -1;
		public const int MinQualityLevel = 0;
		public const int MaxQualityLevelLevel = 4;
		private const int DefaultSettingCount = 10;
		private const string CommentStart = "#";
		private const char SettingQualityDelimiter = '@';
		private const char ParameterDetailDelimiter = '.';
		private const string ParameterMinDetail = "Min";
		private const string ParameterMaxDetail = "Max";
		private const string ParameterDecimalPlacesDetail = "DecimalPlaces";
		private const string ParameterValidValueDetail = "ValidValue";
		private const int MinFloatToStringDecimalPlaces = 1;
		private const int MaxFloatToStringDecimalPlaces = 4;
		private const int FloatToStringDecimalPlacesCount = 4;
		private static readonly string[] FloatToStringFormat = new string[]
		{
			"{0:0.0}",
			"{0:0.00}",
			"{0:0.000}",
			"{0:0.0000}",
		};
		private const NumberStyles IntNumberStyle = NumberStyles.Integer;
		private const NumberStyles FloatNumberStyle = NumberStyles.Float | NumberStyles.AllowThousands;

		private Dictionary<string, Setting> _settings;

		public void Init()
		{
			_settings = new Dictionary<string, Setting>(DefaultSettingCount);
		}

		public void DeInit()
		{
			if (_settings != null)
			{
				_settings.Clear();
				_settings = null;
			}
		}

		public void SetQualityLevel(int qualityLevel, bool notifyOnlyChanged)
		{
			if (!IsQualityLevelValid(qualityLevel) || _settings == null)
			{
				return;
			}
			foreach (Setting setting in _settings.Values)
			{
				bool changed = false;
				SettingQuality sq = setting.qualityList[qualityLevel];
				if (sq.values != null && setting.parameters != null)
				{
					for (int i = 0; i < setting.parameters.Count; i++)
					{
						Value newVal = sq.values[i];
						if (setting.setValues[i].value != newVal.value)
						{
							setting.setValues[i] = newVal;
							changed = true;
						}
					}
				}
				if (changed || !notifyOnlyChanged)
				{
					setting.OnChange();
				}
			}
		}

		public void LoadFromConfigFileString(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return;
			}
			if (_settings == null)
			{
				Init();
			}

			Setting currentSetting = null;
			SettingQuality currentSettingQuality = default(SettingQuality);
			SectionType currentSection = SectionType.None;

			using (StringReader reader = new StringReader(data))
			{
				string line;
				while ((line = reader.ReadLine()) != null)
				{
					string trimmedLine = line.Trim();
					if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith(CommentStart, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (TryGetSectionName(trimmedLine, out string sectionName))
					{
						if (TryGetSettingAndLevel(sectionName, out string settingName, out int level))
						{
							if (CreateSettingQuality(settingName, level, out currentSettingQuality))
							{
								currentSetting = _settings[settingName];
								currentSection = SectionType.SettingQuality;
							}
							else
							{
								currentSection = SectionType.None;
							}
						}
						else
						{
							currentSection = CreateNewSetting(sectionName, out currentSetting)
								? SectionType.Setting
								: SectionType.None;
						}
					}
					else if (currentSection == SectionType.Setting)
					{
						UpdateSettingParameter(trimmedLine, ref currentSetting);
					}
					else if (currentSection == SectionType.SettingQuality)
					{
						UpdateSettingQualityParameter(trimmedLine, ref currentSettingQuality, ref currentSetting);
					}
				}
			}

			foreach (Setting setting in _settings.Values)
			{
				int paramCount = setting.parameters.Count;
				for (int level = 0; level <= MaxQualityLevelLevel; level++)
				{
					if (setting.qualityList[level].values == null)
					{
						Value[] defaultVals = new Value[paramCount];
						for (int p = 0; p < paramCount; p++)
						{
							defaultVals[p] = setting.parameters[p].value;
						}
						setting.qualityList[level] = new SettingQuality
						{
							level = level,
							values = defaultVals
						};
					}
				}
				setting.setValues.Clear();
				for (int p = 0; p < paramCount; p++)
				{
					setting.setValues.Add(setting.parameters[p].value);
				}
			}
		}

		public void RegisterOnSettingChanged(string settingName, Action<string> action)
		{
			if (_settings != null && _settings.TryGetValue(settingName, out Setting setting))
			{
				setting.onChangedEvent += action;
			}
		}

		public void UnRegisterOnSettingChanged(string settingName, Action<string> action)
		{
			if (_settings != null && _settings.TryGetValue(settingName, out Setting setting))
			{
				setting.onChangedEvent -= action;
			}
		}

		public bool TryGetFloatParameter(string settingName, string parameterName, ref float refValue)
		{
			if (TryGetParameterAndSetValue(settingName, parameterName, out Parameter _, out Value val) && !val.isBool)
			{
				refValue = val.value;
				return true;
			}
			return false;
		}

		public bool TryGetIntParameter(string settingName, string parameterName, ref int refValue)
		{
			if (TryGetParameterAndSetValue(settingName, parameterName, out Parameter _, out Value val) && !val.isBool)
			{
				refValue = (int)val.value;
				return true;
			}
			return false;
		}

		public bool TryGetBoolParameter(string settingName, string parameterName, ref bool refValue)
		{
			if (TryGetParameterAndSetValue(settingName, parameterName, out Parameter _, out Value val) && val.isBool)
			{
				refValue = val.value > 0f;
				return true;
			}
			return false;
		}

		public bool TrySetBoolParameter(string settingName, string parameterName, bool boolValue)
		{
			return TrySetParameter(settingName, parameterName, new Value
			{
				value = boolValue ? 1f : 0f,
				isBool = true,
				isInt = false
			});
		}

		public bool TrySetFloatParameter(string settingName, string parameterName, float floatValue)
		{
			return TrySetParameter(settingName, parameterName, new Value
			{
				value = floatValue,
				isBool = false,
				isInt = false
			});
		}

		public bool TrySetIntParameter(string settingName, string parameterName, int intValue)
		{
			return TrySetParameter(settingName, parameterName, new Value
			{
				value = intValue,
				isBool = false,
				isInt = true
			});
		}

		public List<string> CreateSettingNamesList()
		{
			List<string> names = new List<string>();
			if (_settings != null)
			{
				foreach (Setting s in _settings.Values)
				{
					names.Add(s.name);
				}
			}
			return names;
		}

		public string CreateSettingsString()
		{
			StringBuilder sb = new StringBuilder(1024);
			if (_settings != null)
			{
				foreach (Setting setting in _settings.Values)
				{
					for (int i = 0; i < setting.parameters.Count; i++)
					{
						Parameter p = setting.parameters[i];
						sb.Append(p.name);
						sb.Append(": ");
						sb.Append(CreateValueStringFromParameter(ref p));
						sb.Append(" ");
					}
				}
			}
			return sb.ToString();
		}

		public static string CreateValueStringFromParameter(Parameter parameter)
		{
			return CreateValueStringFromParameterAndValue(ref parameter, parameter.value);
		}

		public static string CreateValueStringFromParameter(ref Parameter parameter)
		{
			return CreateValueStringFromParameterAndValue(ref parameter, parameter.value);
		}

		public static string CreateValueStringFromParameterAndValue(ref Parameter parameter, Value value)
		{
			if (value.isBool)
			{
				return value.value > 0f ? "True" : "False";
			}
			if (value.isInt)
			{
				return ((int)value.value).ToString();
			}
			return string.Format(GetFloatParameterStringFormatter(ref parameter), value.value);
		}

		public static string CreateValueStringFromParameterAndFloat(ref Parameter parameter, float value)
		{
			if (parameter.value.isBool)
			{
				return value > 0f ? "True" : "False";
			}
			if (parameter.value.isInt)
			{
				return ((int)value).ToString();
			}
			return string.Format(GetFloatParameterStringFormatter(ref parameter), value);
		}

		private static string GetFloatParameterStringFormatter(ref Parameter parameter)
		{
			int idx = Mathf.Clamp(parameter.decimalPlaces, MinFloatToStringDecimalPlaces, MaxFloatToStringDecimalPlaces) - 1;
			return FloatToStringFormat[idx];
		}

		public List<Parameter> CreateParameterList(string settingName)
		{
			if (_settings != null && _settings.TryGetValue(settingName, out Setting setting))
			{
				return new List<Parameter>(setting.parameters);
			}
			return new List<Parameter>();
		}

		public List<Value> CreateSetValueList(string settingName)
		{
			if (_settings != null && _settings.TryGetValue(settingName, out Setting setting))
			{
				return new List<Value>(setting.setValues);
			}
			return new List<Value>();
		}

		public bool DoesSettingExist(string settingName)
		{
			return _settings != null && _settings.ContainsKey(settingName);
		}

		public bool IsQualityLevelValid(int qualityLevel)
		{
			return qualityLevel >= MinQualityLevel && qualityLevel <= MaxQualityLevelLevel;
		}

		public bool TryGetParameterAndSetValue(string settingName, string parameterName, out Parameter outParameter, out Value outValue)
		{
			if (TryGetSettingAndParameterIndex(settingName, parameterName, out Setting setting, out int paramIndex))
			{
				outParameter = setting.parameters[paramIndex];
				outValue = setting.setValues[paramIndex];
				return true;
			}
			outParameter = default(Parameter);
			outValue = default(Value);
			return false;
		}

		private bool TryGetSettingAndParameter(string settingName, string parameterName, out Setting outSetting, out Parameter outParameter)
		{
			if (TryGetSettingAndParameterIndex(settingName, parameterName, out outSetting, out int paramIndex))
			{
				outParameter = outSetting.parameters[paramIndex];
				return true;
			}
			outSetting = null;
			outParameter = default(Parameter);
			return false;
		}

		private bool TryGetSettingAndParameterIndex(string settingName, string parameterName, out Setting outSetting, out int outParameterIndex)
		{
			if (_settings != null && _settings.TryGetValue(settingName, out outSetting))
			{
				int idx = FindParameterInList(parameterName, ref outSetting.parameters);
				if (idx >= 0)
				{
					outParameterIndex = idx;
					return true;
				}
			}
			outSetting = null;
			outParameterIndex = 0;
			return false;
		}

		private bool TrySetParameter(string settingName, string parameterName, Value value)
		{
			if (TryGetSettingAndParameterIndex(settingName, parameterName, out Setting setting, out int paramIndex))
			{
				if (setting.setValues[paramIndex].value == value.value)
				{
					return false;
				}
				setting.setValues[paramIndex] = value;
				setting.OnChange();
				return true;
			}
			return false;
		}

		private bool TryGetSectionName(string trimmedLine, out string outSectionName)
		{
			if (trimmedLine.StartsWith("[", StringComparison.OrdinalIgnoreCase) && trimmedLine.EndsWith("]", StringComparison.OrdinalIgnoreCase))
			{
				outSectionName = trimmedLine.Substring(1, trimmedLine.Length - 2);
				return true;
			}
			outSectionName = string.Empty;
			return false;
		}

		private bool TryGetSettingAndLevel(string sectionName, out string outSetting, out int outLevel)
		{
			int delimIdx = sectionName.IndexOf(SettingQualityDelimiter);
			if (delimIdx >= 0)
			{
				string setting = sectionName.Substring(0, delimIdx);
				string levelStr = sectionName.Substring(delimIdx + 1, sectionName.Length - delimIdx - 1);
				if (int.TryParse(levelStr, IntNumberStyle, CultureInfo.InvariantCulture, out outLevel))
				{
					outSetting = setting;
					return true;
				}
			}
			outLevel = 0;
			outSetting = string.Empty;
			return false;
		}

		private bool UpdateSettingParameter(string trimmedLine, ref Setting setting)
		{
			int eqIdx = trimmedLine.IndexOf('=');
			if (eqIdx < 0)
			{
				return false;
			}
			string left = trimmedLine.Substring(0, eqIdx).Trim();
			string right = trimmedLine.Substring(eqIdx + 1, trimmedLine.Length - eqIdx - 1).Trim();
			if (!TryParseValue(right, out Value parsedVal))
			{
				return false;
			}
			int dotIdx = left.IndexOf(ParameterDetailDelimiter);
			if (dotIdx < 0)
			{
				int idx = GetOrCreateParameterCopyFromList(left, ref setting.parameters, out Parameter p);
				p.value = parsedVal;
				setting.parameters[idx] = p;
				return true;
			}
			if (parsedVal.isBool)
			{
				return false;
			}
			string paramName = left.Substring(0, dotIdx);
			string detailName = left.Substring(dotIdx + 1, left.Length - dotIdx - 1);
			int pIdx = GetOrCreateParameterCopyFromList(paramName, ref setting.parameters, out Parameter param);
			if (detailName == ParameterMinDetail)
			{
				param.minValue = parsedVal.value;
			}
			else if (detailName == ParameterMaxDetail)
			{
				param.maxValue = parsedVal.value;
			}
			else if (detailName == ParameterDecimalPlacesDetail)
			{
				param.decimalPlaces = (int)parsedVal.value;
			}
			else if (detailName == ParameterValidValueDetail)
			{
				if (param.validValues == null)
				{
					param.validValues = new List<float>();
				}
				param.validValues.Add(parsedVal.value);
			}
			setting.parameters[pIdx] = param;
			return true;
		}

		private bool UpdateSettingQualityParameter(string trimmedLine, ref SettingQuality settingQuality, ref Setting setting)
		{
			int eqIdx = trimmedLine.IndexOf('=');
			if (eqIdx < 0)
			{
				return false;
			}
			string paramName = trimmedLine.Substring(0, eqIdx).Trim();
			string valStr = trimmedLine.Substring(eqIdx + 1, trimmedLine.Length - eqIdx - 1).Trim();
			if (!TryParseValue(valStr, out Value val))
			{
				return false;
			}
			int idx = FindParameterInList(paramName, ref setting.parameters);
			if (idx >= 0)
			{
				settingQuality.values[idx] = val;
			}
			return true;
		}

		private bool TryParseValue(string trimmedString, out Value outValue)
		{
			if (trimmedString.IndexOf('.') > 0)
			{
				if (float.TryParse(trimmedString, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out float floatVal))
				{
					outValue = new Value { value = floatVal, isBool = false, isInt = false };
					return true;
				}
			}
			if (int.TryParse(trimmedString, IntNumberStyle, CultureInfo.InvariantCulture, out int intVal))
			{
				outValue = new Value { value = intVal, isBool = false, isInt = true };
				return true;
			}
			if (bool.TryParse(trimmedString, out bool boolVal))
			{
				outValue = new Value { value = boolVal ? 1f : 0f, isBool = true, isInt = false };
				return true;
			}
			outValue = default(Value);
			return false;
		}

		private int GetOrCreateParameterCopyFromList(string parameterName, ref List<Parameter> parameterList, out Parameter outParameter)
		{
			int idx = FindParameterInList(parameterName, ref parameterList);
			if (idx < 0)
			{
				Parameter created = new Parameter
				{
					name = parameterName,
					decimalPlaces = 2
				};
				parameterList.Add(created);
				outParameter = created;
				return parameterList.Count - 1;
			}
			outParameter = parameterList[idx];
			return idx;
		}

		private int FindParameterInList(string parameterName, ref List<Parameter> parameterList)
		{
			for (int i = 0; i < parameterList.Count; i++)
			{
				if (parameterList[i].name == parameterName)
				{
					return i;
				}
			}
			return -1;
		}

		private bool CreateSettingQuality(string settingName, int qualityLevel, out SettingQuality outSettingQuality)
		{
			if (!IsQualityLevelValid(qualityLevel) || _settings == null || !_settings.TryGetValue(settingName, out Setting setting))
			{
				outSettingQuality = default(SettingQuality);
				return false;
			}
			Value[] vals = new Value[setting.parameters.Count];
			for (int i = 0; i < setting.parameters.Count; i++)
			{
				vals[i] = setting.parameters[i].value;
			}
			SettingQuality sq = new SettingQuality
			{
				level = qualityLevel,
				values = vals
			};
			setting.qualityList[qualityLevel] = sq;
			outSettingQuality = sq;
			return true;
		}

		private bool CreateNewSetting(string settingName, out Setting outSetting)
		{
			if (DoesSettingExist(settingName))
			{
				outSetting = null;
				return false;
			}
			outSetting = new Setting
			{
				name = settingName,
				setValues = new List<Value>(),
				parameters = new List<Parameter>(),
				qualityList = new SettingQuality[MaxQualityLevelLevel + 1]
			};
			_settings[settingName] = outSetting;
			return true;
		}
	}
}
