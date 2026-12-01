using System;

// Token: 0x02000268 RID: 616
public class RaceCatalog : ModelCatalog<RaceModel>
{
	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x0600140D RID: 5133 RVA: 0x00094ADC File Offset: 0x00092CDC
	public static RaceCatalog Instance
	{
		get
		{
			if (RaceCatalog.sInstance == null)
			{
				RaceCatalog.sInstance = new RaceCatalog();
			}
			return RaceCatalog.sInstance;
		}
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x00094AF8 File Offset: 0x00092CF8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Race";
	}

	// Token: 0x040010B8 RID: 4280
	private static RaceCatalog sInstance;
}
