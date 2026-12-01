using System;
using Core.Application;

namespace Core.StateManagement
{
	public abstract class StateData
	{
		public virtual void Reset() { }
	}

	public abstract class TransitionData
	{
	}

	public abstract class State
	{
		public event Action OnPreEnterCallback;
		public event Action<IUpdateParams> OnPreUpdateCallback;
		public event Action<IUpdateParams> OnPreLateUpdateCallback;
		public event Action<IUpdateParams> OnPreFixedUpdateCallback;
		public event Action OnPreExitCallback;
		public event Action OnPostEnterCallback;
		public event Action<IUpdateParams> OnPostUpdateCallback;
		public event Action<IUpdateParams> OnPostLateUpdateCallback;
		public event Action<IUpdateParams> OnPostFixedUpdateCallback;
		public event Action OnPostExitCallback;
		public event Action NotifyStateComplete;

		protected StateData _stateData;
		protected TransitionData _transitionData;

		public void Enter()
		{
			OnPreEnterCallback?.Invoke();
			OnEnter();
			OnPostEnterCallback?.Invoke();
		}

		public void Update(IUpdateParams updateParams)
		{
			OnPreUpdateCallback?.Invoke(updateParams);
			OnUpdate(updateParams);
			OnPostUpdateCallback?.Invoke(updateParams);
		}

		public void LateUpdate(IUpdateParams updateParams)
		{
			OnPreLateUpdateCallback?.Invoke(updateParams);
			OnLateUpdate(updateParams);
			OnPostLateUpdateCallback?.Invoke(updateParams);
		}

		public void FixedUpdate(IUpdateParams updateParams)
		{
			OnPreFixedUpdateCallback?.Invoke(updateParams);
			OnFixedUpdate(updateParams);
			OnPostFixedUpdateCallback?.Invoke(updateParams);
		}

		public void Exit()
		{
			OnPreExitCallback?.Invoke();
			OnExit();
			OnPostExitCallback?.Invoke();
		}

		public void DeInit()
		{
			OnPreEnterCallback = null;
			OnPreUpdateCallback = null;
			OnPreLateUpdateCallback = null;
			OnPreFixedUpdateCallback = null;
			OnPreExitCallback = null;
			OnPostEnterCallback = null;
			OnPostUpdateCallback = null;
			OnPostLateUpdateCallback = null;
			OnPostFixedUpdateCallback = null;
			OnPostExitCallback = null;
			OnDeInit();
		}

		public void ResetData()
		{
			_stateData?.Reset();
		}

		public void SetTransitionData(TransitionData transitionData)
		{
			_transitionData = transitionData;
		}

		protected virtual void OnEnter() { }
		protected virtual void OnUpdate(IUpdateParams updateParams) { }
		protected virtual void OnLateUpdate(IUpdateParams updateParams) { }
		protected virtual void OnFixedUpdate(IUpdateParams updateParams) { }
		protected virtual void OnExit() { }
		protected virtual void OnDeInit() { }

		protected void InvokeNotifyStateComplete()
		{
			NotifyStateComplete?.Invoke();
		}
	}

	public class State<TStateData, TTransitionData> : State
	{
		protected TStateData StateData => _stateData is TStateData sd ? sd : default;
		protected TTransitionData TransitionData => _transitionData is TTransitionData td ? td : default;
	}
}
