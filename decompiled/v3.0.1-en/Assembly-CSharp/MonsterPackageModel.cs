using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200046B RID: 1131
[Serializable]
public class MonsterPackageModel : BaseDataModel
{
	// Token: 0x06002478 RID: 9336 RVA: 0x000DD6F8 File Offset: 0x000DB8F8
	public override string GetName()
	{
		return this.setName;
	}

	// Token: 0x06002479 RID: 9337 RVA: 0x000DD700 File Offset: 0x000DB900
	public override void SetName(string newName)
	{
		if (this.setName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.setName = newName;
	}

	// Token: 0x0600247A RID: 9338 RVA: 0x000DD720 File Offset: 0x000DB920
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600247B RID: 9339 RVA: 0x000DD728 File Offset: 0x000DB928
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x0600247C RID: 9340 RVA: 0x000DD744 File Offset: 0x000DB944
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		foreach (MonsterPackageModel.MonsterSetInfo monsterSetInfo in this.monsterSetsA)
		{
			if (monsterSetInfo != null && !(monsterSetInfo.model == null))
			{
				arrayList.Add(monsterSetInfo.ToHashtable());
			}
		}
		ArrayList arrayList2 = new ArrayList();
		foreach (MonsterPackageModel.MonsterSetInfo monsterSetInfo2 in this.monsterSetsB)
		{
			if (monsterSetInfo2 != null && !(monsterSetInfo2.model == null))
			{
				arrayList2.Add(monsterSetInfo2.ToHashtable());
			}
		}
		ArrayList arrayList3 = new ArrayList();
		foreach (MonsterPackageModel.MonsterSetInfo monsterSetInfo3 in this.bossMonsterSets)
		{
			if (monsterSetInfo3 != null && !(monsterSetInfo3.model == null))
			{
				arrayList3.Add(monsterSetInfo3.ToHashtable());
			}
		}
		serverData["monsterSetsA"] = arrayList;
		serverData["monsterSetsB"] = arrayList2;
		serverData["bossMonsterSets"] = arrayList3;
		return serverData;
	}

	// Token: 0x0400302F RID: 12335
	[ServerData]
	public string setName = "New Package";

	// Token: 0x04003030 RID: 12336
	public List<MonsterPackageModel.MonsterSetInfo> monsterSetsA = new List<MonsterPackageModel.MonsterSetInfo>();

	// Token: 0x04003031 RID: 12337
	public List<MonsterPackageModel.MonsterSetInfo> monsterSetsB = new List<MonsterPackageModel.MonsterSetInfo>();

	// Token: 0x04003032 RID: 12338
	public List<MonsterPackageModel.MonsterSetInfo> bossMonsterSets = new List<MonsterPackageModel.MonsterSetInfo>();

	// Token: 0x04003033 RID: 12339
	public int id;

	// Token: 0x0200046C RID: 1132
	[Serializable]
	public class MonsterSetInfo
	{
		// Token: 0x0600247D RID: 9341 RVA: 0x000DD90C File Offset: 0x000DBB0C
		public MonsterSetInfo()
		{
			this.weight = 1f;
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000DD934 File Offset: 0x000DBB34
		public MonsterSetInfo(MonsterSetModel model, float weight)
		{
			this.model = model;
			this.weight = weight;
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000DD968 File Offset: 0x000DBB68
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["monsterSetId"] = this.model.GetId();
			hashtable["weight"] = this.weight;
			hashtable["minLevel"] = this.minLevel;
			hashtable["maxLevel"] = this.maxLevel;
			return hashtable;
		}

		// Token: 0x04003034 RID: 12340
		public MonsterSetModel model;

		// Token: 0x04003035 RID: 12341
		public float weight;

		// Token: 0x04003036 RID: 12342
		public int minLevel = 1;

		// Token: 0x04003037 RID: 12343
		public int maxLevel = 999;
	}
}
