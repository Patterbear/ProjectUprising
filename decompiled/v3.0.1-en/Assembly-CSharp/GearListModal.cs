using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200075D RID: 1885
public class GearListModal : FusionScreenUI
{
	// Token: 0x06003715 RID: 14101 RVA: 0x0013674C File Offset: 0x0013494C
	private void Awake()
	{
		this.inventoryItemPrefab = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_InventoryItem_Container");
		this.spiritItemPrefab = Assets.Load<GameObject>("UIPrefabs/Crew/UI_CrewItem_Container");
	}

	// Token: 0x06003716 RID: 14102 RVA: 0x0013677C File Offset: 0x0013497C
	protected override void OnDestroy()
	{
		Assets.Unload(this.inventoryItemPrefab);
		Assets.Unload(this.spiritItemPrefab);
	}

	// Token: 0x06003717 RID: 14103 RVA: 0x00136798 File Offset: 0x00134998
	public void Show(List<GearInstance> items)
	{
		foreach (GearInstance gearInstance in items)
		{
			if (gearInstance is SpiritInstance)
			{
				this.AddSpirit(gearInstance as SpiritInstance);
			}
			else if (gearInstance is ItemInstance)
			{
				this.AddItem(gearInstance as ItemInstance);
			}
			else
			{
				UnityEngine.Debug.LogError("Unknown implementation type for GearInstance (" + gearInstance.GetType().ToString() + "), could not show it!");
			}
		}
	}

	// Token: 0x06003718 RID: 14104 RVA: 0x0013684C File Offset: 0x00134A4C
	private void AddItem(ItemInstance item)
	{
		GameObject gameObject = NGUITools.AddChild(this.table.gameObject, this.inventoryItemPrefab);
		gameObject.GetComponent<InventoryItemController>().SetGearInstance(eGearDisplayMode.Reward, item);
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x00136880 File Offset: 0x00134A80
	private void AddSpirit(SpiritInstance spirit)
	{
		GameObject gameObject = NGUITools.AddChild(this.table.gameObject, this.spiritItemPrefab);
		gameObject.GetComponent<CrewItemController>().SetGearInstance(eGearDisplayMode.Reward, spirit);
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x001368B4 File Offset: 0x00134AB4
	public override bool TakeBackButtonAction()
	{
		if (base.AllowBackButtonAndClose)
		{
			base.Close();
			return true;
		}
		return false;
	}

	// Token: 0x04003FF1 RID: 16369
	public UITable table;

	// Token: 0x04003FF2 RID: 16370
	private GameObject inventoryItemPrefab;

	// Token: 0x04003FF3 RID: 16371
	private GameObject spiritItemPrefab;
}
