using System;
using UnityEngine;

namespace Core.Services
{
	public class ReplicatorProviderEsq
	{
		public class Extrapolator3
		{
			private const double MinDeltaTime = 0.0001;

			private Vector3 snapPos_;
			private Vector3 snapVel_;
			private Vector3 aimPos_;
			private Vector3 lastPacketPos_;
			private double snapTime_;
			private double aimTime_;
			private double lastPacketTime_;
			private double latency_;
			private double updateTime_;

			public Extrapolator3()
			{
				Reset(0.0, 0.0, Vector3.zero, Vector3.zero);
			}

			public bool AddSample(double packetTime, double curTime, Vector3 pos)
			{
				double dt = packetTime - lastPacketTime_;
				Vector3 vel = Math.Abs((float)dt) <= MinDeltaTime
					? Vector3.zero
					: (pos - lastPacketPos_) * (float)(1.0 / dt);
				return AddSample(packetTime, curTime, pos, vel);
			}

			public bool AddSample(double packetTime, double curTime, Vector3 pos, Vector3 vel)
			{
				if (!Estimates(packetTime, curTime))
				{
					return false;
				}
				lastPacketPos_ = pos;
				lastPacketTime_ = packetTime;
				Vector3 ignoredVel;
				ReadPosition(curTime, out snapPos_, out ignoredVel);

				double nextAimTime = curTime + updateTime_;
				float ahead = (float)(nextAimTime - packetTime);
				snapTime_ = curTime;
				aimTime_ = nextAimTime;
				aimPos_ = pos + vel * ahead;

				double aimSpan = nextAimTime - curTime;
				if (Math.Abs((float)aimSpan) >= MinDeltaTime)
				{
					snapVel_ = (aimPos_ - snapPos_) * (float)(1.0 / aimSpan);
				}
				else
				{
					snapVel_ = vel;
				}
				return true;
			}

			public void Reset(double packetTime, double curTime, Vector3 pos)
			{
				Reset(packetTime, curTime, pos, Vector3.zero);
			}

			public void Reset(double packetTime, double curTime, Vector3 pos, Vector3 vel)
			{
				lastPacketPos_ = pos;
				lastPacketTime_ = packetTime;
				snapPos_ = pos;
				snapVel_ = vel;
				double delta = curTime - packetTime;
				latency_ = delta;
				updateTime_ = delta;
				snapTime_ = curTime;
				aimTime_ = curTime + delta;
				aimPos_ = pos + vel * (float)delta;
			}

			public bool ReadPosition(double forTime, out Vector3 oPos)
			{
				Vector3 ignoredVel;
				return ReadPosition(forTime, out oPos, out ignoredVel);
			}

			public bool ReadPosition(double forTime, out Vector3 oPos, out Vector3 oVel)
			{
				double clampedTime = forTime < snapTime_ ? snapTime_ : forTime;
				double maxTime = aimTime_ + updateTime_;
				if (clampedTime > maxTime)
				{
					clampedTime = maxTime;
				}
				oVel = snapVel_;
				oPos = snapPos_ + snapVel_ * (float)(clampedTime - snapTime_);
				bool inRange = forTime >= snapTime_ && forTime <= maxTime;
				if (!inRange)
				{
					oVel = Vector3.zero;
				}
				return inRange;
			}

			public double EstimateLatency()
			{
				return latency_;
			}

			public double EstimateUpdateTime()
			{
				return updateTime_;
			}

			private bool Estimates(double packet, double cur)
			{
				if (packet <= lastPacketTime_)
				{
					return false;
				}
				double lat = cur - packet;
				if (lat <= 0.0)
				{
					lat = 0.0;
				}
				latency_ = latency_ >= lat
					? (lat + latency_ * 7.0) * 0.125
					: (lat + latency_) * 0.5;
				double dt = packet - lastPacketTime_;
				updateTime_ = updateTime_ >= dt
					? (dt + updateTime_ * 7.0) * 0.125
					: (dt + updateTime_) * 0.5;
				return true;
			}
		}

