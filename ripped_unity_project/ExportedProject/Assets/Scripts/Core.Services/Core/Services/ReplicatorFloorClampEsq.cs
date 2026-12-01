using Unity.Profiling;
using UnityEngine;

namespace Core.Services
{
	public class ReplicatorFloorClampEsq
	{
		private bool _init;
		private float _colliderHeight;
		private float _previousHeightCorrection;
		private const float MaxRaycastLengthScale = 2.5f;
		private static readonly LayerMask RaycastMask;
		private static readonly ProfilerMarker ClampToFloorProfileMarker;

		static ReplicatorFloorClampEsq()
		{
			RaycastMask = LayerMask.GetMask("Default") | LayerMask.GetMask("Obstacle");
			ClampToFloorProfileMarker = new ProfilerMarker("ReplicatorFloorClampEsq.ClampToFloor()");
		}

		public void Init(Collider collider)
		{
			if (collider != null)
			{
				_init = true;
				_colliderHeight = collider.bounds.size.y;
			}
			else
			{
				_init = false;
			}
		}

		public Vector3 ClampToFloor(Vector3 position)
		{
			ClampToFloorProfileMarker.Begin();
			if (_init)
			{
				float dist = _colliderHeight + _previousHeightCorrection;
				Vector3 origin = new Vector3(position.x, position.y + dist, position.z);
				Ray ray = new Ray(origin, Vector3.down);
				RaycastHit hit;
				Physics.Raycast(ray, out hit, dist - 0.001f, RaycastMask);
				Debug.DrawLine(origin, origin + Vector3.down * dist, Color.white);
				if (hit.collider != null && !hit.collider.isTrigger)
				{
					float correction = dist - hit.distance;
					position.y += correction;
					float maxCorrection = _colliderHeight * MaxRaycastLengthScale;
					_previousHeightCorrection = correction <= maxCorrection ? correction : maxCorrection;
				}
				else
				{
					_previousHeightCorrection = 0f;
				}
			}
			ClampToFloorProfileMarker.End();
			return position;
		}
	}
}
