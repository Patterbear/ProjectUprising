using System;
using HutongGames.PlayMaker;

// Token: 0x0200065C RID: 1628
[ActionCategory("Fusion AI")]
public class FUSION_AboutToDieEventListener : FUSION_EventListener<AboutToTakeDamageEvent>
{
	// Token: 0x06003366 RID: 13158 RVA: 0x0012481C File Offset: 0x00122A1C
	public override void OnEnter()
	{
		base.OnEnter();
		this._statsComp = base.Owner.GetComponent<StatsComponent>();
	}

	// Token: 0x06003367 RID: 13159 RVA: 0x00124838 File Offset: 0x00122A38
	protected override void OnEventReceived()
	{
		if (this._statsComp.HealthResource.Value + this.evt.damageAmount <= 0f)
		{
			base.Fsm.Event(this.onReceived);
		}
	}

	// Token: 0x04003B5C RID: 15196
	public FsmEvent onReceived;

	// Token: 0x04003B5D RID: 15197
	private StatsComponent _statsComp;
}
