using System;

// Token: 0x020004B2 RID: 1202
public class ShardCatalog : ModelCatalog<ShardModel>
{
	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x06002714 RID: 10004 RVA: 0x000E90F0 File Offset: 0x000E72F0
	public static ShardCatalog Instance
	{
		get
		{
			if (ShardCatalog.sInstance == null)
			{
				ShardCatalog.sInstance = new ShardCatalog();
			}
			return ShardCatalog.sInstance;
		}
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x000E910C File Offset: 0x000E730C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Shards";
	}

	// Token: 0x0400316A RID: 12650
	private static ShardCatalog sInstance;
}
