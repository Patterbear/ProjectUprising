using System;
using HutongGames.PlayMaker;

// Token: 0x020006D5 RID: 1749
[ActionCategory("Fusion Tutorial")]
public class FUSION_ItemEquipped : FUSION_EventListener<ItemEquippedEvent>
{
	// Token: 0x060034A7 RID: 13479 RVA: 0x001293A0 File Offset: 0x001275A0
	public override void OnEnter()
	{
		base.OnEnter();
		CharacterManager.Instance.CurrentCharacter.EquipmentRecord.SetItemInSlot(this.itemType, null);
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x001293D0 File Offset: 0x001275D0
	protected override void OnEventReceived()
	{
		if (this.evt.ItemInstance != null && this.evt.ItemInstance.Model.slot == this.itemType)
		{
			base.Fsm.Event(this.onItemEquipped);
		}
	}

	// Token: 0x04003CBA RID: 15546
	public FsmEvent onItemEquipped;

	// Token: 0x04003CBB RID: 15547
	public eItemSlot itemType;
}
