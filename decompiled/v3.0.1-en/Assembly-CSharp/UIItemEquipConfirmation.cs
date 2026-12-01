using System;

// Token: 0x0200076F RID: 1903
public class UIItemEquipConfirmation : FusionScreenUI
{
	// Token: 0x060037C4 RID: 14276 RVA: 0x0013A87C File Offset: 0x00138A7C
	public void SetItem(InventoryUIController invUIController, ItemInstance currentItem, ItemInstance itemToEquip)
	{
		this.beforeStats.SetItem(currentItem, false, null);
		this.afterStats.SetItem(itemToEquip, true, currentItem);
		this._item = itemToEquip;
		this._invUIController = invUIController;
	}

	// Token: 0x060037C5 RID: 14277 RVA: 0x0013A8B4 File Offset: 0x00138AB4
	public void OnEquipClicked()
	{
		base.Close();
		if (this._invUIController != null && this._item != null)
		{
			this._invUIController.EquipItem(this._item);
		}
	}

	// Token: 0x0400408C RID: 16524
	public UIItemStats beforeStats;

	// Token: 0x0400408D RID: 16525
	public UIItemStats afterStats;

	// Token: 0x0400408E RID: 16526
	private ItemInstance _item;

	// Token: 0x0400408F RID: 16527
	private InventoryUIController _invUIController;
}
