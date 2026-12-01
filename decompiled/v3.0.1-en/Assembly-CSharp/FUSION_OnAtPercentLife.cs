using System;
using HutongGames.PlayMaker;

// Token: 0x02000694 RID: 1684
[ActionCategory("Fusion AI")]
public class FUSION_OnAtPercentLife : FUSION_EventListener<CappedResourceUpdateEvent>
{
	// Token: 0x060033F5 RID: 13301 RVA: 0x001268E4 File Offset: 0x00124AE4
	protected override void OnEventReceived()
	{
		if (this.evt.resource.Type != eResourceType.Health)
		{
			return;
		}
		if (this.evt.resource.PreviousValue / this.evt.resource.MaxValue.Value > this.percentage.Value && this.evt.resource.Value / this.evt.resource.MaxValue.Value <= this.percentage.Value)
		{
			this.storeGameObject.Value = this.evt.target;
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003BFE RID: 15358
	public FsmFloat percentage;

	// Token: 0x04003BFF RID: 15359
	[UIHint(UIHint.Variable)]
	public FsmGameObject storeGameObject;

	// Token: 0x04003C00 RID: 15360
	public FsmEvent callEvent;
}
