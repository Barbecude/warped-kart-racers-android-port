using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Application
{
	public class CoroutineRunner
	{
		private const int Capacity = 64;

		private GameObject _rootGameObject;
		private CoroutineRunnerBehaviour _runnerBehaviour;
		private List<IEnumerator> _running;
		private List<string> _names;

		public void Init(Transform parent = null)
		{
			_rootGameObject = new GameObject("CoroutineRunner");
			if (parent != null)
			{
				_rootGameObject.transform.SetParent(parent, false);
			}

			_runnerBehaviour = _rootGameObject.AddComponent<CoroutineRunnerBehaviour>();
			_running = new List<IEnumerator>(Capacity);
			_names = new List<string>(Capacity);
		}

		public void DeInit()
		{
			if (_runnerBehaviour != null)
			{
				_runnerBehaviour.StopAllCoroutines();
			}

			if (_rootGameObject != null)
			{
				UnityEngine.Object.Destroy(_rootGameObject);
			}

			_rootGameObject = null;
			_runnerBehaviour = null;

			if (_running != null)
			{
				_running.Clear();
				_running = null;
			}

			if (_names != null)
			{
				_names.Clear();
				_names = null;
			}
		}

		public Coroutine StartCoroutine(IEnumerator routine, Action finishedCallback = null)
		{
			if (_runnerBehaviour == null || routine == null)
			{
				return null;
			}

			_running.Add(routine);
			_names.Add(routine.ToString());
			return _runnerBehaviour.StartCoroutine(Runner(routine, () =>
			{
				if (_running != null && _running.Contains(routine))
				{
					int index = _running.IndexOf(routine);
					_running.RemoveAt(index);
					_names.RemoveAt(index);
				}

				finishedCallback?.Invoke();
			}));
		}

		public void StopCoroutine(Coroutine routine)
		{
			if (_runnerBehaviour != null)
			{
				_runnerBehaviour.StopCoroutine(routine);
			}
		}

		public void LogRunningRoutines()
		{
			if (_running == null || _running.Count <= 0 || _names == null)
			{
				return;
			}

			foreach (string routineName in _names)
			{
				if (!string.IsNullOrEmpty(routineName))
				{
					// Debug logging stripped in release builds
				}
			}
		}

		private IEnumerator Runner(IEnumerator coroutine, Action finishedCallback)
		{
			yield return coroutine;
			finishedCallback?.Invoke();
		}
	}
}
