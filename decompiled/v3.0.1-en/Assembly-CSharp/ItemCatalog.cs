using System;

// Token: 0x0200057F RID: 1407
public class ItemCatalog : ModelCatalog<ItemModel>
{
	// Token: 0x1700065A RID: 1626
	// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00107768 File Offset: 0x00105968
	public static ItemCatalog Instance
	{
		get
		{
			if (ItemCatalog.sInstance == null)
			{
				ItemCatalog.sInstance = new ItemCatalog();
			}
			return ItemCatalog.sInstance;
		}
	}

	// Token: 0x06002D73 RID: 11635 RVA: 0x00107784 File Offset: 0x00105984
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Items";
	}

	// Token: 0x0400361C RID: 13852
	private static ItemCatalog sInstance;
}