		private Rigidbody _rb;
		private ReplicatorFloorClampEsq _clamper;
		private readonly Internal _client;
		private readonly Replicator _replicator;
		private bool _hasHadFirstNetworkUpdate;
		private const float _velocityOnlyTime = 1f;
		private const float _gravityOnlyTime = 2.5f;
		private double _latestNetworkTime;
		private Vector3 _latestNetworkPos;
		private Quaternion _latestNetworkRot = Quaternion.identity;
		private Vector3 _latestNetworkVel;
		private double _previousNetworkTime;
		private Quaternion _previousNetworkRot = Quaternion.identity;
		private Vector3 _lastKnownNetworkPos;
		private Quaternion _lastKnownNetworkRot = Quaternion.identity;
		private Vector3 _instantVel;
		private Vector3 _deadReckoningPos;
		private double _realtimeSinceUpdate;
		private double _realtimeSinceNetworkUpdate;
		private Vector3 _cachedPosition;
		private Vector3 _cachedVelocity;
		private Quaternion _cachedRotations = Quaternion.identity;
		private bool _reducedReplicatorMode;
		private Extrapolator3 _extrapolator;
		private const float _positionQuantizeMinMax = 2000f;
		private const float _velocityQuantizeMinMax = 100f;
		private const float _rotationQuantizeMinMax = 1f;
		private const float Epsilon = 1E-05f;
		private bool _velocityOnlyMode;
		private bool _gravityOnlyMode;

		public bool HasHadFirstNetworkUpdate => _hasHadFirstNetworkUpdate;

		public ReplicatorProviderEsq(Replicator replicator)
		{
			_replicator = replicator;
			_client = Internal.Instance;
			if (replicator != null)
			{
				GameObject go = replicator.gameObject;
				if (go != null)
				{
					_rb = go.GetComponent<Rigidbody>();
					_clamper = new ReplicatorFloorClampEsq();
					_clamper.Init(go.GetComponentInChildren<Collider>());
				}
			}
			_extrapolator = new Extrapolator3();
		}

		public Vector3 GetRigidBodyVelocity()
		{
			return _rb != null ? _rb.velocity : Vector3.zero;
		}

		public void EnableReducedMode()
		{
			_reducedReplicatorMode = true;
		}

		public Vector3 GetLatestPosition() => _latestNetworkPos;
		public Quaternion GetLatestRotation() => _latestNetworkRot;
		public Vector3 GetLastKnownPosition() => _lastKnownNetworkPos;
		public Quaternion GetLastKnownRotation() => _lastKnownNetworkRot;
		public bool VelocityOnlyMode() => _velocityOnlyMode;

		public void GetOwnerState(ref QuantizedVector3UShort position, ref QuantizedVector3UShort velocity, ref QuantizedQuaternionByte rotation)
		{
			Vector3 pos = Vector3.zero;
			Vector3 vel = Vector3.zero;
			Quaternion rot = Quaternion.identity;
			GetOwnerState(ref pos, ref vel, ref rot);
			position = ReplicatorFloatCompression.QuantizeToUShort(pos, _positionQuantizeMinMax);
			velocity = ReplicatorFloatCompression.QuantizeToUShort(vel, _velocityQuantizeMinMax);
			rotation = ReplicatorFloatCompression.QuantizeToUShort(rot, _rotationQuantizeMinMax);
		}

		public void GetOwnerState(ref Vector3 positionOut, ref Vector3 velocityOut, ref Quaternion rotationOut)
		{
			positionOut = _cachedPosition;
			velocityOut = _cachedVelocity;
			rotationOut = _cachedRotations;
		}

		public void OnOwnerChanged()
		{
		}

