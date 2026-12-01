using System;
using UnityEngine;

// Token: 0x020009E4 RID: 2532
public abstract class SlotGroupController<T> : SlotGroupController where T : GearInstance
{
	// Token: 0x140000D3 RID: 211
	// (add) Token: 0x06004D2C RID: 19756 RVA: 0x0018C668 File Offset: 0x0018A868
	// (remove) Token: 0x06004D2D RID: 19757 RVA: 0x0018C684 File Offset: 0x0018A884
	public event Action<SlotGroupController> DataChanged;

	// Token: 0x06004D2E RID: 19758 RVA: 0x0018C6A0 File Offset: 0x0018A8A0
	public override void OnDragDropStart()
	{
		for (int i = 0; i < this.dragDropDetectors.Length; i++)
		{
			this.dragDropDetectors[i].gameObject.SetActive(true);
			this.dragDropDetectors[i].GetComponent<UIWidget>().depth = 1000;
		}
	}

	// Token: 0x06004D2F RID: 19759 RVA: 0x0018C6F0 File Offset: 0x0018A8F0
	public virtual void OnDragDropStart(T gear)
	{
		this.OnDragDropStart();
		this.SetHighlightForGear(gear);
	}

	// Token: 0x06004D30 RID: 19760 RVA: 0x0018C700 File Offset: 0x0018A900
	public override void OnDragDropEnd()
	{
		for (int i = 0; i < this.dragDropDetectors.Length; i++)
		{
			this.dragDropDetectors[i].gameObject.SetActive(false);
			this.dragDropDetectors[i].GetComponent<UIWidget>().depth = 1000;
		}
		this.SetHighlightForGear((T)((object)null));
	}

	// Token: 0x06004D31 RID: 19761 RVA: 0x0018C75C File Offset: 0x0018A95C
	public override void HandleDrop(FusionDragDropItem dropped)
	{
		T gearInstance = dropped.originalGearController.gameObject.GetComponent<GearController<T>>().GearInstance;
		int num = this.FindMostRelevantSlot(gearInstance, dropped.transform.position);
		if (num >= 0 || this.ignoreSlots)
		{
			this.HandleDropAction(dropped.actions, gearInstance, num);
		}
	}

	// Token: 0x06004D32 RID: 19762 RVA: 0x0018C7B4 File Offset: 0x0018A9B4
	protected void HandleDropAction(FusionDragDropItem.eDragDropAction[] actions, T gear, int slot)
	{
		foreach (FusionDragDropItem.eDragDropAction eDragDropAction in actions)
		{
			FusionDragDropItem.eDragDropAction eDragDropAction2 = eDragDropAction;
			if (eDragDropAction2 != FusionDragDropItem.eDragDropAction.Equip)
			{
				if (eDragDropAction2 == FusionDragDropItem.eDragDropAction.Unequip)
				{
					this.UnequipGearOnSlot(gear, slot);
				}
			}
			else
			{
				this.EquipGearOnSlot(gear, slot);
			}
		}
	}

	// Token: 0x06004D33 RID: 19763 RVA: 0x0018C80C File Offset: 0x0018AA0C
	public sealed override void ClearSlot(int slotIndex)
	{
		this.UnequipGearOnSlot((T)((object)null), slotIndex);
	}

	// Token: 0x06004D34 RID: 19764 RVA: 0x0018C81C File Offset: 0x0018AA1C
	public void RefreshElementVFX()
	{
		this.UpdateSlots();
	}

	// Token: 0x06004D35 RID: 19765 RVA: 0x0018C824 File Offset: 0x0018AA24
	public void RemoveGear(T gear)
	{
		for (int i = 0; i < this.slots.Length; i++)
		{
			if (this.slots[i].GearInstance == gear)
			{
				this.EquipGearOnSlot((T)((object)null), i);
				return;
			}
		}
	}

