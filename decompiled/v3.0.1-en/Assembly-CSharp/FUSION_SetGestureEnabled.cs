using System;
using HutongGames.PlayMaker;

// Token: 0x020006E2 RID: 1762
[ActionCategory("Fusion Tutorial")]
public class FUSION_SetGestureEnabled : FsmStateAction
{
	// Token: 0x060034C6 RID: 13510 RVA: 0x001296C0 File Offset: 0x001278C0
	public override void OnEnter()
	{
		base.OnEnter();
		if (this.gesture != eSpiritEquipSlotType.None && this.gesture != eSpiritEquipSlotType.Auto)
		{
			AbilityComponent abilityComponent = PlayerManager.LocalPlayerController().AbilityComponent;
			abilityComponent.SetGestureEnabled((eSlotNumber)this.gesture, this.enabled.Value);
		}
		base.Finish();
	}

	// Token: 0x04003CCF RID: 15567
	public eSpiritEquipSlotType gesture = eSpiritEquipSlotType.None;

	// Token: 0x04003CD0 RID: 15568
	public FsmBool enabled;
}
