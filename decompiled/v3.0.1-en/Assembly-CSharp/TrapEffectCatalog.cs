using System;

// Token: 0x020005D9 RID: 1497
public class TrapEffectCatalog : ModelCatalog<TrapEffectModel>
{
	// Token: 0x170006CC RID: 1740
	// (get) Token: 0x06002F55 RID: 12117 RVA: 0x00110F88 File Offset: 0x0010F188
	public static TrapEffectCatalog Instance
	{
		get
		{
			if (TrapEffectCatalog.sInstance == null)
			{
				TrapEffectCatalog.sInstance = new TrapEffectCatalog();
			}
			return TrapEffectCatalog.sInstance;
		}
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x00110FA4 File Offset: 0x0010F1A4
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Traps";
	}

	// Token: 0x04003858 RID: 14424
	private static TrapEffectCatalog sInstance;
}