	// Token: 0x06004D36 RID: 19766 RVA: 0x0018C878 File Offset: 0x0018AA78
	public bool EquipGear(T gear, bool requireEmpty)
	{
		for (int i = 0; i < this.slots.Length; i++)
		{
			if (!requireEmpty || this.slots[i].GearInstance == null)
			{
				if (this.slots[i].IsRelevantForGear(gear))
				{
					this.EquipGearOnSlot(gear, i);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004D37 RID: 19767 RVA: 0x0018C8E0 File Offset: 0x0018AAE0
	public T GetInstanceForSlot(int slot)
	{
		return this.slots[slot].GearInstance;
	}

	// Token: 0x06004D38 RID: 19768 RVA: 0x0018C8F0 File Offset: 0x0018AAF0
	public bool HasGear(T gearInstance)
	{
		for (int i = 0; i < this.slots.Length; i++)
		{
			if (gearInstance.IsEqual(this.slots[i].GearInstance))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004D39 RID: 19769 RVA: 0x0018C940 File Offset: 0x0018AB40
	protected virtual void EquipGearOnSlot(T instance, int slot)
	{
	}

	// Token: 0x06004D3A RID: 19770 RVA: 0x0018C944 File Offset: 0x0018AB44
	protected virtual void UnequipGearOnSlot(T instance, int slot)
	{
	}

	// Token: 0x06004D3B RID: 19771
	protected abstract T[] GetSlotContents();

	// Token: 0x06004D3C RID: 19772 RVA: 0x0018C948 File Offset: 0x0018AB48
	protected void RefreshSlots()
	{
		T[] slotContents = this.GetSlotContents();
		if (slotContents != null)
		{
			for (int i = 0; i < slotContents.Length; i++)
			{
				if (i < this.slots.Length && this.slots[i] != null)
				{
					this.slots[i].Refresh();
				}
			}
		}
	}

	// Token: 0x06004D3D RID: 19773 RVA: 0x0018C9A4 File Offset: 0x0018ABA4
	protected virtual void UpdateSlots()
	{
		T[] slotContents = this.GetSlotContents();
		if (slotContents != null)
		{
			for (int i = 0; i < slotContents.Length; i++)
			{
				if (i < this.slots.Length && this.slots[i] != null)
				{
					this.slots[i].SetCharacter(this._record);
					this.slots[i].SetDisplayMode(base.MainDisplayMode);
					this.slots[i].SetGear(slotContents[i]);
					ItemInstance itemInstance = slotContents[i] as ItemInstance;
					if (itemInstance != null)
					{
						InventoryItemController inventoryItemController = this.slots[i].gearController as InventoryItemController;
						if (inventoryItemController != null)
						{
							bool flag = InventoryItemController.SameElementType(base.ElementTypes, itemInstance);
							inventoryItemController.UpdateElementHighLight(flag);
							inventoryItemController.ShowElementHighLight = flag;
						}
					}
				}
			}
		}
		if (this.DataChanged != null)
		{
			this.DataChanged(this);
		}
	}

	// Token: 0x06004D3E RID: 19774 RVA: 0x0018CAA0 File Offset: 0x0018ACA0
	protected override void Awake()
	{
		base.Awake();
		this.slots = new SlotController<T>[this.slots.Length];
		for (int i = 0; i < this.slots.Length; i++)
		{
			this.slots[i] = (this.slots[i] as SlotController<T>);
		}
		this.OnDragDropEnd();
	}

	// Token: 0x06004D3F RID: 19775 RVA: 0x0018CAFC File Offset: 0x0018ACFC
	private void SetHighlightForGear(T gear)
	{
		this._gearSelectedForHighlight = gear;
		this.UpdateHighlight();
	}

	// Token: 0x06004D40 RID: 19776 RVA: 0x0018CB0C File Offset: 0x0018AD0C
	private void UpdateHighlight()
	{
		for (int i = 0; i < this.slots.Length; i++)
		{
			if (this._gearSelectedForHighlight == null)
			{
				this.slots[i].SetHighlight(false);
			}
			else
			{
				this.slots[i].SetHighlight(this.slots[i].IsRelevantForGear(this._gearSelectedForHighlight));
			}
		}
	}

	// Token: 0x06004D41 RID: 19777 RVA: 0x0018CB78 File Offset: 0x0018AD78
	protected int FindMostRelevantSlot(T gearDropped, Vector3 droppedPosition)
	{
		float num = float.PositiveInfinity;
		int result = -1;
		for (int i = 0; i < this.slots.Length; i++)
		{
			if (this.slots[i].IsRelevantForGear(gearDropped))
			{
				float sqrMagnitude = (droppedPosition - this.slots[i].transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = i;
				}
			}
		}
		return result;
	}

	// Token: 0x040051B5 RID: 20917
	protected new SlotController<T>[] slots;

	// Token: 0x040051B6 RID: 20918
	private T _gearSelectedForHighlight;
}