		public void OnUpdateTransform(ReplicatorUpdateParams updateParams)
		{
			if (_replicator == null)
			{
				return;
			}

			if (_replicator.SyncOwner)
			{
				_cachedPosition = updateParams.LocalPosition;
				_cachedVelocity = updateParams.LocalVelocity;
				_cachedRotations = updateParams.LocalRotation;
				if (_hasHadFirstNetworkUpdate)
				{
					OnClear();
				}
				return;
			}

			if (!_hasHadFirstNetworkUpdate)
			{
				return;
			}

			if (!_replicator.PredictionEnabled || _reducedReplicatorMode)
			{
				if (_rb != null)
				{
					if (_replicator.SimulateFlyingEnabled)
					{
						_rb.velocity = _latestNetworkVel;
					}
					else
					{
						Vector3 vel = _rb.velocity;
						vel.x = _latestNetworkVel.x;
						vel.z = _latestNetworkVel.z;
						_rb.velocity = vel;
					}
				}
				SetPosition(_latestNetworkPos);
				_replicator.transform.rotation = _latestNetworkRot;
				return;
			}

			double nowReal = Time.realtimeSinceStartupAsDouble;
			_realtimeSinceUpdate = nowReal;
			double elapsedSinceNet = nowReal - _realtimeSinceNetworkUpdate;

			if (elapsedSinceNet >= _gravityOnlyTime)
			{
				if (!_gravityOnlyMode)
				{
					_gravityOnlyMode = true;
				}
				_instantVel += Vector3.down * (9.81f * updateParams.DeltaTime);
				if (_rb != null)
				{
					_rb.velocity = _instantVel;
				}
				SetPosition(_replicator.transform.position + _instantVel * updateParams.DeltaTime);
				return;
			}
			_gravityOnlyMode = false;

			if (elapsedSinceNet >= _velocityOnlyTime)
			{
				if (!_velocityOnlyMode)
				{
					_velocityOnlyMode = true;
				}
				if (_rb != null)
				{
					_rb.velocity = _instantVel;
				}
				SetPosition(_replicator.transform.position + _instantVel * updateParams.DeltaTime);
				return;
			}
			_velocityOnlyMode = false;

			double nowPacket = NowPacketTime();
			double snap = Math.Max(0.0, (double)_replicator.SnapTime);
			double targetTime = nowPacket - snap;

			if (!_extrapolator.ReadPosition(targetTime, out _deadReckoningPos, out _instantVel))
			{
				_extrapolator.Reset(_latestNetworkTime, nowPacket, _latestNetworkPos, _latestNetworkVel);
				_extrapolator.ReadPosition(nowPacket, out _deadReckoningPos, out _instantVel);
			}

			if (_deadReckoningPos == Vector3.zero)
			{
				_deadReckoningPos = _latestNetworkPos;
			}

			Quaternion targetRot = _latestNetworkRot;
			double netDt = _latestNetworkTime - _previousNetworkTime;
			if (netDt > Epsilon)
			{
				Quaternion deltaRot = Quaternion.Inverse(_previousNetworkRot) * _latestNetworkRot;
				float angle;
				Vector3 axis;
				deltaRot.ToAngleAxis(out angle, out axis);
				if (!IsNaN(axis) && axis.sqrMagnitude > Epsilon)
				{
					float ratio = Mathf.Clamp((float)((targetTime - _latestNetworkTime) / netDt), -2f, 2f);
					targetRot = Quaternion.AngleAxis(angle * ratio, axis) * _latestNetworkRot;
				}
			}

			float slerpT = Mathf.Clamp01(updateParams.DeltaTime * 15f);
			Quaternion smoothedRot = Quaternion.Slerp(_replicator.transform.rotation, targetRot, slerpT);
			_replicator.transform.rotation = smoothedRot.normalized;

			SetPosition(_deadReckoningPos);
			if (_rb != null)
			{
				_rb.velocity = Vector3.zero;
			}
		}

		public void OnClear()
		{
			_hasHadFirstNetworkUpdate = false;
			_velocityOnlyMode = false;
			_gravityOnlyMode = false;
			_latestNetworkTime = 0.0;
			_previousNetworkTime = 0.0;
			_latestNetworkPos = Vector3.zero;
			_latestNetworkVel = Vector3.zero;
			_latestNetworkRot = Quaternion.identity;
			_previousNetworkRot = Quaternion.identity;
			_instantVel = Vector3.zero;
			_deadReckoningPos = Vector3.zero;
			_realtimeSinceUpdate = 0.0;
			_realtimeSinceNetworkUpdate = 0.0;
		}

