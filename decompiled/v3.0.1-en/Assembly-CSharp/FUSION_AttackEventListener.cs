using System;
using HutongGames.PlayMaker;

// Token: 0x02000661 RID: 1633
[ActionCategory("Fusion AI")]
public class FUSION_AttackEventListener : FUSION_EventListener<OnDamageEvent>
{
	// Token: 0x06003371 RID: 13169 RVA: 0x00124A94 File Offset: 0x00122C94
	protected override void OnEventReceived()
	{
		if (this.evt.attacker == base.Owner)
		{
			this.damageAmount.Value = this.evt.damageAmount;
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003B68 RID: 15208
	public FsmFloat damageAmount;

	// Token: 0x04003B69 RID: 15209
	public FsmEvent callEvent;
}
