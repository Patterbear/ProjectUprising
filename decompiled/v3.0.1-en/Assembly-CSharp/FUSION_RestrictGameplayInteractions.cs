using System;
using HutongGames.PlayMaker;

// Token: 0x020006DE RID: 1758
[ActionCategory("Fusion Tutorial")]
public class FUSION_RestrictGameplayInteractions : FsmStateAction
{
	// Token: 0x060034BD RID: 13501 RVA: 0x001295D0 File Offset: 0x001277D0
	public override void OnEnter()
	{
		base.OnEnter();
		GameUtils.RestrictGameplayInteraction(this.preventMovement.Value, this.preventAttack.Value, this.preventInteraction.Value, this.preventAbilities.Value, this.keepCurrentDestination.Value);
		base.Finish();
	}

	// Token: 0x04003CC4 RID: 15556
	public FsmBool preventMovement;

	// Token: 0x04003CC5 RID: 15557
	public FsmBool preventAttack;

	// Token: 0x04003CC6 RID: 15558
	public FsmBool preventInteraction;

	// Token: 0x04003CC7 RID: 15559
	public FsmBool preventAbilities;

	// Token: 0x04003CC8 RID: 15560
	public FsmBool keepCurrentDestination;
}
