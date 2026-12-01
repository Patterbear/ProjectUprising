using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020005BD RID: 1469
[System.Serializable]
public class GlobalZoneData : ScriptableObject
{
	// Token: 0x170006BD RID: 1725
	// (get) Token: 0x06002EE3 RID: 12003 RVA: 0x0010E42C File Offset: 0x0010C62C
	public static GlobalZoneData Instance
	{
		get
		{
			if (GlobalZoneData._instance == null)
			{
				GlobalZoneData._instance = Assets.Load<GlobalZoneData>("Bundles/DataModels/GlobalZoneData");
			}
			return GlobalZoneData._instance;
		}
	}

	// Token: 0x040037A1 RID: 14241
	public List<string> tags = new List<string>();

	// Token: 0x040037A2 RID: 14242
	public static GlobalZoneData _instance;
}
