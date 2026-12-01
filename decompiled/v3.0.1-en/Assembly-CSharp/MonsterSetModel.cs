using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200046D RID: 1133
[Serializable]
public class MonsterSetModel : BaseDataModel
{
	// Token: 0x06002481 RID: 9345 RVA: 0x000DD9FC File Offset: 0x000DBBFC
	public override string GetName()
	{
		return this.setName;
	}

	// Token: 0x06002482 RID: 9346 RVA: 0x000DDA04 File Offset: 0x000DBC04
	public override void SetName(string newName)
	{
		if (this.setName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.setName = newName;
	}

	// Token: 0x06002483 RID: 9347 RVA: 0x000DDA24 File Offset: 0x000DBC24
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002484 RID: 9348 RVA: 0x000DDA2C File Offset: 0x000DBC2C
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002485 RID: 9349 RVA: 0x000DDA48 File Offset: 0x000DBC48
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		foreach (MonsterSetModel.MonsterInfo monsterInfo in this.monsters)
		{
			if (monsterInfo != null && !(monsterInfo.model == null))
			{
				arrayList.Add(monsterInfo.ToHashtable());
			}
		}
		serverData["monsters"] = arrayList;
		return serverData;
	}

	// Token: 0x04003038 RID: 12344
	[ServerData]
	public string setName = "New Set";

	// Token: 0x04003039 RID: 12345
	public List<MonsterSetModel.MonsterInfo> monsters = new List<MonsterSetModel.MonsterInfo>();

	// Token: 0x0400303A RID: 12346
	[ServerData]
	public bool usesWaves;

	// Token: 0x0400303B RID: 12347
	public int id;

	// Token: 0x0200046E RID: 1134
	[Serializable]
	public class MonsterInfo
	{
		// Token: 0x06002486 RID: 9350 RVA: 0x000DDAEC File Offset: 0x000DBCEC
		public MonsterInfo()
		{
			this.weight = 1f;
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x000DDB00 File Offset: 0x000DBD00
		public MonsterInfo(CharacterModel model, float weight)
		{
			this.model = model;
			this.weight = weight;
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x000DDB18 File Offset: 0x000DBD18
		public Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["characterId"] = this.model.GetId();
			hashtable["weight"] = this.weight;
			hashtable["wave"] = this.wave;
			return hashtable;
		}

		// Token: 0x0400303C RID: 12348
		public CharacterModel model;

		// Token: 0x0400303D RID: 12349
		public float weight;

		// Token: 0x0400303E RID: 12350
		public int wave;
	}
}
