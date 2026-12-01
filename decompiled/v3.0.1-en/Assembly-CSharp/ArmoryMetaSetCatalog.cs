using System;

// Token: 0x02000207 RID: 519
public class ArmoryMetaSetCatalog : ModelCatalog<ArmoryMetaSetModel>
{
	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0008AFE0 File Offset: 0x000891E0
	public static ArmoryMetaSetCatalog Instance
	{
		get
		{
			if (ArmoryMetaSetCatalog.sInstance == null)
			{
				ArmoryMetaSetCatalog.sInstance = new ArmoryMetaSetCatalog();
			}
			return ArmoryMetaSetCatalog.sInstance;
		}
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x0008AFFC File Offset: 0x000891FC
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "ArmoryMetaSets";
	}

	// Token: 0x04000E0E RID: 3598
	private static ArmoryMetaSetCatalog sInstance;
}
