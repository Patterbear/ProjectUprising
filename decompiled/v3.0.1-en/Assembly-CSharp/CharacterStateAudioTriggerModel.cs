using System;

// Token: 0x02000221 RID: 545
[Serializable]
public class CharacterStateAudioTriggerModel
{
	// Token: 0x04000E7E RID: 3710
	public CharacterStateAudioTriggerModel.eTriggerState triggerState;

	// Token: 0x04000E7F RID: 3711
	public FusionAudio.eEvent audioEvent;

	// Token: 0x04000E80 RID: 3712
	public bool loop = true;

	// Token: 0x02000222 RID: 546
	public enum eTriggerState
	{
		// Token: 0x04000E82 RID: 3714
		None,
		// Token: 0x04000E83 RID: 3715
		Idle,
		// Token: 0x04000E84 RID: 3716
		Move,
		// Token: 0x04000E85 RID: 3717
		AttackTarget,
		// Token: 0x04000E86 RID: 3718
		ChaseTarget,
		// Token: 0x04000E87 RID: 3719
		MoveAndAttack,
		// Token: 0x04000E88 RID: 3720
		ChargeAttack,
		// Token: 0x04000E89 RID: 3721
		ChaseTargetSlot,
		// Token: 0x04000E8A RID: 3722
		PostSpawnLoop,
		// Token: 0x04000E8B RID: 3723
		SpecialAnimation
	}
}
