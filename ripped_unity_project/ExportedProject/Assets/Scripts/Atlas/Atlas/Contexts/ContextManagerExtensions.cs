using System.Collections.Generic;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay;
using Atlas.Gameplay.Kart;
using Atlas.Networking;
using Atlas.Stats;
using Core.Definitions;

namespace Atlas.Contexts
{
	public static class ContextManagerExtensions
	{
		public static GameContextInfoBase ContextToInfoBase(GameContextDefinition context, MapDefinition map)
		{
			return null;
		}

		public static GameContextInfoBase ContextToInfoBase(GameContextDefinition context, EventDefinition eventDefinition)
		{
			return null;
		}

		public static GameContextInfoBase ContextToInfoBase(GameContextDefinition context, EventDefinition eventDefinition, AtlasDefinitions atlasDefinitions, SeasonsManager seasonsManager, UnlockManager unlockManager)
		{
			return null;
		}

		public static KartLoadout GetRandomKartLoadout(AtlasDefinitions atlasDefinitions, UnlockManager unlockManager)
		{
			return default;
		}

		public static NetworkLoadout GetRandomNetworkLoadout(AtlasDefinitions atlasDefinitions)
		{
			return default;
		}

		public static List<NetworkLoadout> KartLoadoutsToNetworkLoadouts(List<KartLoadout> kartLoadouts)
		{
			return null;
		}

		public static List<KartLoadout> NetworkLoadoutsToKartLoadouts(List<NetworkLoadout> networkLoadouts)
		{
			return null;
		}

		public static List<NetworkLoadout> GetNetworkAILoadout(AtlasDefinitions atlasDefinitions, SeasonsManager seasonsManager, UnlockManager unlockManager, int numberOfAi, List<NetworkLoadout> playerNetworkLoadouts)
		{
			return null;
		}

		public static List<KartLoadout> ResolveLoadoutFromLoadoutDefinition(AtlasDefinitions atlasDefinitions, SeasonsManager seasonsManager, UnlockManager unlockManager, LoadoutSetDefinition definition, int numberOfAi, KartLoadout localPlayerLoadout)
		{
			return null;
		}
	}
}
