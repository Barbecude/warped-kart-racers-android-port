using System;
using System.Collections.Generic;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkTournament
	{
		public List<NetworkVoteHistory> VoteHistory;
		public List<NetworkScore> TotalScores;
		public List<NetworkScore> ScoreAwardedThisRound;
		public List<NetworkScore> PreviousSortedTotalScores;

		public int CurrentRound => VoteHistory.Count;

		public bool GetTotalNetworkScore(uint syncID, out NetworkScore score)
		{
			score = default;
			if (TotalScores == null)
			{
				return false;
			}
			foreach (NetworkScore entry in TotalScores)
			{
				if (entry.SyncId == syncID)
				{
					score = entry;
					return true;
				}
			}
			return false;
		}

		public bool GetScoreAwardedThisRound(uint syncID, out NetworkScore score)
		{
			score = default;
			if (ScoreAwardedThisRound == null)
			{
				return false;
			}
			foreach (NetworkScore entry in ScoreAwardedThisRound)
			{
				if (entry.SyncId == syncID)
				{
					score = entry;
					return true;
				}
			}
			return false;
		}

		public void SortTotalScores()
		{
			if (TotalScores != null)
			{
				TotalScores.Sort(ComparisonFunc);
			}
		}

		public void ChangeSyncId(uint oldSyncId, uint newSyncId)
		{
			ChangeSyncIdInList(TotalScores, oldSyncId, newSyncId);
			ChangeSyncIdInList(ScoreAwardedThisRound, oldSyncId, newSyncId);
			ChangeSyncIdInList(PreviousSortedTotalScores, oldSyncId, newSyncId);
		}

		private void ChangeSyncIdInList(List<NetworkScore> scoreList, uint oldSyncId, uint newSyncId)
		{
			if (scoreList == null)
			{
				return;
			}
			for (int i = 0; i < scoreList.Count; i++)
			{
				NetworkScore score = scoreList[i];
				if (score.SyncId == oldSyncId)
				{
					score.SyncId = newSyncId;
					scoreList[i] = score;
				}
			}
		}

		private int ComparisonFunc(NetworkScore totalScore1, NetworkScore totalScore2)
		{
			if (totalScore1.Score == totalScore2.Score)
			{
				bool has1 = GetScoreAwardedThisRound(totalScore1.SyncId, out NetworkScore round1);
				bool has2 = GetScoreAwardedThisRound(totalScore2.SyncId, out NetworkScore round2);
				if (!has1 || !has2)
				{
					return has1 ? -1 : 1;
				}
				return round2.Score.CompareTo(round1.Score);
			}
			return totalScore2.Score.CompareTo(totalScore1.Score);
		}
	}
}
