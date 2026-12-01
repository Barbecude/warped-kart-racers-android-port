using System;
using System.Collections.Generic;
using Core.Services;
using FlatBuffers;
using UnityEngine;
using FixedString64Bytes = Unity.Collections.FixedString64Bytes;
using FlatBufferBuilder = FlatBuffers.FlatBufferBuilder;

namespace Core.Networking
{
	public class NetworkServicesOutput
	{
		private ServicesManager _services;
		private byte[] _buffer;

		public void Init(ServicesManager servicesManager)
		{
			_services = servicesManager;
			_buffer = new byte[NetworkConstants.MaxNetworkMessageSizeInBytes];
		}

		public void WriteCarDataToHost(FlatBufferBuilder builder, List<NetworkCar> carData)
		{
			NetworkCar localCar = default(NetworkCar);
			if (carData != null)
			{
				for (int i = 0; i < carData.Count; i++)
				{
					if (carData[i].Own)
					{
						localCar = carData[i];
					}
				}
			}

			builder.Clear();
			Offset<CarBase> carOffset = localCar.ToCarBaseFlatBuffer(builder);
			ClientCarUpdate.StartClientCarUpdate(builder);
			ClientCarUpdate.AddCar(builder, carOffset);
			Offset<ClientCarUpdate> update = ClientCarUpdate.EndClientCarUpdate(builder);

			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientCarUpdate, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToHost(_buffer, (uint)size, false);
		}

		public void WriteCarData(FlatBufferBuilder builder, List<NetworkCar> carData)
		{
			builder.Clear();
			HostCarUpdate.StartCarsVector(builder, carData.Count);
			for (int i = 0; i < carData.Count; i++)
			{
				carData[i].ToCarFlatBuffer(builder);
			}
			VectorOffset carsVec = builder.EndVector();

			HostCarUpdate.StartHostCarUpdate(builder);
			HostCarUpdate.AddCars(builder, carsVec);
			Offset<HostCarUpdate> update = HostCarUpdate.EndHostCarUpdate(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostCarUpdate, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, false);
		}

		public void WriteVoteToHost(FlatBufferBuilder builder, NetworkVote networkVote)
		{
			builder.Clear();
			Offset<Vote> voteOffset = networkVote.ToFlatBuffer(builder);
			ClientVote.StartClientVote(builder);
			ClientVote.AddVote(builder, voteOffset);
			Offset<ClientVote> update = ClientVote.EndClientVote(builder);

			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientVote, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToHost(_buffer, (uint)size, true);
		}

