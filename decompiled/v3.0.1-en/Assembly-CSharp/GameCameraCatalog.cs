using System;

// Token: 0x020005B7 RID: 1463
public class GameCameraCatalog : ModelCatalog<GameCameraParams>
{
	// Token: 0x170006BC RID: 1724
	// (get) Token: 0x06002ED9 RID: 11993 RVA: 0x0010E2A0 File Offset: 0x0010C4A0
	public static GameCameraCatalog Instance
	{
		get
		{
			if (GameCameraCatalog.sInstance == null)
			{
				GameCameraCatalog.sInstance = new GameCameraCatalog();
			}
			return GameCameraCatalog.sInstance;
		}
	}

	// Token: 0x06002EDA RID: 11994 RVA: 0x0010E2BC File Offset: 0x0010C4BC
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "GameCamera";
	}

	// Token: 0x04003792 RID: 14226
	private static GameCameraCatalog sInstance;
}
