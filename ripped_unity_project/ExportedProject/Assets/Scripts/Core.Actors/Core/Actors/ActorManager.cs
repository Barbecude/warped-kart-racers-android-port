using System;
using System.Collections.Generic;
using Core.Application;
using Unity.Profiling;

namespace Core.Actors
{
	public class ActorManager
	{
		private List<ActorGroup> _actorGroups;
		private const int InitialCapacity = 20;

		private static readonly ProfilerMarker EarlyUpdateProfilerMarker = new ProfilerMarker("ActorManager.EarlyUpdate()");
		private static readonly ProfilerMarker FixedUpdateProfilerMarker = new ProfilerMarker("ActorManager.FixedUpdate()");
		private static readonly ProfilerMarker LateUpdateProfilerMarker = new ProfilerMarker("ActorManager.LateUpdate()");
		private static readonly ProfilerMarker UpdateProfilerMarker = new ProfilerMarker("ActorManager.Update()");

		public bool IsInited { get; private set; }

		public void Init()
		{
			_actorGroups = new List<ActorGroup>(InitialCapacity);
			IsInited = true;
		}

		public void Init(object groups)
		{
			Init();
		}

		public void DeInit()
		{
			IsInited = false;
			if (_actorGroups != null)
			{
				_actorGroups.Clear();
			}
		}

		public void EarlyUpdate(IUpdateParams updateParams)
		{
			using (EarlyUpdateProfilerMarker.Auto())
			{
				foreach (ActorGroup group in _actorGroups)
				{
					group.EarlyUpdate(updateParams);
				}
			}
		}

		public void Update(IUpdateParams updateParams)
		{
			using (UpdateProfilerMarker.Auto())
			{
				foreach (ActorGroup group in _actorGroups)
				{
					group.Update(updateParams);
				}
			}
		}

		public void LateUpdate(IUpdateParams updateParams)
		{
			using (LateUpdateProfilerMarker.Auto())
			{
				foreach (ActorGroup group in _actorGroups)
				{
					group.LateUpdate(updateParams);
				}
			}
		}

		public void FixedUpdate(IUpdateParams updateParams)
		{
			using (FixedUpdateProfilerMarker.Auto())
			{
				foreach (ActorGroup group in _actorGroups)
				{
					group.PreFixedUpdate(updateParams);
					group.FixedUpdate(updateParams);
					group.PostFixedUpdate(updateParams);
				}
			}
		}

		public bool TryAddGroup<T>(int initialCapacity = 10)
		{
			if (_actorGroups == null)
			{
				Init();
			}

			if (FindActorGroup<T>() != null)
			{
				return false;
			}

			_actorGroups.Add(new ActorGroup(typeof(T), initialCapacity));
			return true;
		}

		public void RemoveGroup<T>()
		{
			TryRemoveGroup<T>();
		}

		public bool TryRemoveGroup<T>()
		{
			int index = FindIndexOf<T>();
			if (index >= 0)
			{
				_actorGroups.RemoveAt(index);
				return true;
			}

			return false;
		}

		public bool TryAddToGroup<T>(T toAdd)
		{
			if (toAdd == null)
			{
				return false;
			}

			ActorGroup group = FindActorGroup<T>();
			if (group == null)
			{
				return false;
			}

			group.Add(toAdd as IActor);
			return true;
		}

		public bool TryRemoveFromGroup<T>(IActor toRemove)
		{
			ActorGroup group = FindActorGroup<T>();
			if (group == null)
			{
				return false;
			}

			group.MarkForRemove(toRemove);
			return true;
		}

		public bool TryRemoveAllFromGroup<T>()
		{
			ActorGroup group = FindActorGroup<T>();
			if (group == null)
			{
				return false;
			}

			group.RemoveAll();
			return true;
		}

		public bool IsValidGroup<T>()
		{
			return FindActorGroup<T>() != null;
		}

		public ActorGroup FindActorGroup<T>()
		{
			if (_actorGroups == null)
			{
				return null;
			}

			Type targetType = typeof(T);
			foreach (ActorGroup group in _actorGroups)
			{
				if (group.ActorType == targetType)
				{
					return group;
				}
			}

			return null;
		}

		public void FindDerivedActorGroups<T>(List<ActorGroup> actorGroups)
		{
			if (_actorGroups == null || actorGroups == null)
			{
				return;
			}

			Type baseType = typeof(T);
			foreach (ActorGroup group in _actorGroups)
			{
				if (group.ActorType != null && group.ActorType.IsSubclassOf(baseType))
				{
					actorGroups.Add(group);
				}
			}
		}

		private int FindIndexOf<T>()
		{
			if (_actorGroups == null)
			{
				return -1;
			}

			Type targetType = typeof(T);
			for (int i = 0; i < _actorGroups.Count; i++)
			{
				if (_actorGroups[i].ActorType == targetType)
				{
					return i;
				}
			}

			return -1;
		}

		public void AddActor<T>(T actor) where T : IActor
		{
			if (actor == null)
			{
				return;
			}

			if (!IsValidGroup<T>())
			{
				TryAddGroup<T>(10);
			}

			TryAddToGroup(actor);
		}

		public void RemoveActor<T>(T actor) where T : IActor
		{
			TryRemoveFromGroup<T>(actor);
		}
	}
}
