using System;

// Token: 0x02000575 RID: 1397
public class FacialExpressionCatalog : ModelCatalog<FacialExpressionModel>
{
	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x06002D2B RID: 11563 RVA: 0x00106C7C File Offset: 0x00104E7C
	public static FacialExpressionCatalog Instance
	{
		get
		{
			if (FacialExpressionCatalog.sInstance == null)
			{
				FacialExpressionCatalog.sInstance = new FacialExpressionCatalog();
			}
			return FacialExpressionCatalog.sInstance;
		}
	}

	// Token: 0x06002D2C RID: 11564 RVA: 0x00106C98 File Offset: 0x00104E98
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "FacialExpressions";
	}

	// Token: 0x040035FC RID: 13820
	private static FacialExpressionCatalog sInstance;
}
