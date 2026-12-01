using System;

// Token: 0x02000209 RID: 521
public class ArmorySetCatalog : ModelCatalog<ArmorySetModel>
{
	// Token: 0x17000288 RID: 648
	// (get) Token: 0x0600120B RID: 4619 RVA: 0x0008B518 File Offset: 0x00089718
	public static ArmorySetCatalog Instance
	{
		get
		{
			if (ArmorySetCatalog.sInstance == null)
			{
				ArmorySetCatalog.sInstance = new ArmorySetCatalog();
			}
			return ArmorySetCatalog.sInstance;
		}
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x0008B534 File Offset: 0x00089734
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "ArmorySets";
	}

	// Token: 0x04000E15 RID: 3605
	private static ArmorySetCatalog sInstance;
}
