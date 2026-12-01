using System.Collections.Generic;
using UnityEngine;

namespace Atlas.Networking
{
	public class NetworkIdentifiers
	{
		private readonly Dictionary<string, int> _keys = new Dictionary<string, int>();

		public void Init()
		{
			_keys.Clear();
		}

		public void DeInit()
		{
			_keys.Clear();
		}

		public void AddDefinitions<T>(IEnumerable<T> definitions) where T : Object
		{
			if (definitions == null) return;
			foreach (T def in definitions)
			{
				if (def != null && !_keys.ContainsKey(def.name))
				{
					_keys[def.name] = _keys.Count;
				}
			}
		}

		public void FinishAddingAndGenerateKeys()
		{
		}

		public bool TryGetKeyFromIdentifier(string identifier, out short outKey)
		{
			if (!string.IsNullOrEmpty(identifier) && _keys.TryGetValue(identifier, out int key))
			{
				outKey = (short)key;
				return true;
			}
			outKey = -1;
			return false;
		}

		public bool TryGetKeyFromIdentifier(Core.Definitions.DefinitionID identifier, out ushort outKey)
		{
			if (identifier.IsValid && _keys.TryGetValue(identifier.Value, out int key))
			{
				outKey = (ushort)key;
				return true;
			}
			outKey = 0;
			return false;
		}

		public bool TryGetIdentifierFromKey(short key, out string outIdentifier)
		{
			foreach (var kv in _keys)
			{
				if (kv.Value == key)
				{
					outIdentifier = kv.Key;
					return true;
				}
			}
			outIdentifier = null;
			return false;
		}
	}
}
