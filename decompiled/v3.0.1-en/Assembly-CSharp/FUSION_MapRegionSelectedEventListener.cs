using System;
using HutongGames.PlayMaker;

// Token: 0x0200065A RID: 1626
[ActionCategory("Fusion Tutorial")]
public class FUSION_MapRegionSelectedEventListener : FUSION_EventListener<MapRegionSelectedEvent>
{
	// Token: 0x06003362 RID: 13154 RVA: 0x001247BC File Offset: 0x001229BC
	protected override void OnEventReceived()
	{
		if (this.evt.regionModel.id == this.filterRegion)
		{
			base.Fsm.Event(this.onEventReceived);
		}
	}

	// Token: 0x04003B59 RID: 15193
	public FsmEvent onEventReceived;

	// Token: 0x04003B5A RID: 15194
	public int filterRegion;
}
