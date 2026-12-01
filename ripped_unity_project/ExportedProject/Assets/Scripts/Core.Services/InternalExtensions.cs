using System;
using System.Globalization;

namespace Core.Services
{
	public static class Extensions
	{
		public static string ToStringSafe(this DateTime date)
		{
			return date.ToString(CultureInfo.InvariantCulture);
		}

		public static string ToStringSafe(this DateTime date, string format)
		{
			return date.ToString(format, CultureInfo.InvariantCulture);
		}

		public static string Print(this Player player)
		{
			return string.Format("{{Id={0} Name={1} SyncId={2}}}", player.Id, player.DisplayName, player.SyncId);
		}

		public static string Print(this Group group)
		{
			string members = string.Empty;
			int len = group.OtherMembersLength;
			for (int i = 0; i < len; i++)
			{
				Player? member = group.OtherMembers(i);
				if (member.HasValue)
				{
					members += member.Value.Print();
				}
			}
			string leaderStr = group.Leader.HasValue ? group.Leader.Value.Print() : "None";
			return string.Concat("{Id=", group.Id, " Leader=", leaderStr, " OtherMembers=[", members, "]}");
		}

		public static string Print(this Match match)
		{
			string players = string.Empty;
			int len = match.OtherPlayersLength;
			for (int i = 0; i < len; i++)
			{
				Player? player = match.OtherPlayers(i);
				if (player.HasValue)
				{
					players += player.Value.Print();
				}
			}
			return string.Format("{{Id={0} Type={1} OtherPlayers=[{2}] Host={3}}}", match.Id, match.MatchType, players, match.Host);
		}

		public static string Print(this Achievement achievement)
		{
			return string.Format("{{Id={0} Title={1} {2}% Completed={3}}}", achievement.Id, achievement.Title, achievement.PercentComplete, achievement.Completed);
		}

		public static string Print(this Achievements achievements)
		{
			string items = string.Empty;
			int len = achievements.DataLength;
			for (int i = 0; i < len; i++)
			{
				Achievement? a = achievements.Data(i);
				if (a.HasValue)
				{
					items += a.Value.Print();
				}
			}
			return string.Concat("{Achievements=[", items, "]}");
		}

		public static string Print(this LeaderboardScore score)
		{
			string playerStr = score.Player.HasValue ? score.Player.Value.Print() : "None";
			return string.Format(
				"{{Rank={0} Value={1} Player={2} Context={3} FormattedValue={4}}}",
				score.Rank,
				score.Value,
				playerStr,
				score.Context,
				score.FormattedValue
			);
		}

		public static string Print(this LeaderboardScores scores)
		{
			string dataStr = string.Empty;
			int len = scores.DataLength;
			for (int i = 0; i < len; i++)
			{
				LeaderboardScore? s = scores.Data(i);
				if (s.HasValue)
				{
					dataStr += s.Value.Print();
				}
			}
			string res = string.Format("{{MaxRange={0}", scores.MaxRange);
			string curOcc = scores.CurrentOccurrence.HasValue ? scores.CurrentOccurrence.Value.Print() : "None";
			string localScore = scores.LocalPlayerScore.HasValue ? scores.LocalPlayerScore.Value.Print() : "None";
			string prevOcc = scores.PreviousOccurrence.HasValue ? scores.PreviousOccurrence.Value.Print() : "None";
			res = string.Concat(res, " CurrentOccurrence=", curOcc);
			res = string.Concat(res, " LocalPlayerScore=", localScore);
			res = string.Concat(res, " PreviousOccurrence=", prevOcc);
			return string.Concat(res, " Data=[", dataStr, "]}");
		}

		public static string Print(this SaveFile saveFile)
		{
			return string.Format(
				"{{Dirty={0} Deleted={1} LastUpdatedAt={2} DeviceName={3} Size={4} }}",
				saveFile.Dirty,
				saveFile.Deleted,
				saveFile.LastUpdatedAt,
				saveFile.DeviceName,
				saveFile.Size
			);
		}

		public static string Print(this Save save)
		{
			string localStr = save.Local.HasValue ? save.Local.Value.Print() : "None";
			if (save.RemoteConflict.HasValue)
			{
				return string.Format("{{Index={0} Local={1} RemoteConflict={2}}}", save.Index, localStr, save.RemoteConflict.Value.Print());
			}
			return string.Format("{{Index={0} Local={1}}}", save.Index, localStr);
		}

		public static string Print(this Saves saves)
		{
			string items = string.Empty;
			int len = saves.DataLength;
			for (int i = 0; i < len; i++)
			{
				Save? s = saves.Data(i);
				if (s.HasValue)
				{
					items += s.Value.Print();
				}
			}
			return string.Concat("{Saves=[", items, "]}");
		}

		public static string Print(this LeaderboardOccurrence occurrence)
		{
			string start = DateTimeOffset.FromUnixTimeSeconds(occurrence.StartDate).UtcDateTime.ToStringSafe();
			string next = DateTimeOffset.FromUnixTimeSeconds(occurrence.NextStartDate).UtcDateTime.ToStringSafe();
			return string.Concat("{StartDate=", start, "(UTC) NextStartDate=", next, "(UTC)}");
		}

		public static string Print(this Leaderboard leaderboard)
		{
			string curOcc = leaderboard.CurrentOccurrence.HasValue ? leaderboard.CurrentOccurrence.Value.Print() : "None";
			string prevOcc = leaderboard.PreviousOccurrence.HasValue ? leaderboard.PreviousOccurrence.Value.Print() : "None";
			string s = string.Concat("{Id=", leaderboard.Id, " Title=", leaderboard.Title);
			s = string.Concat(s, " CurrentOccurrence=", curOcc);
			s = string.Concat(s, " PreviousOccurrence=", prevOcc);
			return string.Concat(s, "}");
		}

		public static string Print(this LeaderboardSets sets)
		{
			string items = string.Empty;
			int len = sets.DataLength;
			for (int i = 0; i < len; i++)
			{
				LeaderboardSet? set = sets.Data(i);
				if (set.HasValue)
				{
					items += set.Value.Print();
				}
			}
			return string.Concat("{Sets=[", items, "]}");
		}

		public static string Print(this LeaderboardSet set)
		{
			string leaderboards = string.Empty;
			int len = set.LeaderboardsLength;
			for (int i = 0; i < len; i++)
			{
				Leaderboard? lb = set.Leaderboards(i);
				if (lb.HasValue)
				{
					leaderboards = string.Concat(leaderboards, "[", lb.Value.Print(), "]");
				}
			}
			return string.Concat("{Id=", set.Id, " Title=", set.Title, " Leaderboards=[", leaderboards, "]}");
		}
	}
}
