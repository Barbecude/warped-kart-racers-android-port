using System.Collections.Generic;
using UnityEngine;

namespace Core.Cameras
{
	public class CameraManager
	{
		private Camera _nullCamera;
		private string _activeCameraId;
		private readonly Dictionary<string, Camera> _registeredCameras = new Dictionary<string, Camera>();

		public Camera NullCamera => _nullCamera;
		public Camera ActiveCamera => GetActiveCamera();

		public void Init(GameObject root)
		{
			if (_nullCamera == null && root != null)
			{
				GameObject go = new GameObject("NullCamera");
				go.transform.SetParent(root.transform, false);
				go.SetActive(false);
				_nullCamera = go.AddComponent<Camera>();
			}
		}

		public void DeInit()
		{
			_registeredCameras.Clear();
			_activeCameraId = null;
		}

		public void RegisterSceneCamera(string id, Camera camera, int playerIndex = 0)
		{
			if (!string.IsNullOrEmpty(id) && camera != null)
			{
				_registeredCameras[id] = camera;
			}
		}

		public void UnregisterSceneCamera(string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				_registeredCameras.Remove(id);
			}
		}

		public void SetActiveCamera(string id)
		{
			_activeCameraId = id;
		}

		public Camera GetRegisteredCamera(string id)
		{
			if (!string.IsNullOrEmpty(id) && _registeredCameras.TryGetValue(id, out Camera cam))
			{
				return cam;
			}
			return null;
		}

		public Camera GetActiveCamera()
		{
			if (!string.IsNullOrEmpty(_activeCameraId) && _registeredCameras.TryGetValue(_activeCameraId, out Camera cam) && cam != null)
			{
				return cam;
			}
			return Camera.main != null ? Camera.main : _nullCamera;
		}

		public Camera GetActiveCameraIncludingOverride()
		{
			return GetActiveCamera();
		}
	}
}
