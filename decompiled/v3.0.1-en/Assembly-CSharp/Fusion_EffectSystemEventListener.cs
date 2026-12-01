using System;
using HutongGames.PlayMaker;

// Token: 0x0200066C RID: 1644
[ActionCategory("Fusion")]
public class Fusion_EffectSystemEventListener : FUSION_EventListener<EffectSystemEvent>
{
	// Token: 0x0600338C RID: 13196 RVA: 0x0012505C File Offset: 0x0012325C
	protected override void OnEventReceived()
	{
		this.storeVector3.Value = this.evt.targetPos;
		base.Fsm.Event(this.callEvent);
	}

	// Token: 0x04003B86 RID: 15238
	public FsmEvent callEvent;

	// Token: 0x04003B87 RID: 15239
	[UIHint(UIHint.Variable)]
	public FsmVector3 storeVector3;
}
