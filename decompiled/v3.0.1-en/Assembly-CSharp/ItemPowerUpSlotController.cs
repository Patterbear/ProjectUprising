using System;
using EB;
using UnityEngine;

// Token: 0x02000767 RID: 1895
public class ItemPowerUpSlotController : SlotController<ItemInstance>
{
	// Token: 0x1700077C RID: 1916
	// (get) Token: 0x06003784 RID: 14212 RVA: 0x001391D8 File Offset: 0x001373D8
	public override int SlotNumber
	{
		get
		{
			return this.slotNumber;
		}
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x001391E0 File Offset: 0x001373E0
	public override bool IsRelevantForGear(ItemInstance gearInstance)
	{
		return base.GearInstance == null;
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x001391EC File Offset: 0x001373EC
	protected override void Awake()
	{
		base.Awake();
		if (this.gearController == null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_InventoryItem_Container");
			this.gearController = NGUITools.AddChild(base.gameObject, gameObject).GetComponent<InventoryItemController>();
			this.gearController.gameObject.SetActive(false);
			Assets.Unload(gameObject);
		}
	}

	// Token: 0x04004053 RID: 16467
	public int slotNumber;
}
