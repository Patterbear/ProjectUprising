using System;

// Token: 0x0200059C RID: 1436
public class MerchantTabCatalog : ModelCatalog<MerchantTabModel>
{
	// Token: 0x170006A4 RID: 1700
	// (get) Token: 0x06002E61 RID: 11873 RVA: 0x0010C6BC File Offset: 0x0010A8BC
	public static MerchantTabCatalog Instance
	{
		get
		{
			if (MerchantTabCatalog.instance == null)
			{
				MerchantTabCatalog.instance = new MerchantTabCatalog();
			}
			return MerchantTabCatalog.instance;
		}
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x0010C6D8 File Offset: 0x0010A8D8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "MerchantTab";
	}

	// Token: 0x040036DF RID: 14047
	private static MerchantTabCatalog instance;
}
