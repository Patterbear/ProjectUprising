using System;

// Token: 0x020001E4 RID: 484
public class AbilitySetCatalog : ModelCatalog<AbilitySetModel>
{
	// Token: 0x17000268 RID: 616
	// (get) Token: 0x0600109B RID: 4251 RVA: 0x00085AF8 File Offset: 0x00083CF8
	public static AbilitySetCatalog Instance
	{
		get
		{
			if (AbilitySetCatalog.sInstance == null)
			{
				AbilitySetCatalog.sInstance = new AbilitySetCatalog();
			}
			return AbilitySetCatalog.sInstance;
		}
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x00085B14 File Offset: 0x00083D14
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "AbilitySets";
	}

	// Token: 0x04000D5F RID: 3423
	private static AbilitySetCatalog sInstance;
}
