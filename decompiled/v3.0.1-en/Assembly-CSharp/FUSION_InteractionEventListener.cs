using System;
using HutongGames.PlayMaker;

// Token: 0x02000689 RID: 1673
[ActionCategory("Fusion AI")]
public class FUSION_InteractionEventListener : FUSION_EventListener<OnInteractEvent>
{
	// Token: 0x060033D7 RID: 13271 RVA: 0x00126174 File Offset: 0x00124374
	protected override void OnEventReceived()
	{
		if (this.evt.interactable == base.Owner)
		{
			this.storePlayer.Value = this.evt.player;
			base.Fsm.Event(this.callEvent);
		}
	}

	// Token: 0x04003BD7 RID: 15319
	public FsmGameObject storePlayer;

	// Token: 0x04003BD8 RID: 15320
	public FsmEvent callEvent;
}
