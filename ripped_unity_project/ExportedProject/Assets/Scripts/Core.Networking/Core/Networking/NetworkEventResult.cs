using System.Collections.Generic;

namespace Core.Networking
{
	public class NetworkEventResult
	{
		public List<NetworkScore> Scores;
		public List<NetworkEventFinishStanding> Standings;

		public NetworkEventResult()
		{
			Scores = new List<NetworkScore>(12);
			Standings = new List<NetworkEventFinishStanding>(8);
		}

		public void Set(HostEventResults results, NetworkSession session)
		{
			Clear();
			int roundScoresLength = results.RoundScoresLength;
			for (int i = 0; i < roundScoresLength; i++)
			{
				EventScore? roundScore = results.RoundScores(i);
				if (roundScore.HasValue)
				{
					EventScore value = roundScore.Value;
					Scores.Add(new NetworkScore
					{
						SyncId = value.SyncId,
						Score = (uint)value.RoundScore,
						Type = (NetworkScore.ScoreType)value.Type,
					});
				}
			}

			int standingsLength = results.StandingsLength;
			for (int i = 0; i < standingsLength; i++)
			{
				EventFinishStanding? finishStanding = results.Standings(i);
				if (finishStanding.HasValue && finishStanding.Value.Standing.HasValue)
				{
					EventFinishStanding finish = finishStanding.Value;
					EventStanding standing = finish.Standing.Value;
					Standings.Add(new NetworkEventFinishStanding
					{
						Standing = new NetworkEventStanding
						{
							SyncId = standing.SyncId,
							BattleScore = standing.BattleScore,
							TimeStamp = session.CreateTime(standing.TimeStamp),
							SplinePosition = standing.SplinePosition,
							Dnf = standing.Dnf,
						},
						TotalScore = (uint)finish.TotalScore,
					});
				}
			}
		}

		public void Set(List<NetworkScore> scores, List<NetworkEventFinishStanding> standings)
		{
			Clear();
			if (scores != null)
			{
				for (int i = 0; i < scores.Count; i++)
				{
					Scores.Add(scores[i]);
				}
			}
			if (standings != null)
			{
				for (int i = 0; i < standings.Count; i++)
				{
					Standings.Add(standings[i]);
				}
			}
		}

		public NetworkEventFinishStanding FindStandingBySyncId(uint syncId)
		{
			for (int i = 0; i < Standings.Count; i++)
			{
				if (Standings[i].Standing.SyncId == syncId)
				{
					return Standings[i];
				}
			}
			return default(NetworkEventFinishStanding);
		}

		public NetworkScore FindPositionScoreBySyncId(uint syncId)
		{
			for (int i = 0; i < Scores.Count; i++)
			{
				if (Scores[i].SyncId == syncId && Scores[i].Type == NetworkScore.ScoreType.Position)
				{
					return Scores[i];
				}
			}
			return default(NetworkScore);
		}

		public void Clear()
		{
			Scores.Clear();
			Standings.Clear();
		}

		public bool IsValid()
		{
			return Scores.Count > 0 || Standings.Count > 0;
		}
	}
}
