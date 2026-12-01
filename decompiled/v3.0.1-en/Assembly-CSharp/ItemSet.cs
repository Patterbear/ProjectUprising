using System;
using System.Collections.Generic;

// Token: 0x02000589 RID: 1417
public class ItemSet
{
	// Token: 0x06002DDE RID: 11742 RVA: 0x00109C04 File Offset: 0x00107E04
	public ItemSet() : this(7)
	{
	}

	// Token: 0x06002DDF RID: 11743 RVA: 0x00109C10 File Offset: 0x00107E10
	public ItemSet(int numItemSlots)
	{
		this._items = new ItemInstance[numItemSlots];
	}

	// Token: 0x06002DE0 RID: 11744 RVA: 0x00109C24 File Offset: 0x00107E24
	public ItemSet(ItemSet rhs)
	{
		this._items = (rhs._items.Clone() as ItemInstance[]);
	}

	// Token: 0x14000073 RID: 115
	// (add) Token: 0x06002DE1 RID: 11745 RVA: 0x00109C44 File Offset: 0x00107E44
	// (remove) Token: 0x06002DE2 RID: 11746 RVA: 0x00109C60 File Offset: 0x00107E60
	public event Action<ItemInstance> ItemEquippedEvent;

	// Token: 0x17000685 RID: 1669
	public ItemInstance this[int i]
	{
		get
		{
			return this.GetItem(i);
		}
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x00109C88 File Offset: 0x00107E88
	public ItemInstance GetItem(int slotIndex)
	{
		return (slotIndex < 0 || slotIndex >= this._items.Length) ? null : this._items[slotIndex];
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00109CB0 File Offset: 0x00107EB0
	public bool SetItem(int slotIndex, ItemInstance item)
	{
		if (slotIndex < 0 || slotIndex >= this._items.Length)
		{
			return false;
		}
		if (item != this._items[slotIndex])
		{
			this._items[slotIndex] = item;
			return true;
		}
		return false;
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00109CE4 File Offset: 0x00107EE4
	public IEnumerator<ItemInstance> GetEnumerator()
	{
		for (int i = 0; i < this._items.Length; i++)
		{
			yield return this._items[i];
		}
		yield break;
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00109D00 File Offset: 0x00107F00
	public List<ItemInstance> GetItemList()
	{
		List<ItemInstance> list = new List<ItemInstance>();
		foreach (ItemInstance itemInstance in this._items)
		{
			if (itemInstance != null)
			{
				list.Add(itemInstance);
			}
		}
		return list;
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x00109D40 File Offset: 0x00107F40
	public ItemInstance[] GetItemArray()
	{
		ItemInstance[] array = new ItemInstance[this._items.Length];
		Array.Copy(this._items, array, this._items.Length);
		return array;
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x00109D70 File Offset: 0x00107F70
	public void Each(Action<int, ItemInstance> action)
	{
		for (int i = 0; i < this._items.Length; i++)
		{
			action(i, this._items[i]);
		}
	}

	// Token: 0x04003677 RID: 13943
	private ItemInstance[] _items;
}
