using System.Collections.Generic;

namespace Core.Networking
{
	public class NetworkVoteUpdate
	{
		public List<NetworkVote> Votes;

		public NetworkVoteUpdate()
		{
			Votes = new List<NetworkVote>(12);
		}

		public void Clear()
		{
			Votes.Clear();
		}

		public void Set(HostVoteUpdate update)
		{
			Clear();
			int count = update.VotesLength;
			for (int i = 0; i < count; i++)
			{
				Vote? vote = update.Votes(i);
				if (vote.HasValue)
				{
					Vote value = vote.Value;
					Votes.Add(new NetworkVote
					{
						SyncId = value.SyncId,
						Data = value.Data,
						Type = (NetworkVote.VoteType)value.Type,
					});
				}
			}
		}

		public void Set(List<NetworkVote> votes)
		{
			Clear();
			if (votes != null)
			{
				for (int i = 0; i < votes.Count; i++)
				{
					Votes.Add(votes[i]);
				}
			}
		}
	}
}
