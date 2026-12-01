using System;

// Token: 0x020005A9 RID: 1449
public class DungeonCatalog : ModelCatalog<DungeonModel>
{
	// Token: 0x170006AE RID: 1710
	// (get) Token: 0x06002E9C RID: 11932 RVA: 0x0010D560 File Offset: 0x0010B760
	public static DungeonCatalog Instance
	{
		get
		{
			if (DungeonCatalog.sInstance == null)
			{
				DungeonCatalog.sInstance = new DungeonCatalog();
			}
			return DungeonCatalog.sInstance;
		}
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x0010D57C File Offset: 0x0010B77C
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Dungeons";
	}

	// Token: 0x04003719 RID: 14105
	private static DungeonCatalog sInstance;
}
