using System;

// Token: 0x0200075C RID: 1884
public class EquipmentTooltipController : TooltipController, ITooltipController<ItemInstance>, ITooltipController
{
	// Token: 0x06003713 RID: 14099 RVA: 0x00136690 File Offset: 0x00134890
	public void SetTooltipData(ItemInstance item)
	{
		if (item == null)
		{
			DebugSystem.LogError("Null equipment!");
			return;
		}
		ItemInventoryComponent component = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		ItemInstance itemInstance = component.GetItem(item.Model.slot);
		if (itemInstance == null && item.Model.itemArt.IsWeapon)
		{
			itemInstance = component.DefaultWeapon;
		}
		this.itemStats.SetItem(item, true, itemInstance);
		if (itemInstance != null && itemInstance != item)
		{
			this._comparisonTooltip.gameObject.SetActive(true);
			this._comparisonTooltip.itemStats.SetItem(itemInstance, false, null);
		}
		else
		{
			this._comparisonTooltip.gameObject.SetActive(false);
		}
	}

	// Token: 0x04003FEF RID: 16367
	public UIItemStats itemStats;

	// Token: 0x04003FF0 RID: 16368
	public EquipmentTooltipController _comparisonTooltip;
}
