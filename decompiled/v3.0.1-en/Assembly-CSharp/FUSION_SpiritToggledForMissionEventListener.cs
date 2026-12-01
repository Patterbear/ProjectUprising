using System;
using HutongGames.PlayMaker;

// Token: 0x020006E8 RID: 1768
[ActionCategory("Fusion Tutorial")]
public class FUSION_SpiritToggledForMissionEventListener : FUSION_EventListener<SpiritToggledForMissionEvent>
{
	// Token: 0x060034D3 RID: 13523 RVA: 0x001298A0 File Offset: 0x00127AA0
	protected override void OnEventReceived()
	{
		if (this.evt.IsAdded == this.isAdded)
		{
			base.Fsm.Event(this.eventToCall);
		}
	}

	// Token: 0x04003CD8 RID: 15576
	public FsmEvent eventToCall;

	// Token: 0x04003CD9 RID: 15577
	public bool isAdded;
}
