using System;

// Token: 0x020005C6 RID: 1478
public class LightingProfileCatalog : ModelCatalog<LightingProfileTypeModel>
{
	// Token: 0x170006C7 RID: 1735
	// (get) Token: 0x06002F1A RID: 12058 RVA: 0x00110684 File Offset: 0x0010E884
	public static LightingProfileCatalog Instance
	{
		get
		{
			if (LightingProfileCatalog.sInstance == null)
			{
				LightingProfileCatalog.sInstance = new LightingProfileCatalog();
			}
			return LightingProfileCatalog.sInstance;
		}
	}

	// Token: 0x04003810 RID: 14352
	private static LightingProfileCatalog sInstance;
}
