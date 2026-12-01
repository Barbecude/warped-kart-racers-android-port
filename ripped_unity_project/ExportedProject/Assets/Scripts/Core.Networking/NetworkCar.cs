using System;
using FlatBuffers;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkCar
	{
		public uint SyncId;
		public bool Own;
		public sbyte BattleScore;
		public NetworkSessionTime LastHitTime;

		// Compat alias preserved for Atlas.Gameplay.Kart.KartComposite
		public bool IsLocal
		{
			get => Own;
			set => Own = value;
		}

		public static NetworkCar FlatBufferToNetworkCar(Car car, NetworkSession session)
		{
			CarBase carBase = car.Base;
			return new NetworkCar
			{
				SyncId = car.SyncId,
				Own = false,
				BattleScore = carBase.BattleScore,
				LastHitTime = session.CreateTime(carBase.LastHitTime)
			};
		}

		public static NetworkCar FlatBufferToNetworkCar(CarBase car, NetworkSession session, uint syncId)
		{
			return new NetworkCar
			{
				SyncId = syncId,
				Own = false,
				BattleScore = car.BattleScore,
				LastHitTime = session.CreateTime(car.LastHitTime)
			};
		}

		public Offset<Car> ToCarFlatBuffer(FlatBufferBuilder builder)
		{
			return Car.CreateCar(builder, SyncId, BattleScore, LastHitTime.Value);
		}

		public Offset<CarBase> ToCarBaseFlatBuffer(FlatBufferBuilder builder)
		{
			return CarBase.CreateCarBase(builder, BattleScore, LastHitTime.Value);
		}
	}
}
