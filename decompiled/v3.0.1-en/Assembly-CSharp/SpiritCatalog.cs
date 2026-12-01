using System;

// Token: 0x020008D6 RID: 2262
public class SpiritCatalog : ModelCatalog<SpiritModel>
{
	// Token: 0x17000ABF RID: 2751
	// (get) Token: 0x06004372 RID: 17266 RVA: 0x0016159C File Offset: 0x0015F79C
	public static SpiritCatalog Instance
	{
		get
		{
			if (SpiritCatalog.sInstance == null)
			{
				SpiritCatalog.sInstance = new SpiritCatalog();
			}
			return SpiritCatalog.sInstance;
		}
	}

	// Token: 0x06004373 RID: 17267 RVA: 0x001615B8 File Offset: 0x0015F7B8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Spirits";
	}

	// Token: 0x040049C8 RID: 18888
	private static SpiritCatalog sInstance;
}
