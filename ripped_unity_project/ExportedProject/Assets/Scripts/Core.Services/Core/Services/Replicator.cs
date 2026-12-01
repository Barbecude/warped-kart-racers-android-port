using System.Collections;
using UnityEngine;

namespace Core.Services
{
	public class Replicator : MonoBehaviour
	{
		private Internal client;
		private ReplicatorProviderEsq provider;
		private ulong cookie;
		private uint previousSyncId;

		public Collider Collider;
		public uint SyncId;
		public bool SyncOwner;
		public SyncCategory SyncCategory;
		public short SyncInstanceId;
		public ulong SyncCookie;
		public float SnapTime;
		public bool PredictionEnabled = true;
		public bool FloorClampEnabled = true;
		public bool SimulateFlyingEnabled;

		public ulong LatestCookie => cookie;

		public bool IsReplicating =>
			enabled && gameObject.activeSelf && (SyncOwner || (provider != null && provider.HasHadFirstNetworkUpdate));

		public ulong ViewID => ReplicatorViewId.Create(SyncId, SyncInstanceId, SyncCategory);

		public Vector3 LatestLocalPosition
		{
			get
			{
				Vector3 pos = LatestPosition;
				return transform.parent != null ? transform.parent.InverseTransformPoint(pos) : pos;
			}
		}

		public Quaternion LatestLocalRotation
		{
			get
			{
				Quaternion rot = LatestRotation;
				return transform.parent != null ? Quaternion.Inverse(transform.parent.rotation) * rot : rot;
			}
		}

		public Vector3 LatestPosition =>
			SyncOwner ? transform.position : (provider != null ? provider.GetLatestPosition() : transform.position);

		public Quaternion LatestRotation =>
			SyncOwner ? transform.rotation : (provider != null ? provider.GetLatestRotation() : transform.rotation);

		public Vector3 LastKnownPosition =>
			provider != null ? provider.GetLastKnownPosition() : transform.position;

		public Quaternion LastKnownRotation =>
			provider != null ? provider.GetLastKnownRotation() : transform.rotation;

		public bool VelocityOnlyMode => provider != null && provider.VelocityOnlyMode();

		public Vector3 RigidBodyVelocity => provider != null ? provider.GetRigidBodyVelocity() : Vector3.zero;

		public void EnableReducedMode()
		{
			provider?.EnableReducedMode();
		}

		public void UpdateTransform(Vector3 position, Quaternion rotation, Vector3 velocity)
		{
			ReplicatorUpdateParams updateParams;
			updateParams.DeltaTime = Time.fixedDeltaTime;
			updateParams.LocalPosition = position;
			updateParams.LocalRotation = rotation;
			updateParams.LocalVelocity = velocity;
			UpdateTransform(updateParams);
		}

		public void UpdateTransform(ReplicatorUpdateParams updateParams)
		{
			if (SyncId != previousSyncId)
			{
				previousSyncId = SyncId;
				provider?.OnOwnerChanged();
			}
			provider?.OnUpdateTransform(updateParams);
		}

		public void ResetState()
		{
			Clear();
		}

		public void Clear()
		{
			cookie = 0;
			previousSyncId = 0;
			provider?.OnClear();
		}

		public override string ToString()
		{
			Vector3 vel = RigidBodyVelocity;
			return "{{"
				+ string.Format("SyncId={0} ", SyncId)
				+ string.Format("SyncOwner={0} ", SyncOwner)
				+ string.Format("SyncCategory={0} ", SyncCategory)
				+ string.Format("SyncInstanceId={0}({1}:{2}) ", SyncInstanceId, ViewID, previousSyncId)
				+ string.Format("Velocity={0:F2},{1:F2},{2:F2} ", vel.x, vel.y, vel.z)
				+ "}}";
		}

		private IEnumerator Start()
		{
			while (Internal.Instance == null)
			{
				yield return null;
			}
			Initialise();
		}

		private void Initialise()
		{
			client = Internal.Instance;
			if (client != null)
			{
				client.OnReplicatorStream += OnReplicatorStream;
				client.OnUpdateReplicatorData += OnUpdateReplicatorData;
			}
			provider = new ReplicatorProviderEsq(this);
		}

		private void OnDestroy()
		{
			if (client != null)
			{
				client.OnReplicatorStream -= OnReplicatorStream;
				client.OnUpdateReplicatorData -= OnUpdateReplicatorData;
			}
		}

		private void OnUpdateReplicatorData(ReplicatorOutput output)
		{
			if (output == null || !ShouldSend())
			{
				return;
			}
			QuantizedVector3UShort position = default(QuantizedVector3UShort);
			QuantizedVector3UShort velocity = default(QuantizedVector3UShort);
			QuantizedQuaternionByte rotation = default(QuantizedQuaternionByte);
			provider.GetOwnerState(ref position, ref velocity, ref rotation);
			output.Add(SyncCookie, SyncId, SyncCategory, SyncInstanceId, position, rotation, velocity);
		}

		private bool ShouldSend()
		{
			return enabled && gameObject.activeSelf && SyncOwner && provider != null;
		}

		private bool ShouldReceive(ulong viewId)
		{
			return enabled && gameObject.activeSelf && !SyncOwner && ViewID == viewId;
		}

		private void OnReplicatorStream(ulong viewId, int time, ReplicatorStream data)
		{
			if (!ShouldReceive(viewId))
			{
				return;
			}
			cookie = data.Cookie;
			provider?.OnReplicatorStream(time, data);
		}
	}
}
