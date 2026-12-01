using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Services
{
	public class ReplicatorOutput
	{
		private struct StreamInternal
		{
			public ulong SyncCookie;
			public uint SyncId;
			public SyncCategory SyncCategory;
			public short SyncInstanceId;
			public QuantizedVector3UShort Position;
			public QuantizedQuaternionByte Rotation;
			public QuantizedVector3UShort Velocity;
		}

		public int MaxOutputStreamCount { get; private set; }

		private readonly Internal client;
		private readonly FlatBufferBuilder builder;
		private readonly int maxStreamCount;
		private readonly List<StreamInternal> streams;
		private int time;

		public ReplicatorOutput(Internal client, int envelopeSize)
		{
			this.client = client;
			builder = new FlatBufferBuilder(envelopeSize);
			maxStreamCount = CalculateMaxStreamCount(envelopeSize);
			MaxOutputStreamCount = maxStreamCount;
			streams = new List<StreamInternal>(maxStreamCount);
		}

		public void Add(
			ulong syncCookie,
			uint syncId,
			SyncCategory syncCategory,
			short syncInstanceId,
			QuantizedVector3UShort position,
			QuantizedQuaternionByte rotation,
			QuantizedVector3UShort velocity)
		{
			if (streams.Count >= maxStreamCount)
			{
				SendEnvelope();
			}
			StreamInternal item;
			item.SyncCookie = syncCookie;
			item.SyncId = syncId;
			item.SyncCategory = syncCategory;
			item.SyncInstanceId = syncInstanceId;
			item.Position = position;
			item.Rotation = rotation;
			item.Velocity = velocity;
			streams.Add(item);
		}

		public void Start()
		{
			time = client != null ? client.GetSessionTime() : 0;
		}

		public int Finish()
		{
			int count = streams.Count;
			if (count > 0)
			{
				SendEnvelope();
			}
			return count;
		}

		private unsafe void SendEnvelope()
		{
			int count = streams.Count;
			if (count == 0 || client == null)
			{
				return;
			}

			if (count > 1)
			{
				ReplicatorEnvelope.StartStreamsVector(builder, count);
			}

			uint playerSyncId = client.GetPlayerSyncId();
			for (int i = count - 1; i >= 0; i--)
			{
				StreamInternal s = streams[i];
				byte syncIdAndCategory = ReplicatorViewId.CreateSyncIdAndCategory(playerSyncId, s.SyncId, s.SyncCategory);
				ReplicatorStream.CreateReplicatorStream(
					builder,
					s.SyncCookie,
					syncIdAndCategory,
					s.SyncInstanceId,
					s.Position.x,
					s.Position.y,
					s.Position.z,
					s.Rotation.x,
					s.Rotation.y,
					s.Rotation.z,
					s.Rotation.w,
					s.Velocity.x,
					s.Velocity.y,
					s.Velocity.z
				);
			}

			if (count > 1)
			{
				builder.EndVector();
			}

			builder.PutInt(time);

			byte[] data = builder.DataBuffer.Data;
			int offset = builder.Offset;
			int startIndex = builder.DataBuffer.Length - offset;
			fixed (byte* ptr = &data[startIndex])
			{
				client.SendReplicatorDataToTarget((IntPtr)ptr, (uint)offset, false, false);
			}

			MaxOutputStreamCount = Mathf.Max(MaxOutputStreamCount, streams.Count);
			streams.Clear();
			builder.Clear();
		}

		private static int CalculateMaxStreamCount(int envelopeSize)
		{
			FlatBufferBuilder testBuilder = new FlatBufferBuilder(1);
			int count = 1;
			while (true)
			{
				testBuilder.Clear();
				ReplicatorEnvelope.StartStreamsVector(testBuilder, count);
				for (int i = 0; i < count; i++)
				{
					ReplicatorStream.CreateReplicatorStream(
						testBuilder,
						(ulong)(i + 2),
						(byte)(i + 3),
						(short)(i + 4),
						(ushort)(i + 5),
						(ushort)(i + 6),
						(ushort)(i + 7),
						(byte)(i + 8),
						(byte)(i + 9),
						(byte)(i + 10),
						(byte)(i + 11),
						(ushort)(i + 12),
						(ushort)(i + 13),
						(ushort)(i + 14)
					);
				}
				testBuilder.EndVector();
				testBuilder.PutInt(999);
				if (testBuilder.Offset >= envelopeSize)
				{
					return count - (testBuilder.Offset != envelopeSize ? 1 : 0);
				}
				count++;
			}
		}
	}
}
