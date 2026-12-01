using System;

// Token: 0x02000555 RID: 1365
public class FlagsCatalog : ModelCatalog<FlagsModel>
{
	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x06002B7E RID: 11134 RVA: 0x000FEA24 File Offset: 0x000FCC24
	public static FlagsCatalog Instance
	{
		get
		{
			if (FlagsCatalog.sInstance == null)
			{
				FlagsCatalog.sInstance = new FlagsCatalog();
			}
			return FlagsCatalog.sInstance;
		}
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x000FEA40 File Offset: 0x000FCC40
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Flags";
	}

	// Token: 0x040034FC RID: 13564
	private static FlagsCatalog sInstance;
}
