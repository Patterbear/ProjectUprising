using System;

// Token: 0x0200058A RID: 1418
public class ItemTagCatalog : ModelCatalog<ItemTagModel>
{
	// Token: 0x17000686 RID: 1670
	// (get) Token: 0x06002DEB RID: 11755 RVA: 0x00109DB0 File Offset: 0x00107FB0
	public static ItemTagCatalog Instance
	{
		get
		{
			if (ItemTagCatalog.sInstance == null)
			{
				ItemTagCatalog.sInstance = new ItemTagCatalog();
			}
			return ItemTagCatalog.sInstance;
		}
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x00109DCC File Offset: 0x00107FCC
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "ItemTag";
	}

	// Token: 0x04003679 RID: 13945
	private static ItemTagCatalog sInstance;
}
