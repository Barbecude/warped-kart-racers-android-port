namespace Core.Networking
{
	public enum ClientUpdates : byte
	{
		NONE = 0,
		ClientCarUpdate = 1,
		ClientVote = 2,
		ClientUsable = 3,
		ClientGameModeData = 4,
		ClientRequestUsable = 5,
		ClientStanding = 6,
	}
}
