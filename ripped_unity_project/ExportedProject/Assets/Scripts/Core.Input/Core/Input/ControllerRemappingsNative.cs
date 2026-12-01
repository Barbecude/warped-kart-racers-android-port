using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Input
{
	public static class ControllerRemappingsNative
	{
		private delegate void InternalControllerMappingsChangedFunc();
		public delegate void OnControllerMappingsChanged(Dictionary<InputFamily, List<ControllerMapping>> mappings);

		public static event OnControllerMappingsChanged ControllerMappingsChanged;
		private static readonly Dictionary<InputFamily, List<ControllerMapping>> _mappings = new Dictionary<InputFamily, List<ControllerMapping>>();
		private static string _offlineMappingData = string.Empty;
		private static InternalControllerMappingsChangedFunc _callback;

		public static void Init()
		{
			ControllerRemapping_Init();
			ControllerRemapping_SetCallback(OnInternalControllerMappingsChanged);
			PollForUpdatedMappings();
		}

		public static void PollForUpdatedMappings()
		{
			string data = ControllerRemapping_GetDataCopy();
			if (!string.IsNullOrEmpty(data))
			{
				TryParseMappingsIntoDictionary(data, _mappings);
			}
		}

		public static void DeInit()
		{
			ControllerRemapping_SetCallback(null);
			ControllerRemapping_DeInit();
			_mappings.Clear();
		}

		[AOT.MonoPInvokeCallback(typeof(InternalControllerMappingsChangedFunc))]
		private static void OnInternalControllerMappingsChanged()
		{
			PollForUpdatedMappings();
			ControllerMappingsChanged?.Invoke(_mappings);
		}

		public static Dictionary<InputFamily, List<ControllerMapping>> GetCurrentMappings()
		{
			return _mappings;
		}

		public static RemappableControllerButton GetRemappedButton(InputFamily controllerType, RemappableControllerButton originalButton)
		{
			if (originalButton == RemappableControllerButton.NotSet)
			{
				return originalButton;
			}

			if (_mappings.TryGetValue(controllerType, out List<ControllerMapping> list) && list != null)
			{
				foreach (ControllerMapping mapping in list)
				{
					if (mapping.OriginalButton == originalButton)
					{
						return mapping.ChosenButton;
					}
				}
			}

			return originalButton;
		}

		public static void SetOfflineMappingData(string mappingString)
		{
			_offlineMappingData = mappingString ?? string.Empty;
			OnInternalControllerMappingsChanged();
		}

		private static bool TryParseMappingsIntoDictionary(string mappingString, Dictionary<InputFamily, List<ControllerMapping>> mappings)
		{
			mappings.Clear();
			if (string.IsNullOrEmpty(mappingString))
			{
				return false;
			}

			string[] sections = mappingString.Split(';');
			for (int i = 0; i < sections.Length; i++)
			{
				string section = sections[i];
				if (string.IsNullOrEmpty(section) || section.Length < 3)
				{
					continue;
				}

				InputFamily family = GetInputFamilyFromCode(section[0]);
				string body = section.Substring(2);
				string[] pairs = body.Split(',');
				List<ControllerMapping> list = new List<ControllerMapping>(pairs.Length);

				for (int j = 0; j < pairs.Length; j++)
				{
					string[] kv = pairs[j].Split('=');
					if (kv.Length == 2 && int.TryParse(kv[0], out int orig) && int.TryParse(kv[1], out int chosen))
					{
						list.Add(new ControllerMapping
						{
							OriginalButton = (RemappableControllerButton)orig,
							ChosenButton = (RemappableControllerButton)chosen
						});
					}
				}

				if (!mappings.ContainsKey(family))
				{
					mappings.Add(family, list);
				}
				else
				{
					mappings[family] = list;
				}
			}

			return false;
		}

		public static InputFamily GetInputFamilyFromCode(char code)
		{
			switch (code)
			{
				case 'X':
					return InputFamily.Xbox;
				case 'P':
					return InputFamily.PlayStation;
				case 'J':
					return InputFamily.JoyCon;
				default:
					return InputFamily.GenericGamepad;
			}
		}

		// Offline Android/cross-platform managed implementations replacing Apple GameController __Internal P/Invokes.
		private static void ControllerRemapping_Init()
		{
			_offlineMappingData = PlayerPrefs.GetString("OfflineControllerRemappings", string.Empty);
		}

		private static void ControllerRemapping_DeInit()
		{
			_callback = null;
		}

		private static void ControllerRemapping_SetCallback(InternalControllerMappingsChangedFunc callback)
		{
			_callback = callback;
		}

		private static string ControllerRemapping_GetDataCopy()
		{
			return _offlineMappingData;
		}
	}
}
