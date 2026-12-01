using Atlas.Contexts;
using Atlas.Definitions;
using Atlas.Gameplay.Kart;
using Core.Application;
using UnityEngine;

namespace Atlas.Audio
{
	public class KartAudio
	{
		public enum EngineType
		{
			GENERIC = 0,
			MUSCLE = 1,
			TRACTOR = 2,
			SPORTS = 3,
			DIESEL = 4,
			ELECTRIC = 5
		}

		public enum BoostTypes
		{
			GENERIC = 0,
			FG_PETERCOPTER = 1,
			FG_BEARFORCE_ONE = 2,
			FG_DRAGWAGON = 3,
			AD_LEANMEANINTELMACHINE = 4,
			AD_UFGO = 5,
			AD_BAZOOKASHARK = 6,
			KH_SUPERMOWTOR = 7,
			KH_DALESDEADBUG = 8,
			KH_THEHILLOWEENER = 9,
			SO_TERRAFORMULA1 = 10,
			SO_WALLWHEELER = 11,
			SO_STUPIDHUMANVEHICLE = 12
		}

		public enum CollisionMaterials
		{
			None = 0,
			Concrete = 1,
			Wood = 2,
			Rock = 3,
			Rubber = 4,
			Metal = 5,
			Ice = 6,
			ZingDonutLarge = 7,
			ZingDonutSmall = 8,
			Hay = 9,
			Lego = 10
		}

		public EngineType Engine { get; set; }
		public AtlasAudioManager AudioManager { get; private set; }

		public void Init(KartComposite kartComposite, GameContextBase gameContext) { }
		public void DeInit() { }
		public void StartEngine(EngineType type) { Engine = type; }
		public void Update(IUpdateParams updateParams) { }
		public void LateUpdate(IUpdateParams updateParams) { }
		public void OnUsableHit() { }
		public void OnHitOtherKartWithUsable(UsableDefinition usableDefinition) { }
		public void EnterPortal(Transform portalTransform) { }
		public void ExitPortal(Transform portalTransform) { }
		public void PlayVoiceLine(string line) { }
		public void OnKartCollision(KartPhysicsCollisionInfo info) { }
		public void StartShuffle() { }
		public void StopShuffleCancelled() { }
		public void StopShuffleFinished() { }
		public void StopLaserCrackle() { }
	}
}

