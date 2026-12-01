using System;

// Token: 0x0200025C RID: 604
public class MonsterSetCatalog : ModelCatalog<MonsterSetModel>
{
	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x060013E3 RID: 5091 RVA: 0x000939FC File Offset: 0x00091BFC
	public static MonsterSetCatalog Instance
	{
		get
		{
			if (MonsterSetCatalog.sInstance == null)
			{
				MonsterSetCatalog.sInstance = new MonsterSetCatalog();
			}
			return MonsterSetCatalog.sInstance;
		}
	}

	// Token: 0x060013E4 RID: 5092 RVA: 0x00093A18 File Offset: 0x00091C18
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "MonsterSets";
	}

	// Token: 0x0400107B RID: 4219
	private static MonsterSetCatalog sInstance;
}
