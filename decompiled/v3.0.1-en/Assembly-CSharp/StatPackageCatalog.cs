using System;

// Token: 0x02000271 RID: 625
public class StatPackageCatalog : ModelCatalog<StatPackageModel>
{
	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06001449 RID: 5193 RVA: 0x00095AA8 File Offset: 0x00093CA8
	public static StatPackageCatalog Instance
	{
		get
		{
			if (StatPackageCatalog.sInstance == null)
			{
				StatPackageCatalog.sInstance = new StatPackageCatalog();
			}
			return StatPackageCatalog.sInstance;
		}
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x00095AC4 File Offset: 0x00093CC4
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "StatPackages";
	}

	// Token: 0x040010E6 RID: 4326
	private static StatPackageCatalog sInstance;
}
