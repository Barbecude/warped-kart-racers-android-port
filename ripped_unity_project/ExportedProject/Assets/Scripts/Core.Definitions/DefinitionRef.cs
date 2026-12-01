using System;
using UnityEngine;

namespace Core.Definitions
{
	[Serializable]
	public struct DefinitionRef<T>
	{
		[SerializeField] private DefinitionID _refID;
		private T _reference;

		public DefinitionID RefID => _refID;
		public T Reference => _reference;

		public DefinitionID ID => _refID;
		public T Definition => _reference;

		public void Resolve(GameDefinitions gameDefinitions)
		{
			_reference = gameDefinitions != null ? gameDefinitions.GetDefinition<T>(_refID) : default(T);
		}

		public void ResolveOrNull(GameDefinitions gameDefinitions)
		{
			if (gameDefinitions != null && gameDefinitions.TryGetDefinition<T>(_refID, out T def))
			{
				_reference = def;
			}
			else
			{
				_reference = default(T);
			}
		}

		public static void ResolveList(DefinitionRef<T>[] definitionRefList, GameDefinitions gameDefinitions)
		{
			if (definitionRefList == null)
			{
				return;
			}
			for (int i = 0; i < definitionRefList.Length; i++)
			{
				definitionRefList[i].Resolve(gameDefinitions);
			}
		}

		public static implicit operator T(DefinitionRef<T> r) => r._reference;
		public static bool operator ==(DefinitionRef<T> a, object b) => Equals(a._reference, b);
		public static bool operator !=(DefinitionRef<T> a, object b) => !Equals(a._reference, b);
		public override bool Equals(object obj) => Equals(_reference, obj);
		public override int GetHashCode() => _refID.GetHashCode();
	}
}
