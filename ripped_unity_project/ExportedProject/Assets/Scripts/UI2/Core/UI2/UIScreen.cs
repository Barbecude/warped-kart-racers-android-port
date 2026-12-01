using System.Collections;
using Core.Input;
using UnityEngine;

namespace Core.UI2
{
	public abstract class UIScreen
	{
		public enum State
		{
			Hidden = 0,
			Showing = 1,
			Shown = 2,
			Hiding = 3
		}

		public void AssignBehaviour(UIScreenBehaviour screenBehaviour) { }
		public void RemoveBehaviour() { }
		public void AssignParameters(string screenId, int layerIndex, UIScreenParameters screenParameters, UIScreenParameters sharedScreenParameters) { }
		public void RemoveParameters() { }
		public void SetParent(Transform parent) { }
		public void StartBeforeEnter() { }
		public void StartEnter() { }
		public void Update(float dt) { }
		public void LateUpdate(float dt) { }
		public void StartExit() { }
		public void ForceExit() { }

		protected virtual bool RequiresBeforeEnterCoroutine() => false;
		protected virtual void OnAfterInstantiated() { }
		protected virtual void OnAfterAssignBehaviour() { }
		protected virtual void OnBeforeEnter() { }
		protected virtual IEnumerator OnBeforeEnterCoroutine() { yield break; }
		protected virtual void OnStartEnter() { }
		protected virtual void OnAfterEnter() { }
		protected virtual void OnUpdate(float dt) { }
		protected virtual void OnLateUpdate(float dt) { }
		protected virtual void OnBeforeExit() { }
		protected virtual void OnAfterExit() { }
		protected virtual void OnBeforeRemoveBehaviour() { }
		protected virtual void OnBeforeDestroyed() { }
		protected IEnumerator BeforeEnterCoroutine() { yield break; }
		public virtual void OnInputFamilyChanged(InputFamily family, InputGlyphMapping[] glyphMappings) { }
	}

	public class UIScreen<TScreenBehaviour, TScreenParameters, TSharedScreenParameters> : UIScreen
	{
		protected TScreenBehaviour _screenBehaviour;
		protected TScreenParameters _screenParameters;
		protected TSharedScreenParameters _sharedScreenParameters;

		protected TScreenBehaviour Behaviour => _screenBehaviour;
		public TScreenParameters ScreenParameters => _screenParameters;
		protected TSharedScreenParameters SharedScreenParameters => _sharedScreenParameters;
	}
}
