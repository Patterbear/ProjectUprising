using System;
using HutongGames.PlayMaker;

// Token: 0x02000695 RID: 1685
[Tooltip("Listens to the OnDeath event and provides the associated information")]
[ActionCategory("Fusion AI")]
public class FUSION_OnDamageListener : FUSION_EventListener<OnDamageEvent>
{
	// Token: 0x060033F7 RID: 13303 RVA: 0x001269A4 File Offset: 0x00124BA4
	protected override void OnEventReceived()
	{
		this.storeDamaged.Value = this.evt.target;
		this.storeAttacker.Value = this.evt.attacker;
		this.storeDamageAmount.Value = this.evt.damageAmount;
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003C01 RID: 15361
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeDamaged;

	// Token: 0x04003C02 RID: 15362
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeAttacker;

	// Token: 0x04003C03 RID: 15363
	[UIHint(UIHint.Variable)]
	public FsmFloat storeDamageAmount;

	// Token: 0x04003C04 RID: 15364
	public FsmEvent callEvent;
}
