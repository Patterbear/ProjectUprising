using System;
using HutongGames.PlayMaker;

// Token: 0x0200065B RID: 1627
[ActionCategory("Fusion Tutorial")]
public class FUSION_MapWaypointSelectedEventListener : FUSION_EventListener<MapWaypointSelectedEvent>
{
	// Token: 0x06003364 RID: 13156 RVA: 0x00124800 File Offset: 0x00122A00
	protected override void OnEventReceived()
	{
		base.Fsm.Event(this.onEventReceived);
	}

	// Token: 0x04003B5B RID: 15195
	public FsmEvent onEventReceived;
}
