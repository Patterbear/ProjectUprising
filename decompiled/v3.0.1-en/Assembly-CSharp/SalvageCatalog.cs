using System;

// Token: 0x0200059F RID: 1439
public class SalvageCatalog : ModelCatalog<SalvageModel>
{
	// Token: 0x170006AA RID: 1706
	// (get) Token: 0x06002E77 RID: 11895 RVA: 0x0010CBDC File Offset: 0x0010ADDC
	public static SalvageCatalog Instance
	{
		get
		{
			if (SalvageCatalog.sInstance == null)
			{
				SalvageCatalog.sInstance = new SalvageCatalog();
			}
			return SalvageCatalog.sInstance;
		}
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x0010CBF8 File Offset: 0x0010ADF8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Salvage";
	}

	// Token: 0x040036F0 RID: 14064
	private static SalvageCatalog sInstance;
}
