using System;
using UnityEngine;

// Token: 0x020008D2 RID: 2258
public class OverworldRegionCatalog : ModelCatalog<OverworldRegionModel>
{
	// Token: 0x17000AB5 RID: 2741
	// (get) Token: 0x06004353 RID: 17235 RVA: 0x00160C68 File Offset: 0x0015EE68
	public static OverworldRegionCatalog Instance
	{
		get
		{
			if (OverworldRegionCatalog.sInstance == null)
			{
				OverworldRegionCatalog.sInstance = new OverworldRegionCatalog();
			}
			return OverworldRegionCatalog.sInstance;
		}
	}

	// Token: 0x06004354 RID: 17236 RVA: 0x00160C84 File Offset: 0x0015EE84
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "OverworldRegions";
	}

	// Token: 0x06004355 RID: 17237 RVA: 0x00160C98 File Offset: 0x0015EE98
	public OverworldRegionModel FindModelWithScene(string sceneName)
	{
		Debug.Log("Trying to find " + sceneName);
		foreach (OverworldRegionModel overworldRegionModel in this.LoadAndGetAllModels())
		{
			Debug.Log("Checking model " + overworldRegionModel.sceneName);
			if (overworldRegionModel.sceneName == sceneName)
			{
				return overworldRegionModel;
			}
		}
		return null;
	}

	// Token: 0x040049AF RID: 18863
	private static OverworldRegionCatalog sInstance;
}
