using System;

// Token: 0x02000A98 RID: 2712
public class GameStore
{
	// Token: 0x06005366 RID: 21350 RVA: 0x001AE7D4 File Offset: 0x001AC9D4
	private GameStore()
	{
	}

	// Token: 0x17000D64 RID: 3428
	// (get) Token: 0x06005367 RID: 21351 RVA: 0x001AE7DC File Offset: 0x001AC9DC
	public static GameStore Instance
	{
		get
		{
			if (GameStore._instance == null)
			{
				GameStore._instance = new GameStore();
			}
			return GameStore._instance;
		}
	}

	// Token: 0x06005368 RID: 21352 RVA: 0x001AE7F8 File Offset: 0x001AC9F8
	public void OnEnter()
	{
	}

	// Token: 0x040057F5 RID: 22517
	private static GameStore _instance;
}
