using System;
using System.Collections.Generic;
using Core.Application;
using Unity.Profiling;

namespace Core.Actors
{
	public class ActorGroup
	{
		private List<IActor> _actors;
		private List<IActor> _markedForDeleteActors;
		private Type _actorType;

		private readonly ProfilerMarker EarlyUpdateProfilerMarker;
		private readonly ProfilerMarker UpdateProfilerMarker;
		private readonly ProfilerMarker LateUpdateProfilerMarker;
		private readonly ProfilerMarker FixedUpdateProfilerMarker;

		public Type ActorType => _actorType;
		public List<IActor> Actors => _actors;

		public ActorGroup() : this(null, 10)
		{
		}

		public ActorGroup(Type actorType) : this(actorType, 10)
		{
		}

		public ActorGroup(Type type, int initialCapacity)
		{
			_actors = new List<IActor>(initialCapacity);
			_markedForDeleteActors = new List<IActor>(initialCapacity);
			_actorType = type;

			if (_actorType != null)
			{
				string prefix = "ActorGroup<" + _actorType.Name + ">";
				EarlyUpdateProfilerMarker = new ProfilerMarker(prefix + ".EarlyUpdate()");
				UpdateProfilerMarker = new ProfilerMarker(prefix + ".Update()");
				LateUpdateProfilerMarker = new ProfilerMarker(prefix + ".LateUpdate()");
				FixedUpdateProfilerMarker = new ProfilerMarker(prefix + ".FixedUpdate()");
			}
		}

		public void EarlyUpdate(IUpdateParams updateParams)
		{
			using (EarlyUpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.EarlyUpdate(updateParams);
				}

				UpdateMarkForRemove();
			}
		}

		public void Update(IUpdateParams updateParams)
		{
			using (UpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.Update(updateParams);
				}

				UpdateMarkForRemove();
			}
		}

		public void LateUpdate(IUpdateParams updateParams)
		{
			using (LateUpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.LateUpdate(updateParams);
				}

				UpdateMarkForRemove();
			}
		}

		public void PreFixedUpdate(IUpdateParams updateParams)
		{
			using (FixedUpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.PreFixedUpdate(updateParams);
				}
			}
		}

		public void FixedUpdate(IUpdateParams updateParams)
		{
			using (FixedUpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.FixedUpdate(updateParams);
				}

				UpdateMarkForRemove();
			}
		}

		public void PostFixedUpdate(IUpdateParams updateParams)
		{
			using (FixedUpdateProfilerMarker.Auto())
			{
				foreach (IActor actor in _actors)
				{
					actor.PostFixedUpdate(updateParams);
				}
			}
		}

		public void Add(IActor toAdd)
		{
			_actors.Add(toAdd);
		}

		public void MarkForRemove(IActor toRemove)
		{
			_markedForDeleteActors.Add(toRemove);
		}

		public void RemoveAll()
		{
			_actors.Clear();
			_markedForDeleteActors.Clear();
		}

		private void UpdateMarkForRemove()
		{
			if (_markedForDeleteActors.Count > 0)
			{
				foreach (IActor actor in _markedForDeleteActors)
				{
					_actors.Remove(actor);
				}

				_markedForDeleteActors.Clear();
			}
		}
	}
}
