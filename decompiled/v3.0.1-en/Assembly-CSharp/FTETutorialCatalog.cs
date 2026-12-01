using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000916 RID: 2326
[System.Serializable]
public class FTETutorialCatalog : ScriptableObject
{
	// Token: 0x17000BB3 RID: 2995
	// (get) Token: 0x06004629 RID: 17961 RVA: 0x00169128 File Offset: 0x00167328
	public static FTETutorialCatalog Instance
	{
		get
		{
			if (FTETutorialCatalog._instance == null)
			{
				FTETutorialCatalog._instance = Assets.Load<FTETutorialCatalog>("Bundles/DataModels/FTETutorialCatalog");
				FTETutorialCatalog._instance.Initialize();
			}
			return FTETutorialCatalog._instance;
		}
	}

	// Token: 0x0600462A RID: 17962 RVA: 0x00169164 File Offset: 0x00167364
	public FTETutorialModel GetModel(int id)
	{
		return this.tutorials.Find((FTETutorialModel model) => model.GetId() == id);
	}

	// Token: 0x0600462B RID: 17963 RVA: 0x00169198 File Offset: 0x00167398
	private void Initialize()
	{
	}

	// Token: 0x04004B9B RID: 19355
	public List<FTETutorialModel> tutorials = new List<FTETutorialModel>();

	// Token: 0x04004B9C RID: 19356
	private static FTETutorialCatalog _instance;
}
