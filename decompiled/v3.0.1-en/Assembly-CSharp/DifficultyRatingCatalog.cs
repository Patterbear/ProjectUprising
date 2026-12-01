using System;

// Token: 0x020003A1 RID: 929
public class DifficultyRatingCatalog : ModelCatalog<DifficultyRatingModel>
{
	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x06002064 RID: 8292 RVA: 0x000CF210 File Offset: 0x000CD410
	public static DifficultyRatingCatalog Instance
	{
		get
		{
			if (DifficultyRatingCatalog.sInstance == null)
			{
				DifficultyRatingCatalog.sInstance = new DifficultyRatingCatalog();
			}
			return DifficultyRatingCatalog.sInstance;
		}
	}

	// Token: 0x06002065 RID: 8293 RVA: 0x000CF22C File Offset: 0x000CD42C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "DifficultyRatings";
	}

	// Token: 0x040018A5 RID: 6309
	private static DifficultyRatingCatalog sInstance;
}
