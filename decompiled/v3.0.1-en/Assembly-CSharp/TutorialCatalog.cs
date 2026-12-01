using System;

// Token: 0x02000557 RID: 1367
public class TutorialCatalog : ModelCatalog<TutorialModel>
{
	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x06002B86 RID: 11142 RVA: 0x000FEABC File Offset: 0x000FCCBC
	public static TutorialCatalog Instance
	{
		get
		{
			if (TutorialCatalog.sInstance == null)
			{
				TutorialCatalog.sInstance = new TutorialCatalog();
			}
			return TutorialCatalog.sInstance;
		}
	}

	// Token: 0x06002B87 RID: 11143 RVA: 0x000FEAD8 File Offset: 0x000FCCD8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Tutorials";
	}

	// Token: 0x040034FF RID: 13567
	private static TutorialCatalog sInstance;
}
