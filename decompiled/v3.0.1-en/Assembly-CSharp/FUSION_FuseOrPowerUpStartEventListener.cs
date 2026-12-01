using System;
using HutongGames.PlayMaker;

// Token: 0x02000659 RID: 1625
public class FUSION_FuseOrPowerUpStartEventListener : FUSION_EventListener<FuseOrPowerUpStartEvent>
{
	// Token: 0x06003360 RID: 13152 RVA: 0x00124798 File Offset: 0x00122998
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.callOnReceived);
		base.Finish();
	}

	// Token: 0x04003B58 RID: 15192
	public FsmEvent callOnReceived;
}
