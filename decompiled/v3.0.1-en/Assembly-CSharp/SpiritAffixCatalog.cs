using System;

// Token: 0x020005A2 RID: 1442
public class SpiritAffixCatalog : ModelCatalog<ItemAffixModel>
{
	// Token: 0x170006AB RID: 1707
	// (get) Token: 0x06002E85 RID: 11909 RVA: 0x0010D1AC File Offset: 0x0010B3AC
	public static SpiritAffixCatalog Instance
	{
		get
		{
			if (SpiritAffixCatalog.sInstance == null)
			{
				SpiritAffixCatalog.sInstance = new SpiritAffixCatalog();
			}
			return SpiritAffixCatalog.sInstance;
		}
	}

	// Token: 0x06002E86 RID: 11910 RVA: 0x0010D1C8 File Offset: 0x0010B3C8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "SpiritAffixes";
	}

	// Token: 0x040036F9 RID: 14073
	private static SpiritAffixCatalog sInstance;
}
