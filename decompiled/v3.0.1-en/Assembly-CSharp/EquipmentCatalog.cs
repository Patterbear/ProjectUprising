using System;

// Token: 0x02000570 RID: 1392
public class EquipmentCatalog : ModelCatalog<EquipmentModel>
{
	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x001049C4 File Offset: 0x00102BC4
	public static EquipmentCatalog Instance
	{
		get
		{
			if (EquipmentCatalog.sInstance == null)
			{
				EquipmentCatalog.sInstance = new EquipmentCatalog();
			}
			return EquipmentCatalog.sInstance;
		}
	}

	// Token: 0x06002CD9 RID: 11481 RVA: 0x001049E0 File Offset: 0x00102BE0
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Equipment";
	}

	// Token: 0x0400359F RID: 13727
	private static EquipmentCatalog sInstance;
}
