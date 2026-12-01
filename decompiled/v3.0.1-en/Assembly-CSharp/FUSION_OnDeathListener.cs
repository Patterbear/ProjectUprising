using System;
using HutongGames.PlayMaker;

// Token: 0x02000696 RID: 1686
[Tooltip("Listens to the OnDeath event and provides the associated information")]
[ActionCategory("Fusion AI")]
public class FUSION_OnDeathListener : FUSION_EventListener<OnDeathEvent>
{
	// Token: 0x060033F9 RID: 13305 RVA: 0x00126A0C File Offset: 0x00124C0C
	protected override void OnEventReceived()
	{
		this.storeKilled.Value = this.evt.target;
		this.storeKiller.Value = this.evt.instigator;
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003C05 RID: 15365
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeKilled;

	// Token: 0x04003C06 RID: 15366
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeKiller;

	// Token: 0x04003C07 RID: 15367
	public FsmEvent callEvent;
}
