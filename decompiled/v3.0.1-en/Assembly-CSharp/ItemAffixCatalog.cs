using System;

// Token: 0x0200057D RID: 1405
public class ItemAffixCatalog : ModelCatalog<ItemAffixModel>
{
	// Token: 0x17000659 RID: 1625
	// (get) Token: 0x06002D6A RID: 11626 RVA: 0x001076BC File Offset: 0x001058BC
	public static ItemAffixCatalog Instance
	{
		get
		{
			if (ItemAffixCatalog.sInstance == null)
			{
				ItemAffixCatalog.sInstance = new ItemAffixCatalog();
			}
			return ItemAffixCatalog.sInstance;
		}
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x001076D8 File Offset: 0x001058D8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "ItemAffixes";
	}

	// Token: 0x04003612 RID: 13842
	private static ItemAffixCatalog sInstance;
}
