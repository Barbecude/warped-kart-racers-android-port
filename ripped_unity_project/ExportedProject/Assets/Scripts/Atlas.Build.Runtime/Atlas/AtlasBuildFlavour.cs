using System;
using System.Reflection;

namespace Atlas
{
	public static class AtlasBuildFlavour
	{
		public const string Performance = "Performance";

		private static Func<string, bool> _baseIsValid;
		private static bool _resolvedBase;

		public static bool IsValid(string flavour)
		{
			if (!_resolvedBase)
			{
				_resolvedBase = true;
				Type baseType = Type.GetType("ElectricSquare.Build.BuildFlavour, ElectricSquare.Build.Runtime");
				if (baseType != null)
				{
					MethodInfo method = baseType.GetMethod("IsValid", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
					if (method != null && method.ReturnType == typeof(bool))
					{
						_baseIsValid = (Func<string, bool>)Delegate.CreateDelegate(typeof(Func<string, bool>), method);
					}
				}
			}

			if (_baseIsValid != null && _baseIsValid(flavour))
			{
				return true;
			}

			return flavour == Performance;
		}
	}
}
