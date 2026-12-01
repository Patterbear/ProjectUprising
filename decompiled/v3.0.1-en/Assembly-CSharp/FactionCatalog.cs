using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200054E RID: 1358
[System.Serializable]
public class FactionCatalog : ScriptableObject
{
	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000FD968 File Offset: 0x000FBB68
	public static FactionCatalog Instance
	{
		get
		{
			if (FactionCatalog._instance == null)
			{
				FactionCatalog._instance = Assets.Load<FactionCatalog>("Bundles/DataModels/FactionCatalog");
				if (FactionCatalog._instance == null)
				{
					FactionCatalog._instance = ScriptableObject.CreateInstance<FactionCatalog>();
				}
				FactionCatalog._instance.Initialize();
			}
			return FactionCatalog._instance;
		}
	}

	// Token: 0x06002B52 RID: 11090 RVA: 0x000FD9C0 File Offset: 0x000FBBC0
	private void Initialize()
	{
		this._factions = new Dictionary<eFaction, FactionModel>();
		for (int i = 0; i < this.factionModels.Length; i++)
		{
			this._factions[(eFaction)i] = this.factionModels[i];
		}
	}

	// Token: 0x06002B53 RID: 11091 RVA: 0x000FDA08 File Offset: 0x000FBC08
	public FactionModel GetFactionModel(eFaction faction)
	{
		FactionModel factionModel = null;
		if (faction != eFaction.Neutral && (!this._factions.TryGetValue(faction, out factionModel) || factionModel == null))
		{
			factionModel = new FactionModel(faction);
			this._factions[faction] = factionModel;
			this.factionModels[(int)faction] = factionModel;
		}
		return factionModel;
	}

	// Token: 0x040034DF RID: 13535
	public FactionModel[] factionModels = new FactionModel[6];

	// Token: 0x040034E0 RID: 13536
	private static FactionCatalog _instance;

	// Token: 0x040034E1 RID: 13537
	private Dictionary<eFaction, FactionModel> _factions;
}