		public void WriteStartVoting(
			FlatBufferBuilder builder,
			short firstMapIndex,
			short firstGameModeKey,
			short secondMapIndex,
			short secondGameModeKey,
			NetworkSessionTime endVoteTimeStamp)
		{
			builder.Clear();
			Offset<HostVoteStart> update = HostVoteStart.CreateHostVoteStart(
				builder,
				firstMapIndex,
				firstGameModeKey,
				secondMapIndex,
				secondGameModeKey,
				endVoteTimeStamp.Value);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostVoteStart, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteVoteResult(FlatBufferBuilder builder, short mapIndex, short gameModeKey)
		{
			builder.Clear();
			Offset<HostVoteResult> update = HostVoteResult.CreateHostVoteResult(builder, mapIndex, gameModeKey);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostVoteResult, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteVote(FlatBufferBuilder builder, List<NetworkVote> networkVotes)
		{
			builder.Clear();
			HostVoteUpdate.StartVotesVector(builder, networkVotes.Count);
			for (int i = 0; i < networkVotes.Count; i++)
			{
				networkVotes[i].ToFlatBuffer(builder);
			}
			VectorOffset votesVec = builder.EndVector();

			HostVoteUpdate.StartHostVoteUpdate(builder);
			HostVoteUpdate.AddVotes(builder, votesVec);
			Offset<HostVoteUpdate> update = HostVoteUpdate.EndHostVoteUpdate(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostVoteUpdate, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteUsableToAllFromClient(FlatBufferBuilder builder, List<NetworkUsable> networkUsables)
		{
			builder.Clear();
			ClientUsable.StartUsablesVector(builder, networkUsables.Count);
			for (int i = 0; i < networkUsables.Count; i++)
			{
				networkUsables[i].ToUsableBaseFlatBuffer(builder);
			}
			VectorOffset usablesVec = builder.EndVector();

			Offset<ClientUsable> update = ClientUsable.CreateClientUsable(builder, usablesVec);
			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientUsable, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteUsableToAllFromHost(FlatBufferBuilder builder, List<NetworkUsable> networkUsables)
		{
			if (networkUsables == null || networkUsables.Count == 0)
			{
				return;
			}

			builder.Clear();
			HostUsable.StartUsablesVector(builder, networkUsables.Count);
			for (int i = 0; i < networkUsables.Count; i++)
			{
				networkUsables[i].ToUsableFlatBuffer(builder);
			}
			VectorOffset usablesVec = builder.EndVector();

			Offset<HostUsable> update = HostUsable.CreateHostUsable(builder, usablesVec);
			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostUsable, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteUsableRequestToHost(FlatBufferBuilder builder, short usableTableKey)
		{
			builder.Clear();
			Offset<ClientRequestUsable> update = ClientRequestUsable.CreateClientRequestUsable(builder, usableTableKey);

			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientRequestUsable, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToHost(_buffer, (uint)size, true);
		}

		public void WriteUsableResponseToPlayer(FlatBufferBuilder builder, NetworkPlayer toPlayer, short usableDefinitionKey)
		{
			if (string.IsNullOrEmpty(toPlayer.Id))
			{
				return;
			}

			builder.Clear();
			Offset<HostUsableResponse> update = HostUsableResponse.CreateHostUsableResponse(builder, usableDefinitionKey);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostUsableResponse, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToSingleOtherPlayer(_buffer, (uint)size, true, (FixedString64Bytes)toPlayer.Id);
		}

		public void WriteGameModeDataToHost(FlatBufferBuilder builder, NetworkGameMode gameMode)
		{
			builder.Clear();
			Offset<GameMode> gmOffset = gameMode.ToFlatBuffer(builder);
			ClientGameModeData.StartClientGameModeData(builder);
			ClientGameModeData.AddGameMode(builder, gmOffset);
			Offset<ClientGameModeData> update = ClientGameModeData.EndClientGameModeData(builder);

			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientGameModeData, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToHost(_buffer, (uint)size, true);
		}

		public void WriteGameMode(FlatBufferBuilder builder, NetworkGameMode gameMode)
		{
			builder.Clear();
			Offset<GameMode> gmOffset = gameMode.ToFlatBuffer(builder);
			HostGameModeUpdate.StartHostGameModeUpdate(builder);
			HostGameModeUpdate.AddGameMode(builder, gmOffset);
			Offset<HostGameModeUpdate> update = HostGameModeUpdate.EndHostGameModeUpdate(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostGameModeUpdate, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteEventStandingToHost(FlatBufferBuilder builder, NetworkEventStanding standing)
		{
			builder.Clear();
			Offset<EventStanding> standingOffset = standing.ToFlatBuffer(builder);
			Offset<ClientStanding> update = ClientStanding.CreateClientStanding(builder, standingOffset);

			Offset<ClientUpdateHolder> clientHolder = ClientUpdateHolderToFlatBuffer(builder, ClientUpdates.ClientStanding, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, default(Offset<HostUpdateHolder>), clientHolder);
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToHost(_buffer, (uint)size, true);
		}

		public void WriteEventStanding(FlatBufferBuilder builder, List<NetworkEventStanding> standings, NetworkSessionTime endOfEvent)
		{
			builder.Clear();
			HostStanding.StartStandingsVector(builder, standings.Count);
			Offset<EventStanding>[] standingOffsets = new Offset<EventStanding>[standings.Count];
			for (int i = 0; i < standings.Count; i++)
			{
				standingOffsets[i] = standings[i].ToFlatBuffer(builder);
			}
			VectorOffset standingsVec = HostStanding.CreateStandingsVector(builder, standingOffsets);

			HostStanding.StartHostStanding(builder);
			HostStanding.AddStandings(builder, standingsVec);
			HostStanding.AddForceEventEndTimeStamp(builder, endOfEvent.Value);
			HostStanding.AddHasEventEndTimeStamp(builder, endOfEvent.IsValid);
			Offset<HostStanding> update = HostStanding.EndHostStanding(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostStanding, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteEventResult(FlatBufferBuilder builder, List<NetworkScore> scores, List<NetworkEventFinishStanding> standings)
		{
			builder.Clear();
			HostEventResults.StartRoundScoresVector(builder, scores.Count);
			Offset<EventScore>[] scoreOffsets = new Offset<EventScore>[scores.Count];
			for (int i = 0; i < scores.Count; i++)
			{
				scoreOffsets[i] = scores[i].ToFlatBuffer(builder);
			}
			VectorOffset roundScoresVec = HostEventResults.CreateRoundScoresVector(builder, scoreOffsets);

			HostEventResults.StartStandingsVector(builder, standings.Count);
			Offset<EventFinishStanding>[] standingOffsets = new Offset<EventFinishStanding>[standings.Count];
			for (int i = 0; i < standings.Count; i++)
			{
				Offset<EventStanding> esOffset = standings[i].Standing.ToFlatBuffer(builder);
				standingOffsets[i] = EventFinishStanding.CreateEventFinishStanding(builder, esOffset, (short)standings[i].TotalScore);
			}
			VectorOffset standingsVec = HostEventResults.CreateStandingsVector(builder, standingOffsets);

			HostEventResults.StartHostEventResults(builder);
			HostEventResults.AddRoundScores(builder, roundScoresVec);
			HostEventResults.AddStandings(builder, standingsVec);
			Offset<HostEventResults> update = HostEventResults.EndHostEventResults(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostEventResults, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteHostMigrationState(FlatBufferBuilder builder, NetworkMigrationState state)
		{
			builder.Clear();
			int carCount = state.KartData.Count;
			VectorOffset carsVec = default(VectorOffset);
			if (carCount >= 1)
			{
				HostMigration.StartCarsVector(builder, carCount);
				Offset<MigrationCar>[] carOffsets = new Offset<MigrationCar>[carCount];
				for (int i = 0; i < carCount; i++)
				{
					MigrationKartData kart = state.KartData[i];
					MigrationCar.StartMigrationCar(builder);
					MigrationCar.AddPosition(builder, Vec3.CreateVec3(builder, kart.Position.x, kart.Position.y, kart.Position.z));
					MigrationCar.AddRotation(builder, Vec4.CreateVec4(builder, kart.Rotation.x, kart.Rotation.y, kart.Rotation.z, kart.Rotation.w));
					MigrationCar.AddSyncId(builder, kart.SyncId);
					MigrationCar.AddUsableType(builder, kart.UsableType);
					MigrationCar.AddUsableUsesLeft(builder, kart.UsableUsesLeft);
					MigrationCar.AddBattleScore(builder, kart.BattleScore);
					MigrationCar.AddLapsCompleted(builder, kart.LapsCompleted);
					MigrationCar.AddTrackCoordsX(builder, kart.TrackCoords.x);
					MigrationCar.AddTrackCoordsY(builder, kart.TrackCoords.y);
					MigrationCar.AddHalfway(builder, kart.Halfway);
					carOffsets[i] = MigrationCar.EndMigrationCar(builder);
				}
				carsVec = HostMigration.CreateCarsVector(builder, carOffsets);
			}

			HostMigration.StartHostMigration(builder);
			HostMigration.AddState(builder, (byte)state.State.Type);
			HostMigration.AddTimeStamp(builder, state.State.TimeStamp.Value);
			if (carCount >= 1)
			{
				HostMigration.AddCars(builder, carsVec);
			}
			Offset<HostMigration> update = HostMigration.EndHostMigration(builder);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostMigration, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		public void WriteHostMigrationDone(FlatBufferBuilder builder, NetworkSessionTime resumeTime, uint delta)
		{
			builder.Clear();
			Offset<HostMigrationDone> update = HostMigrationDone.CreateHostMigrationDone(builder, resumeTime.Value, delta);

			Offset<HostUpdateHolder> hostHolder = HostUpdateHolderToFlatBuffer(builder, HostUpdates.HostMigrationDone, update.Value);
			Offset<UpdateHolder> holder = UpdateHolder.CreateUpdateHolder(builder, hostHolder, default(Offset<ClientUpdateHolder>));
			builder.Finish(holder.Value);

			int size = builder.CopyByteArray(_buffer);
			WriteToOtherPlayers(_buffer, (uint)size, true);
		}

		private unsafe void WriteToHost(byte[] data, uint size, bool reliable)
		{
			if (_services == null || _services.Client == null)
			{
				return;
			}
			fixed (byte* ptr = data)
			{
				_services.Client.SendMatchDataToHost((IntPtr)ptr, size, reliable);
			}
		}

		private unsafe void WriteToOtherPlayers(byte[] data, uint size, bool reliable)
		{
			if (_services == null || _services.Client == null)
			{
				return;
			}
			fixed (byte* ptr = data)
			{
				_services.Client.SendMatchDataToPlayers((IntPtr)ptr, size, reliable);
			}
		}

		private unsafe void WriteToSingleOtherPlayer(byte[] data, uint size, bool reliable, FixedString64Bytes playerId)
		{
			if (_services == null || _services.Client == null)
			{
				return;
			}
			fixed (byte* ptr = data)
			{
				_services.Client.SendMatchDataToPlayer((IntPtr)ptr, size, playerId, reliable);
			}
		}

		private Offset<HostUpdateHolder> HostUpdateHolderToFlatBuffer(FlatBufferBuilder builder, HostUpdates type, int offset)
		{
			HostUpdateHolder.StartHostUpdateHolder(builder);
			HostUpdateHolder.AddUpdateType(builder, type);
			HostUpdateHolder.AddUpdate(builder, offset);
			return HostUpdateHolder.EndHostUpdateHolder(builder);
		}

		private Offset<ClientUpdateHolder> ClientUpdateHolderToFlatBuffer(FlatBufferBuilder builder, ClientUpdates type, int offset)
		{
			ClientUpdateHolder.StartClientUpdateHolder(builder);
			ClientUpdateHolder.AddUpdateType(builder, type);
			ClientUpdateHolder.AddUpdate(builder, offset);
			return ClientUpdateHolder.EndClientUpdateHolder(builder);
		}
	}

	public static class UsableExtensions
	{
		public static string Print(this Usable usable, string[] actionNames)
		{
			return PrintInternal(usable.Base, usable.SyncId, actionNames);
		}

		public static string Print(this UsableBase usableBase, uint syncId, string[] actionNames)
		{
			return PrintInternal(usableBase, syncId, actionNames);
		}

		public static string Print(this Vec3 v)
		{
			return string.Format("{{{0},{1},{2}}}", v.X, v.Y, v.Z);
		}

		private static string PrintInternal(UsableBase usableBase, uint syncId, string[] actionNames)
		{
			string actionStr = (actionNames != null && usableBase.Action < actionNames.Length)
				? actionNames[usableBase.Action]
				: usableBase.Action.ToString();

			return string.Concat(new string[]
			{
				string.Format("{{SyncId={0}", syncId),
				string.Format(" GroupId={0}", usableBase.GroupId),
				string.Format(" ChargesRemaining={0} ", usableBase.ChargesRemaining),
				string.Format("UsableKey={0} ", usableBase.UsableKey),
				"Action=",
				actionStr,
				" ",
				string.Format("Time={0} ", usableBase.Time),
				"Position=",
				usableBase.Position.Print(),
			});
		}
	}
}
