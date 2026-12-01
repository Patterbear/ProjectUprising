using System;
using EB;

// Token: 0x0200058D RID: 1421
public class LootListCatalog : ModelCatalog<LootListModel>
{
	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x00109E68 File Offset: 0x00108068
	public static LootListCatalog Instance
	{
		get
		{
			if (LootListCatalog.sInstance == null)
			{
				LootListCatalog.sInstance = new LootListCatalog();
			}
			return LootListCatalog.sInstance;
		}
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x00109E84 File Offset: 0x00108084
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "LootLists";
	}

	// Token: 0x06002DF6 RID: 11766 RVA: 0x00109E98 File Offset: 0x00108098
	public string GetJSONDataNoWeights()
	{
		OrderedHashtable allServerData = base.GetAllServerData((BaseDataModel model) => (model as LootListModel).GetServerDataNoWeights());
		return JSON.Stringify(allServerData);
	}

	// Token: 0x04003684 RID: 13956
	private static LootListCatalog sInstance;
}
