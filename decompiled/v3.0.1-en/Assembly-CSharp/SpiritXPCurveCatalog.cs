using System;

// Token: 0x020008E3 RID: 2275
public class SpiritXPCurveCatalog : ModelCatalog<SpiritXPCurveModel>
{
	// Token: 0x17000AEB RID: 2795
	// (get) Token: 0x060043FD RID: 17405 RVA: 0x00163E60 File Offset: 0x00162060
	public static SpiritXPCurveCatalog Instance
	{
		get
		{
			if (SpiritXPCurveCatalog.sInstance == null)
			{
				SpiritXPCurveCatalog.sInstance = new SpiritXPCurveCatalog();
			}
			return SpiritXPCurveCatalog.sInstance;
		}
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x00163E7C File Offset: 0x0016207C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "SpiritXPCurves";
	}

	// Token: 0x04004A21 RID: 18977
	private static SpiritXPCurveCatalog sInstance;
}
