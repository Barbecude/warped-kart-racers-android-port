using System;
using System.Collections.Generic;

namespace Core.Application
{
	public class DependencyManager
	{
		private Dictionary<Type, object> _dependencyContainer;

		public void Init(int initialCapacity = 4)
		{
			_dependencyContainer = new Dictionary<Type, object>(initialCapacity);
		}

		public void DeInit()
		{
			if (_dependencyContainer != null)
			{
				_dependencyContainer.Clear();
				_dependencyContainer = null;
			}
		}

		public void AddDependency<T>(T dep)
		{
			if (dep == null)
			{
				return;
			}

			if (_dependencyContainer == null)
			{
				Init();
			}

			_dependencyContainer[typeof(T)] = dep;
		}

		public void AddDependency(object dep)
		{
			if (dep == null)
			{
				return;
			}

			if (_dependencyContainer == null)
			{
				Init();
			}

			_dependencyContainer[dep.GetType()] = dep;
		}

		public void RemoveDependency<T>()
		{
			if (_dependencyContainer != null)
			{
				_dependencyContainer.Remove(typeof(T));
			}
		}

		public T GetDependency<T>()
		{
			if (_dependencyContainer != null && _dependencyContainer.TryGetValue(typeof(T), out object value) && value is T typed)
			{
				return typed;
			}

			return default;
		}

		public bool TryGetDependency<T>(out T dep)
		{
			if (_dependencyContainer != null && _dependencyContainer.TryGetValue(typeof(T), out object value) && value is T typed)
			{
				dep = typed;
				return true;
			}

			dep = default;
			return false;
		}

		public bool HasDependency<T>()
		{
			return _dependencyContainer != null && _dependencyContainer.ContainsKey(typeof(T));
		}

		public bool HasDependency(Type type)
		{
			return _dependencyContainer != null && _dependencyContainer.ContainsKey(type);
		}
	}
}
