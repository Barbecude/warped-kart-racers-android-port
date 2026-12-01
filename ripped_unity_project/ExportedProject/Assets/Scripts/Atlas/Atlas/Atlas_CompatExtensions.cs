using System.Collections;
using System.Collections.Generic;
using Atlas.Contexts;
using Atlas.Definitions;
using Atlas.FrontEnd;
using Atlas.Gameplay.Kart;
using Atlas.League;
using Atlas.Networking;
using Atlas.Rendering;
using Atlas.Save;
using Atlas.Stats;
using Atlas.UI;
using Atlas.UI.Screens;
using Core.Application;
using Core.Assets;
using Core.Contexts;
using Core.Services;
using UnityEngine;

namespace Atlas
{
	public static class AtlasCompatExtensions
	{
		public static IEnumerator Init(this AtlasShaders s) { yield break; }
		public static void Init(this AtlasDefinitions d, AssetManager assetManager) { }
		public static IEnumerable<T> GetDefinitions<T>(this AtlasDefinitions d) => System.Array.Empty<T>();
		public static void Init(this AtlasStats s, AtlasDefinitions defs, ServicesManager services) { }
		public static void Update(this AtlasStats s) { }
		public static void Init(this KartCompositeFactory f, AtlasDefinitions defs, AssetManager am) { }
		public static IEnumerator WaitForAsset(this AssetManager am, string key) { yield break; }
		public static T GetLoadedAsset<T>(this AssetManager am, string key) where T : Object => null;
		public static void Init(this MPErrorManager m, Networking.Network n, MessageBoxManager mb) { }
		public static void Init(this VotingManager v, Networking.Network n, AtlasDefinitions d) { }
		public static void Update(this VotingManager v) { }
		public static void Init(this MatchMakingManager m, ServicesManager s, Networking.Network n) { }
		public static void Update(this MatchMakingManager m) { }
		public static IEnumerator Init(this DailyChallengeManager m, string cfg, SaveManager s, AtlasDefinitions d) { yield break; }
		public static void Update(this DailyChallengeManager m) { }
		public static void Init(this UnlockManager u, SaveManager s, AtlasDefinitions d) { }
		public static void Init(this SeasonsManager sm, SaveManager s, AtlasDefinitions d) { }
		public static void Init(this FTUEManager f, SaveManager s, AtlasDefinitions d) { }
		public static void Init(this LeagueManager l, SaveManager s, AtlasDefinitions d, ServicesManager sm) { }
		public static void Init(this Networking.Network n, ServicesManager sm, NetworkIdentifiers ni) { }
		public static void Update(this Networking.Network n) { }
		public static void Init(this AtlasUIManager u, GameObject prefab, Transform root, AtlasSharedScreenParams p) { }
		public static void RegisterScreen<T>(this AtlasUIManager u, string path) { }
		public static void Update(this AtlasUIManager u, UpdateParams p) { }
		public static void LateUpdate(this AtlasUIManager u, UpdateParams p) { }
		public static void Init(this TransitionManager t, AtlasUIManager u, string key) { }
		public static void Update(this TransitionManager t, UpdateParams p) { }
		public static void Init(this HostMigrationTransitionManager h, AtlasUIManager u, string key) { }
		public static void Update(this HostMigrationTransitionManager h, UpdateParams p) { }
		public static void Init(this ContextManagerTransitions c, ContextManager cm, TransitionManager tm) { }
		public static void Update(this ContextManagerTransitions c, UpdateParams p) { }
		public static void Init(this TopBarManager t, AtlasUIManager u) { }
		public static void Update(this TopBarManager t, UpdateParams p) { }
		public static void Init(this ToolTipManager t, AtlasUIManager u) { }
		public static void Update(this ToolTipManager t, UpdateParams p) { }
		public static void Init(this MessageBoxManager m, AtlasUIManager u) { }
		public static void Update(this MessageBoxManager m, UpdateParams p) { }
		public static void Init(this NotificationBoxManager n, AtlasUIManager u) { }
		public static void Update(this NotificationBoxManager n, UpdateParams p) { }
		public static void Init(this ToastManager t, AtlasUIManager u) { }
		public static void Update(this ToastManager t, UpdateParams p) { }
		public static void Init(this LeagueStarsBoxManager l, AtlasUIManager u) { }
		public static void Update(this LeagueStarsBoxManager l, UpdateParams p) { }
	}
}
