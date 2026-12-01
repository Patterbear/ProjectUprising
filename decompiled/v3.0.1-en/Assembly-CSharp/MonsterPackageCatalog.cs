using System;

// Token: 0x0200025B RID: 603
public class MonsterPackageCatalog : ModelCatalog<MonsterPackageModel>
{
	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x060013E0 RID: 5088 RVA: 0x000939C4 File Offset: 0x00091BC4
	public static MonsterPackageCatalog Instance
	{
		get
		{
			if (MonsterPackageCatalog.sInstance == null)
			{
				MonsterPackageCatalog.sInstance = new MonsterPackageCatalog();
			}
			return MonsterPackageCatalog.sInstance;
		}
	}

	// Token: 0x060013E1 RID: 5089 RVA: 0x000939E0 File Offset: 0x00091BE0
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "MonsterPackages";
	}

	// Token: 0x0400107A RID: 4218
	private static MonsterPackageCatalog sInstance;
}
