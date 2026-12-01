using System;

// Token: 0x020001D3 RID: 467
public class AbilityCatalog : ModelCatalog<AbilityModel>
{
	// Token: 0x1700024A RID: 586
	// (get) Token: 0x0600104F RID: 4175 RVA: 0x00084EB0 File Offset: 0x000830B0
	public static AbilityCatalog Instance
	{
		get
		{
			if (AbilityCatalog.sInstance == null)
			{
				AbilityCatalog.sInstance = new AbilityCatalog();
			}
			return AbilityCatalog.sInstance;
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00084ECC File Offset: 0x000830CC
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Abilities";
	}

	// Token: 0x04000CE2 RID: 3298
	private static AbilityCatalog sInstance;
}
