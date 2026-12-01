using System;

// Token: 0x020005E1 RID: 1505
public class WorldCameraCatalog : ModelCatalog<WorldCameraParams>
{
	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06002F84 RID: 12164 RVA: 0x00111A5C File Offset: 0x0010FC5C
	public static WorldCameraCatalog Instance
	{
		get
		{
			if (WorldCameraCatalog.sInstance == null)
			{
				WorldCameraCatalog.sInstance = new WorldCameraCatalog();
			}
			return WorldCameraCatalog.sInstance;
		}
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x00111A78 File Offset: 0x0010FC78
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "WorldCamera";
	}

	// Token: 0x04003876 RID: 14454
	private static WorldCameraCatalog sInstance;
}
