using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Networking
{
	public class NetworkMigrationManager
	{
		public NetworkSessionTime MigrationStartTime;
		public NetworkMigrationState[] State;
		private int _stateIndex;
		private bool _stateReadyForRollback;
		private bool _isRollbackAllowedByState;

		public event Action<bool> OnHostMigrationStarted;

		public NetworkMigrationState MigrationState { get; private set; }

		public NetworkMigrationManager()
		{
			State = new NetworkMigrationState[NetworkConstants.SavedMigrationFrames];
		}

		public void Init()
		{
			if (State != null)
			{
				for (int i = 0; i < State.Length; i++)
				{
					State[i] = new NetworkMigrationState
					{
						State = default(NetworkState),
						KartData = new List<MigrationKartData>(NetworkConstants.MaxPlayersIncludingAi),
					};
				}
			}

			MigrationState = new NetworkMigrationState
			{
				State = default(NetworkState),
				KartData = new List<MigrationKartData>(NetworkConstants.MaxPlayersIncludingAi),
			};
		}

		public void SetNetworkState(NetworkState state)
		{
			State[_stateIndex].State = state;
			if (state.Type != NetworkStateType.InEvent)
			{
				_stateReadyForRollback = false;
			}
			_isRollbackAllowedByState = state.Type == NetworkStateType.InEvent;
		}

		public void AddKartData(
			uint syncId,
			Vector3 pos,
			Quaternion rot,
			short usableType,
			byte usableUsesLeft,
			byte battleScore,
			NetworkSessionTime lastHitTime,
			sbyte lapsCompleted,
			Vector2 trackCoords,
			bool halfway)
		{
			State[_stateIndex].KartData.Add(new MigrationKartData
			{
				SyncId = syncId,
				Position = pos,
				Rotation = rot,
				UsableType = usableType,
				UsableUsesLeft = usableUsesLeft,
				BattleScore = battleScore,
				LastHitTime = lastHitTime,
				LapsCompleted = lapsCompleted,
				TrackCoords = trackCoords,
				Halfway = halfway,
			});
		}

		private void SetMigrationState(int fromIndex)
		{
			MigrationState.Clear();
			NetworkMigrationState ms = MigrationState;
			ms.State = State[fromIndex].State;
			MigrationState = ms;

			List<MigrationKartData> kartData = State[fromIndex].KartData;
			if (kartData != null)
			{
				for (int i = 0; i < kartData.Count; i++)
				{
					MigrationState.KartData.Add(kartData[i]);
				}
			}

			if (!_isRollbackAllowedByState)
			{
				State[fromIndex].Clear();
			}
		}

		public void CompleteFrame()
		{
			int fromIndex;
			if (!_stateReadyForRollback && _stateIndex == 0)
			{
				fromIndex = 0;
			}
			else
			{
				int nextIndex = (_stateIndex == State.Length - 1) ? 0 : _stateIndex + 1;
				fromIndex = (State[nextIndex].State.Type == State[_stateIndex].State.Type) ? nextIndex : _stateIndex;
			}

			SetMigrationState(fromIndex);
			_stateIndex++;
			if (_stateIndex == State.Length)
			{
				_stateIndex = 0;
				_stateReadyForRollback = _isRollbackAllowedByState;
			}
			State[_stateIndex].Clear();
		}

		internal void NotifyHostMigrationStarted(bool started)
		{
			OnHostMigrationStarted?.Invoke(started);
		}
	}
}
