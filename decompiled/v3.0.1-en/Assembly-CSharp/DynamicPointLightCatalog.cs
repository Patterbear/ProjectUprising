using System;

// Token: 0x02000706 RID: 1798
public class DynamicPointLightCatalog : ModelCatalog<DynamicPointLightModel>
{
	// Token: 0x1700073E RID: 1854
	// (get) Token: 0x06003539 RID: 13625 RVA: 0x0012ABF0 File Offset: 0x00128DF0
	public static DynamicPointLightCatalog Instance
	{
		get
		{
			if (DynamicPointLightCatalog.sInstance == null)
			{
				DynamicPointLightCatalog.sInstance = new DynamicPointLightCatalog();
			}
			return DynamicPointLightCatalog.sInstance;
		}
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0012AC0C File Offset: 0x00128E0C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "DynamicPointLights";
	}

	// Token: 0x04003D46 RID: 15686
	private static DynamicPointLightCatalog sInstance;
}
