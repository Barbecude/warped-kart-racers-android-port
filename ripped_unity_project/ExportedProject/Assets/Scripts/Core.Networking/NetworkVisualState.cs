using System;

namespace Core.Networking
{
	[Serializable]
	public struct NetworkVisualState
	{
		public enum VisualState
		{
			None = 0,
			Spinning = 1,
			Flip = 4,
			Boosting = 8,
			Drifting = 16,
			Grounded = 32,
			Flying = 64,
			DriftBoostStartedLeftSide = 128,
			DriftBoostLevel1 = 256,
			DriftBoostLevel2 = 512,
			DriftBoostLevel3 = 1024,
			Invuln = 2048,
			HitInvuln = 4096,
		}

		// Compat enum preserved for Atlas.Gameplay.Kart.KartVisualAnimation
		public enum VisualStateFlags
		{
			None = 0,
			HitSpin = 1,
			HitFlip = 4,
			Boosting = 8,
			Drifting = 16,
			Grounded = 32,
			Flying = 64,
			Gliding = 64,
			DriftLeft = 128,
			DriftLevel1 = 256,
			DriftLevel2 = 512,
			DriftLevel3 = 1024,
			Invuln = 2048,
			HitInvuln = 4096,
		}

		public ushort Flags;
		public byte HopCounter;
		public byte HopBoostCounter;
		public byte RespawnCounter;
		public sbyte SteeringWheel;

		public bool IsSet(VisualState state)
		{
			return (Flags & (ushort)state) != 0;
		}

		public bool IsSet(VisualStateFlags state)
		{
			return (Flags & (ushort)state) != 0;
		}

		public void SetFlag(VisualState state)
		{
			Flags |= (ushort)state;
		}

		public void SetFlag(VisualStateFlags state)
		{
			Flags |= (ushort)state;
		}
	}
}
