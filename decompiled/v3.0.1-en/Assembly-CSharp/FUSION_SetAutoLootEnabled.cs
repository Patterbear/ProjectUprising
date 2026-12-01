using System;
using HutongGames.PlayMaker;

// Token: 0x020006E1 RID: 1761
[ActionCategory("Fusion Tutorial")]
public class FUSION_SetAutoLootEnabled : FsmStateAction
{
	// Token: 0x060034C4 RID: 13508 RVA: 0x00129680 File Offset: 0x00127880
	public override void OnEnter()
	{
		base.OnEnter();
		PlayerManager.LocalPlayerController().SetAutoPickupEnabled(this.enabled.Value);
		base.Finish();
	}

	// Token: 0x04003CCE RID: 15566
	public FsmBool enabled;
}
