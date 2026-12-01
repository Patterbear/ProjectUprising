using System;

// Token: 0x020005B0 RID: 1456
public class EnvironmentCatalog : ModelCatalog<EnvironmentModel>
{
	// Token: 0x170006B7 RID: 1719
	// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x0010DDFC File Offset: 0x0010BFFC
	public static EnvironmentCatalog Instance
	{
		get
		{
			if (EnvironmentCatalog.sInstance == null)
			{
				EnvironmentCatalog.sInstance = new EnvironmentCatalog();
			}
			return EnvironmentCatalog.sInstance;
		}
	}

	// Token: 0x06002EBA RID: 11962 RVA: 0x0010DE18 File Offset: 0x0010C018
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Environments";
	}

	// Token: 0x0400376D RID: 14189
	private static EnvironmentCatalog sInstance;
}
