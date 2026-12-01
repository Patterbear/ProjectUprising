using System;
using HutongGames.PlayMaker;

// Token: 0x020006E6 RID: 1766
[ActionCategory("Fusion Tutorial")]
public class FUSION_SpiritEquipped : FUSION_EventListener<SpiritEquippedEvent>
{
	// Token: 0x060034CF RID: 13519 RVA: 0x00129850 File Offset: 0x00127A50
	protected override void OnEventReceived()
	{
		if (this.evt.SpiritSlot == this.slotType)
		{
			base.Fsm.Event(this.onSpiritEquipped);
		}
	}

	// Token: 0x04003CD5 RID: 15573
	public FsmEvent onSpiritEquipped;

	// Token: 0x04003CD6 RID: 15574
	public eSpiritEquipSlotType slotType;
}
