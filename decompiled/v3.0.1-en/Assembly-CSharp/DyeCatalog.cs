using System;

// Token: 0x0200056A RID: 1386
public class DyeCatalog : ModelCatalog<DyeModel>
{
	// Token: 0x17000623 RID: 1571
	// (get) Token: 0x06002CA3 RID: 11427 RVA: 0x00102B8C File Offset: 0x00100D8C
	public static DyeCatalog Instance
	{
		get
		{
			if (DyeCatalog.sInstance == null)
			{
				DyeCatalog.sInstance = new DyeCatalog();
			}
			return DyeCatalog.sInstance;
		}
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x00102BA8 File Offset: 0x00100DA8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Dyes";
	}

	// Token: 0x04003573 RID: 13683
	private static DyeCatalog sInstance;
}
