using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkMigrationState
	{
		public NetworkState State;
		public List<MigrationKartData> KartData;

		public void Set(HostMigration migration, NetworkSession session)
		{
			State = new NetworkState((NetworkStateType)migration.State, session.CreateTime(migration.TimeStamp));
			if (KartData == null)
			{
				KartData = new List<MigrationKartData>(NetworkConstants.MaxPlayersIncludingAi);
			}
			else
			{
				KartData.Clear();
			}

			int count = migration.CarsLength;
			for (int i = 0; i < count; i++)
			{
				MigrationCar? nullableCar = migration.Cars(i);
				if (!nullableCar.HasValue)
				{
					continue;
				}
				MigrationCar car = nullableCar.Value;
				Vec3? nullablePos = car.Position;
				Vec3 pos = nullablePos.HasValue ? nullablePos.Value : default(Vec3);
				Vec4? nullableRot = car.Rotation;
				Vec4 rot = nullableRot.HasValue ? nullableRot.Value : default(Vec4);

				KartData.Add(new MigrationKartData
				{
					SyncId = car.SyncId,
					Position = new Vector3(pos.X, pos.Y, pos.Z),
					Rotation = new Quaternion(rot.X, rot.Y, rot.Z, rot.W),
					UsableType = car.UsableType,
					UsableUsesLeft = car.UsableUsesLeft,
					BattleScore = car.BattleScore,
					LastHitTime = default(NetworkSessionTime),
					LapsCompleted = car.LapsCompleted,
					TrackCoords = new Vector2(car.TrackCoordsX, car.TrackCoordsY),
					Halfway = car.Halfway
				});
			}
		}

		public void SetState(NetworkState state)
		{
			State = state;
		}

		public void Clear()
		{
			State = default(NetworkState);
			if (KartData != null)
			{
				KartData.Clear();
			}
		}

		public bool HasKartData()
		{
			return KartData != null && KartData.Count > 0;
		}
	}

	[Serializable]
	public struct MigrationKartData
	{
		public uint SyncId;
		public Vector3 Position;
		public Quaternion Rotation;
		public short UsableType;
		public byte UsableUsesLeft;
		public byte BattleScore;
		public NetworkSessionTime LastHitTime;
		public sbyte LapsCompleted;
		public Vector2 TrackCoords;
		public bool Halfway;
	}
}
