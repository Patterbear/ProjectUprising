using System;

// Token: 0x020005A5 RID: 1445
public class ActivityCatalog : ModelCatalog<ActivityModel>
{
	// Token: 0x170006AC RID: 1708
	// (get) Token: 0x06002E8E RID: 11918 RVA: 0x0010D260 File Offset: 0x0010B460
	public static ActivityCatalog Instance
	{
		get
		{
			if (ActivityCatalog.sInstance == null)
			{
				ActivityCatalog.sInstance = new ActivityCatalog();
			}
			return ActivityCatalog.sInstance;
		}
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x0010D27C File Offset: 0x0010B47C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Activity";
	}

	// Token: 0x04003706 RID: 14086
	private static ActivityCatalog sInstance;
}
