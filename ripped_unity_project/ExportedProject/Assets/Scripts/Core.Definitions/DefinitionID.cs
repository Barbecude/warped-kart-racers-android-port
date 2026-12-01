using System;

namespace Core.Definitions
{
	[Serializable]
	public struct DefinitionID : IEquatable<DefinitionID>
	{
		public static readonly DefinitionID Null = new DefinitionID(string.Empty);
		public static readonly DefinitionID Invalid = new DefinitionID(null);
		public string Value;

		public DefinitionID(string value)
		{
			Value = value;
		}

		public bool IsValid => !string.IsNullOrEmpty(Value);
		public string ValueOrEmptyIfNull => Value ?? string.Empty;

		public static implicit operator DefinitionID(string value) => new DefinitionID(value);
		public static bool operator ==(DefinitionID a, DefinitionID b) => string.Equals(a.Value, b.Value, StringComparison.OrdinalIgnoreCase);
		public static bool operator !=(DefinitionID a, DefinitionID b) => !(a == b);
		public bool Equals(DefinitionID other) => this == other;
		public override bool Equals(object obj) => obj is DefinitionID other && this == other;
		public override int GetHashCode() => Value != null ? Value.ToLower().GetHashCode() : 0;
		public override string ToString() => Value;
	}
}
