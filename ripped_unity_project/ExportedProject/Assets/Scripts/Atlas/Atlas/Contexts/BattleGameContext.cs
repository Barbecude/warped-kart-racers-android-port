using System.Collections;
using Atlas.Gameplay.Pickups;
using Atlas.Gameplay.Player;
using Atlas.UI.Screens;
using Core.Application;
using Core.Contexts;
using Core.Networking;

namespace Atlas.Contexts
{
	public class BattleGameContext : GameContextBase
	{
		public new const string ContextName = "BattleGameContext";

		private bool _allowFrenzy;
		private int _frenzyScoreMultiplier = 2;
		private int _frenzyDurationMs = 30000;
		private bool _isFrenzyActive;

		public bool AllowFrenzy
		{
			set { _allowFrenzy = value; }
		}

		public override int ScorePerHit => _isFrenzyActive ? _frenzyScoreMultiplier : 1;
		public PickupManager PickupBoxManager => PickupManager;

		public bool IsFrenzyActive() => _isFrenzyActive;

		public override string GetContextName()
		{
			return ContextName;
		}

		public override IEnumerator OnInit(IContextInfo info, DependencyManager dependencyManager)
		{
			yield return base.OnInit(info, dependencyManager);
		}

		public override IEnumerator OnDeInit()
		{
			yield return base.OnDeInit();
		}

		public override void OnLateUpdate(IUpdateParams updateParams)
		{
			base.OnLateUpdate(updateParams);
		}

		public override float GetRankingForPlayer(GameContextPlayer player, out NetworkSessionTime timeStamp)
		{
			timeStamp = default;
			return player != null ? player.NumWeaponHits : 0f;
		}

		public override void SetupGameContextScreen(GameInProgressScreen screen, GameInProgressScreenBehaviour screenBehaviour)
		{
			base.SetupGameContextScreen(screen, screenBehaviour);
		}
	}
}
