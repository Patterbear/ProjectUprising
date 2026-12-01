using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D3 RID: 2259
[TestWith("OverworldRegionTests")]
[Serializable]
public class OverworldRegionModel : BaseDataModel
{
	// Token: 0x06004357 RID: 17239 RVA: 0x00160D78 File Offset: 0x0015EF78
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06004358 RID: 17240 RVA: 0x00160D80 File Offset: 0x0015EF80
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06004359 RID: 17241 RVA: 0x00160D9C File Offset: 0x0015EF9C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x0600435A RID: 17242 RVA: 0x00160DA4 File Offset: 0x0015EFA4
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0600435B RID: 17243 RVA: 0x00160DC4 File Offset: 0x0015EFC4
	public MapPOIModel FindMapPOIModel(int poiIdentifier)
	{
		if (this.mapPOIs != null && this.mapPOIs.Count > 0)
		{
			foreach (MapPOIModel mapPOIModel in this.mapPOIs)
			{
				if (mapPOIModel.poiIdentifier == poiIdentifier)
				{
					return mapPOIModel;
				}
			}
		}
		return null;
	}

	// Token: 0x040049B0 RID: 18864
	public const int InvalidID = -1;

	// Token: 0x040049B1 RID: 18865
	[Localized(false)]
	[Parameter("Display Name", "")]
	public string displayName = string.Empty;

	// Token: 0x040049B2 RID: 18866
	[ServerData]
	[Parameter("Internal Name", "")]
	public string internalName = "OverworldRegion";

	// Token: 0x040049B3 RID: 18867
	[Parameter("Scene Name", "")]
	public string sceneName = string.Empty;

	// Token: 0x040049B4 RID: 18868
	public List<MapPOIModel> mapPOIs;

	// Token: 0x040049B5 RID: 18869
	public List<MapWaypointModel> mapWaypoints;

	// Token: 0x040049B6 RID: 18870
	public List<MapTileModel> mapTiles;

	// Token: 0x040049B7 RID: 18871
	public List<Vector3> cloudPositions;

	// Token: 0x040049B8 RID: 18872
	[Parameter("Map Tile Prefab Name", "")]
	public string mapTilePrefabName;

	// Token: 0x040049B9 RID: 18873
	[Parameter("Default Story Spawning", "")]
	[Nullable]
	public List<CharacterModel> defaultStorySpawning = new List<CharacterModel>();

	// Token: 0x040049BA RID: 18874
	public int id;
}
