using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000768 RID: 1896
public class ItemPowerUpSlotGroupController : SlotGroupController<ItemInstance>
{
	// Token: 0x140000AC RID: 172
	// (add) Token: 0x06003788 RID: 14216 RVA: 0x0013926C File Offset: 0x0013746C
	// (remove) Token: 0x06003789 RID: 14217 RVA: 0x00139288 File Offset: 0x00137488
	public event Action onSacrificeChanged;

	// Token: 0x0600378A RID: 14218 RVA: 0x001392A4 File Offset: 0x001374A4
	public List<ItemInstance> GetItemsForSacrifice()
	{
		if (this._sacrificeItems == null)
		{
			return new List<ItemInstance>();
		}
		List<ItemInstance> list = new List<ItemInstance>();
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			if (this._sacrificeItems[i] != null)
			{
				list.Add(this._sacrificeItems[i]);
			}
		}
		return list;
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x00139300 File Offset: 0x00137500
	public int GetItemsForSacrificeCount()
	{
		int num = 0;
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			if (this._sacrificeItems[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x0013933C File Offset: 0x0013753C
	public void AutoEquipItem(ItemInstance item)
	{
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			if (this._sacrificeItems[i] == null)
			{
				this.EquipGearOnSlot(item, i);
				return;
			}
		}
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x00139378 File Offset: 0x00137578
	public void RemoveItem(ItemInstance item)
	{
		bool flag = this.RemoveItemInternal(item);
		if (flag)
		{
			if (this.onSacrificeChanged != null)
			{
				this.onSacrificeChanged();
			}
			this.UpdateSlots();
		}
	}

	// Token: 0x0600378E RID: 14222 RVA: 0x001393B0 File Offset: 0x001375B0
	public void ClearItems()
	{
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			this.SetItemInternal(null, i);
		}
		this.UpdateSlots();
		if (this.onSacrificeChanged != null)
		{
			this.onSacrificeChanged();
		}
	}

	// Token: 0x0600378F RID: 14223 RVA: 0x001393FC File Offset: 0x001375FC
	protected void OnEnable()
	{
		base.MainDisplayMode = eGearDisplayMode.PowerUpSpiritsScreen;
		this._sacrificeItems = new ItemInstance[this.slots.Length];
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			this.feedValueLabels[i].LiteralText = this._emptyfeedValue;
			this.SetItemInternal(null, i);
		}
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x00139458 File Offset: 0x00137658
	protected void OnDisable()
	{
		this.ClearItems();
	}

	// Token: 0x06003791 RID: 14225 RVA: 0x00139460 File Offset: 0x00137660
	protected override void EquipGearOnSlot(ItemInstance instance, int slot)
	{
		if (instance != null && !this.RemoveItemInternal(instance) && instance.Model.rarity > eItemRarity.Rare && !instance.Model.IsMaterial)
		{
			UIModalModel.ShowDialog("ID_UI_RareItemWarning_Title", "ID_UI_RareItemWarning_Body", delegate(eModalButtons result)
			{
				if (result == eModalButtons.Accept)
				{
					this.EquipGearInternal(instance, slot);
				}
			}, false, true, true);
		}
		else
		{
			this.EquipGearInternal(instance, slot);
		}
	}

	// Token: 0x06003792 RID: 14226 RVA: 0x00139504 File Offset: 0x00137704
	private void EquipGearInternal(ItemInstance instance, int slot)
	{
		if (instance != this.selectedItem)
		{
			base.ElementTypes = new List<eElement>
			{
				this.selectedItem.ElementType
			};
		}
		this.SetItemInternal(instance, slot);
		this.UpdateSlots();
		EventManager.instance.Raise(new ItemAddedForSacrificeEvent());
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemAddedForSacrifice));
		if (this.onSacrificeChanged != null)
		{
			this.onSacrificeChanged();
		}
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x00139580 File Offset: 0x00137780
	protected override ItemInstance[] GetSlotContents()
	{
		return this._sacrificeItems;
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x00139588 File Offset: 0x00137788
	private bool RemoveItemInternal(ItemInstance item)
	{
		bool result = false;
		for (int i = 0; i < this._sacrificeItems.Length; i++)
		{
			if (this._sacrificeItems[i] == item && this.SetItemInternal(null, i))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x001395D0 File Offset: 0x001377D0
	private bool SetItemInternal(ItemInstance item, int index)
	{
		if (item != null && this.locked)
		{
			return false;
		}
		bool result = false;
		if ((item == null && this._sacrificeItems[index] != null) || (item != null && !item.IsEqual(this._sacrificeItems[index])))
		{
			if (item != null)
			{
				this.RemoveItemInternal(item);
			}
			result = true;
			this._sacrificeItems[index] = item;
			this.feedValueLabels[index].LiteralText = ((item != null) ? item.GetSacrificeXPValue(this.selectedItem).ToString() : this._emptyfeedValue);
			if ((this.selectedItem != null & item != null) && this.selectedItem.ElementType == item.ElementType)
			{
				this.feedValueLabels[index].color = item.ElementType.GetColor();
			}
			else
			{
				this.feedValueLabels[index].color = this.feedValueColor;
			}
		}
		return result;
	}

	// Token: 0x04004054 RID: 16468
	public GameObject slotList;

	// Token: 0x04004055 RID: 16469
	public UILabel[] feedValueLabels;

	// Token: 0x04004056 RID: 16470
	public ItemInstance selectedItem;

	// Token: 0x04004057 RID: 16471
	public Color feedValueColor = Color.white;

	// Token: 0x04004058 RID: 16472
	[HideInInspector]
	public bool locked;

	// Token: 0x04004059 RID: 16473
	private ItemInstance[] _sacrificeItems;

	// Token: 0x0400405A RID: 16474
	private string _emptyfeedValue = string.Empty;
}
