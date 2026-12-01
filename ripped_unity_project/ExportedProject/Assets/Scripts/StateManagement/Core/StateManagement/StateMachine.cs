using System;
using System.Collections.Generic;
using Core.Application;
using Unity.Profiling;

namespace Core.StateManagement
{
	public class StateMachine
	{
		private struct Entry
		{
			public State State;
			public Type Key;
		}

		private List<Entry> _entryList;
		private Entry _activeEntry;

		private static readonly ProfilerMarker UpdateProfilerMarker = new ProfilerMarker("StateMachine.Update()");
		private static readonly ProfilerMarker LateUpdateProfilerMarker = new ProfilerMarker("StateMachine.LateUpdate()");
		private static readonly ProfilerMarker FixedUpdateProfilerMarker = new ProfilerMarker("StateMachine.FixedUpdate()");

		public State ActiveState => _activeEntry.State;

		public void Update(IUpdateParams updateParams)
		{
			using (UpdateProfilerMarker.Auto())
			{
				if (_activeEntry.State != null)
				{
					_activeEntry.State.Update(updateParams);
				}
			}
		}

		public void LateUpdate(IUpdateParams updateParams)
		{
			using (LateUpdateProfilerMarker.Auto())
			{
				if (_activeEntry.State != null)
				{
					_activeEntry.State.LateUpdate(updateParams);
				}
			}
		}

		public void FixedUpdate(IUpdateParams updateParams)
		{
			using (FixedUpdateProfilerMarker.Auto())
			{
				if (_activeEntry.State != null)
				{
					_activeEntry.State.FixedUpdate(updateParams);
				}
			}
		}

		public void Init(int stateCapacity = 2)
		{
			_entryList = new List<Entry>(stateCapacity);
		}

		public void DeInit()
		{
			if (_activeEntry.State != null)
			{
				_activeEntry.State.Exit();
			}

			for (int i = _entryList.Count - 1; i >= 0; i--)
			{
				_entryList[i].State.DeInit();
			}

			_entryList.Clear();
			_activeEntry = default;
		}

		public bool TryAddState<T>(out T state)
		{
			state = default;
			Type typeFromHandle = typeof(T);
			if (HasState(typeFromHandle))
			{
				return false;
			}

			state = Activator.CreateInstance<T>();
			_entryList.Add(new Entry
			{
				State = state as State,
				Key = typeFromHandle
			});
			return true;
		}

		public void RequestState(Type key, bool resetStateData = false, TransitionData transitionData = null)
		{
			TryRequestState(key, resetStateData, transitionData);
		}

		public bool TryRequestState(Type key, bool resetStateData = false, TransitionData transitionData = null)
		{
			if (TryFindEntry(key, out Entry outEntry))
			{
				if (_activeEntry.State != null)
				{
					_activeEntry.State.Exit();
				}

				_activeEntry = outEntry;
				if (resetStateData)
				{
					_activeEntry.State.ResetData();
				}

				_activeEntry.State.SetTransitionData(transitionData);
				_activeEntry.State.Enter();
				return true;
			}

			return false;
		}

		public bool TryRequestState<T>(bool resetStateData = false, TransitionData transitionData = null)
		{
			return TryRequestState(typeof(T), resetStateData, transitionData);
		}

		public bool TryGetState(Type type, out State outState)
		{
			bool found = TryFindEntry(type, out Entry outEntry);
			outState = outEntry.State;
			return found;
		}

		public bool TryGetState<T>(out T outState)
		{
			if (TryFindEntry(typeof(T), out Entry outEntry) && outEntry.State is T typed)
			{
				outState = typed;
				return true;
			}

			outState = default;
			return false;
		}

		public bool HasState(Type type)
		{
			return TryFindEntry(type, out _);
		}

		public bool HasState<T>()
		{
			return TryFindEntry(typeof(T), out _);
		}

		private bool TryFindEntry(Type T, out Entry outEntry)
		{
			if (_entryList != null)
			{
				foreach (Entry entry in _entryList)
				{
					if (entry.Key == T)
					{
						outEntry = entry;
						return true;
					}
				}
			}

			outEntry = default;
			return false;
		}

		public bool IsActiveState<T>()
		{
			return ActiveState is T;
		}
	}
}
