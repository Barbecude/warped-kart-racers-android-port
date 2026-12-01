using System;
using FlatBuffers;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;
using UnityEngine;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkUsable
	{
		public uint SyncId;
		public short GroupId;
		public byte ChargesRemaining;
		public short UsableKey;
		public byte Action;
		public NetworkSessionTime TimeStamp;
		public Vector3 Position;

		public bool HasPosition
		{
			get
			{
				return Position.x * Position.x + Position.y * Position.y + Position.z * Position.z >= 9.99999944E-11f;
			}
		}

		// Compat aliases preserved for Atlas callers
		public uint PlayerSyncId { get => SyncId; set => SyncId = value; }
		public short UsableGroupID { get => GroupId; set => GroupId = value; }
		public byte UsesRemaining { get => ChargesRemaining; set => ChargesRemaining = value; }
		public short UsableDefinitionKey { get => UsableKey; set => UsableKey = value; }
		public byte UsableAction { get => Action; set => Action = value; }
		public NetworkSessionTime ExecutionTime { get => TimeStamp; set => TimeStamp = value; }

		public static NetworkUsable FlatBufferToNetworkUsable(Usable usable, NetworkSessionTime timeStamp)
		{
			return FlatBufferToNetworkUsable(usable.Base, timeStamp, usable.SyncId);
		}

		public static NetworkUsable FlatBufferToNetworkUsable(UsableBase usable, NetworkSessionTime timeStamp, uint syncId)
		{
			Vec3 pos = usable.Position;
			return new NetworkUsable
			{
				SyncId = syncId,
				GroupId = usable.GroupId,
				ChargesRemaining = usable.ChargesRemaining,
				UsableKey = usable.UsableKey,
				Action = usable.Action,
				TimeStamp = timeStamp,
				Position = new Vector3(pos.X, pos.Y, pos.Z)
			};
		}

		public Offset<Usable> ToUsableFlatBuffer(FlatBufferBuilder builder)
		{
			return Usable.CreateUsable(
				builder,
				SyncId,
				Position.x,
				Position.y,
				Position.z,
				(byte)GroupId,
				ChargesRemaining,
				UsableKey,
				Action,
				TimeStamp.Value);
		}

		public Offset<UsableBase> ToUsableBaseFlatBuffer(FlatBufferBuilder builder)
		{
			return UsableBase.CreateUsableBase(
				builder,
				Position.x,
				Position.y,
				Position.z,
				(byte)GroupId,
				ChargesRemaining,
				UsableKey,
				Action,
				TimeStamp.Value);
		}
	}
}
