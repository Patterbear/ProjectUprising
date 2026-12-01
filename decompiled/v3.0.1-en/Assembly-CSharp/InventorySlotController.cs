using System;
using EB;
using UnityEngine;

// Token: 0x020009D9 RID: 2521
public class InventorySlotController : SlotController<ItemInstance>
{
	// Token: 0x17000C97 RID: 3223
	// (get) Token: 0x06004CF4 RID: 19700 RVA: 0x0018BDB0 File Offset: 0x00189FB0
	public override int SlotNumber
	{
		get
		{
			return (int)this.slot;
		}
	}

	// Token: 0x06004CF5 RID: 19701 RVA: 0x0018BDB8 File Offset: 0x00189FB8
	public override bool IsRelevantForGear(ItemInstance gearInstance)
	{
		return gearInstance.Model.slot == this.slot.GetEquipmentSlotEquivalent();
	}

	// Token: 0x06004CF6 RID: 19702 RVA: 0x0018BDD4 File Offset: 0x00189FD4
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

	// Token: 0x0400517F RID: 20863
	public eInventoryEquipSlotType slot;
}