		public void OnReplicatorStream(int originalTime, ReplicatorStream stream)
		{
			Vector3 vel = ToVector3(stream.Velocity, _velocityQuantizeMinMax);
			if (IsNaN(vel)) return;
			Vector3 pos = ToVector3(stream.Position, _positionQuantizeMinMax);
			if (IsNaN(pos)) return;
			Quaternion rot = ToQuaternion(stream.Rotation, _rotationQuantizeMinMax).normalized;
			if (IsNaN(rot)) return;

			double nowPacket = NowPacketTime();
			double packetTime = ToPacketTime(originalTime);

			if (!_hasHadFirstNetworkUpdate)
			{
				_hasHadFirstNetworkUpdate = true;
				_latestNetworkTime = packetTime;
				_previousNetworkTime = packetTime;
				_latestNetworkPos = pos;
				_latestNetworkVel = vel;
				_latestNetworkRot = rot;
				_previousNetworkRot = rot;
				_lastKnownNetworkPos = pos;
				_lastKnownNetworkRot = rot;
				_instantVel = vel;
				_deadReckoningPos = pos;
				_extrapolator.Reset(packetTime, nowPacket, pos, vel);
				_realtimeSinceNetworkUpdate = Time.realtimeSinceStartupAsDouble;
				return;
			}

			if (_extrapolator.AddSample(packetTime, nowPacket, pos, vel))
			{
				_previousNetworkTime = _latestNetworkTime;
				_previousNetworkRot = _latestNetworkRot;
				_latestNetworkTime = packetTime;
				_latestNetworkPos = pos;
				_latestNetworkVel = vel;
				_latestNetworkRot = rot;
				_lastKnownNetworkPos = pos;
				_lastKnownNetworkRot = rot;
				_realtimeSinceNetworkUpdate = Time.realtimeSinceStartupAsDouble;
			}
			else if (_replicator != null)
			{
				string msg = "Replicator ignored old stream: "
					+ string.Format("SyncId={0} ", _replicator.SyncId)
					+ string.Format("SyncCategory={0}", _replicator.SyncCategory);
				Internal.LogManaged(LogLevel.Warn, msg);
			}
		}

		private void SetPosition(Vector3 pos)
		{
			if (_rb == null)
			{
				return;
			}
			Transform t = _rb.transform;
			if (_replicator != null && _replicator.FloorClampEnabled && _clamper != null)
			{
				pos = _clamper.ClampToFloor(pos);
			}
			if (t != null)
			{
				t.position = pos;
			}
		}

		private double NowPacketTime()
		{
			int ms = _client != null ? _client.GetSessionTime() : 0;
			return TimeSpan.FromMilliseconds((double)ms).TotalSeconds;
		}

		private static double ToPacketTime(int time)
		{
			return TimeSpan.FromMilliseconds((double)time).TotalSeconds;
		}

		private static bool IsNaN(Vector3 v)
		{
			return float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z);
		}

		private static bool IsNaN(Quaternion q)
		{
			return float.IsNaN(q.x) || float.IsNaN(q.y) || float.IsNaN(q.z) || float.IsNaN(q.w);
		}

		private static Vector3 ToVector3(ReplicatorVector3 v, float minMax)
		{
			return new Vector3(
				ReplicatorFloatCompression.DeQuantize(v.X, minMax),
				ReplicatorFloatCompression.DeQuantize(v.Y, minMax),
				ReplicatorFloatCompression.DeQuantize(v.Z, minMax)
			);
		}

		private static Quaternion ToQuaternion(ReplicatorQuaternion q, float minMax)
		{
			return new Quaternion(
				ReplicatorFloatCompression.DeQuantize(q.X, minMax),
				ReplicatorFloatCompression.DeQuantize(q.Y, minMax),
				ReplicatorFloatCompression.DeQuantize(q.Z, minMax),
				ReplicatorFloatCompression.DeQuantize(q.W, minMax)
			);
		}
	}
}
