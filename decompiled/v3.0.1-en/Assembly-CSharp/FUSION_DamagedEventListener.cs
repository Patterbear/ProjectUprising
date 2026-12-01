using System;
using HutongGames.PlayMaker;

// Token: 0x02000668 RID: 1640
[ActionCategory("Fusion AI")]
public class FUSION_DamagedEventListener : FUSION_EventListener<OnDamageEvent>
{
	// Token: 0x06003383 RID: 13187 RVA: 0x00124DF4 File Offset: 0x00122FF4
	protected override void OnEventReceived()
	{
		if (this.evt.target == base.Owner)
		{
			this.storeAttacker.Value = this.evt.attacker;
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003B7B RID: 15227
	public FsmGameObject storeAttacker;

	// Token: 0x04003B7C RID: 15228
	public FsmEvent callEvent;
}
