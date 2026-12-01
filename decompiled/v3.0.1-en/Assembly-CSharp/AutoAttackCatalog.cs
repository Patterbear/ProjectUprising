using System;

// Token: 0x0200027D RID: 637
public class AutoAttackCatalog : ModelCatalog<AutoAttackSetModel>
{
	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x0600148C RID: 5260 RVA: 0x00097624 File Offset: 0x00095824
	public static AutoAttackCatalog Instance
	{
		get
		{
			if (AutoAttackCatalog.sInstance == null)
			{
				AutoAttackCatalog.sInstance = new AutoAttackCatalog();
			}
			return AutoAttackCatalog.sInstance;
		}
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x00097640 File Offset: 0x00095840
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "AutoAttacks";
	}

	// Token: 0x0400115D RID: 4445
	private static AutoAttackCatalog sInstance;
}
