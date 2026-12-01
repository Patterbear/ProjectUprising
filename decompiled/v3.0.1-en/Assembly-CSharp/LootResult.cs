using System;

// Token: 0x0200059B RID: 1435
public class LootResult
{
	// Token: 0x06002E53 RID: 11859 RVA: 0x0010C550 File Offset: 0x0010A750
	public LootResult(ItemInstance item)
	{
		this.Item = item;
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x0010C560 File Offset: 0x0010A760
	public LootResult(SpiritModel spirit)
	{
		this.Spirit = spirit;
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x0010C570 File Offset: 0x0010A770
	public LootResult(int gold)
	{
		this.Gold = gold;
	}

	// Token: 0x1700069D RID: 1693
	// (get) Token: 0x06002E56 RID: 11862 RVA: 0x0010C580 File Offset: 0x0010A780
	// (set) Token: 0x06002E57 RID: 11863 RVA: 0x0010C588 File Offset: 0x0010A788
	public ItemInstance Item
	{
		get
		{
			return this._item;
		}
		set
		{
			this._item = value;
			this._spirit = null;
			this._gold = null;
		}
	}

	// Token: 0x1700069E RID: 1694
	// (get) Token: 0x06002E58 RID: 11864 RVA: 0x0010C5B4 File Offset: 0x0010A7B4
	// (set) Token: 0x06002E59 RID: 11865 RVA: 0x0010C5BC File Offset: 0x0010A7BC
	public SpiritModel Spirit
	{
		get
		{
			return this._spirit;
		}
		set
		{
			this._spirit = value;
			this._item = null;
			this._gold = null;
		}
	}

	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x06002E5A RID: 11866 RVA: 0x0010C5E8 File Offset: 0x0010A7E8
	// (set) Token: 0x06002E5B RID: 11867 RVA: 0x0010C61C File Offset: 0x0010A81C
	public int Gold
	{
		get
		{
			int? gold = this._gold;
			if (gold == null)
			{
				return 0;
			}
			int? gold2 = this._gold;
			return gold2.Value;
		}
		set
		{
			this._gold = new int?(value);
			this._spirit = null;
			this._item = null;
		}
	}

	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x06002E5C RID: 11868 RVA: 0x0010C638 File Offset: 0x0010A838
	public bool IsItem
	{
		get
		{
			return this._item != null;
		}
	}

	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x06002E5D RID: 11869 RVA: 0x0010C648 File Offset: 0x0010A848
	public bool IsSpirit
	{
		get
		{
			return this._spirit != null;
		}
	}

	// Token: 0x170006A2 RID: 1698
	// (get) Token: 0x06002E5E RID: 11870 RVA: 0x0010C658 File Offset: 0x0010A858
	public bool IsGold
	{
		get
		{
			int? gold = this._gold;
			return gold != null;
		}
	}

	// Token: 0x170006A3 RID: 1699
	// (get) Token: 0x06002E5F RID: 11871 RVA: 0x0010C674 File Offset: 0x0010A874
	public bool IsEmpty
	{
		get
		{
			bool result;
			if (this._item == null && this._spirit == null)
			{
				int? gold = this._gold;
				result = (gold == null);
			}
			else
			{
				result = false;
			}
			return result;
		}
	}

	// Token: 0x040036DC RID: 14044
	private ItemInstance _item;

	// Token: 0x040036DD RID: 14045
	private SpiritModel _spirit;

	// Token: 0x040036DE RID: 14046
	private int? _gold;
}
