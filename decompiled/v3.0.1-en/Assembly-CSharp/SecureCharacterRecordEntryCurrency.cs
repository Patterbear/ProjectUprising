using System;
using System.Collections;
using System.Collections.Generic;
using EB;

// Token: 0x020005FD RID: 1533
public class SecureCharacterRecordEntryCurrency : SecureCharacterRecordEntry
{
	// Token: 0x060030DB RID: 12507 RVA: 0x0011813C File Offset: 0x0011633C
	public SecureCharacterRecordEntryCurrency(CharacterRecord record) : base(record)
	{
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x00118148 File Offset: 0x00116348
	public override void Initialize()
	{
		this.shards = new Dictionary<int, ShardInstance>();
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x00118158 File Offset: 0x00116358
	public override void PrepareData()
	{
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x0011815C File Offset: 0x0011635C
	public override void SaveUniqueData(Hashtable record)
	{
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x00118160 File Offset: 0x00116360
	public override void LoadUniqueData(Hashtable record)
	{
		Hashtable hashtable = (Dot.Find("shards", record) != null) ? Dot.Object("shards", record, new Hashtable()) : record;
		foreach (object obj in hashtable.Keys)
		{
			ShardModel shardModel = null;
			int id;
			int.TryParse(obj.ToString(), out id);
			if (id != 0)
			{
				shardModel = ShardCatalog.Instance.GetModel(id);
			}
			if (shardModel != null)
			{
				int quantity = Dot.Integer("quantity", hashtable[obj], 0);
				id = shardModel.GetId();
				if (this.shards.ContainsKey(id))
				{
					this.shards[id].Quantity = quantity;
				}
				else
				{
					this.shards[id] = new ShardInstance(shardModel, quantity);
				}
			}
		}
		if (this.OnShardsUpdated != null)
		{
			this.OnShardsUpdated();
		}
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x00118290 File Offset: 0x00116490
	public override void Load(Hashtable newData)
	{
		base.Load(newData);
		CharacterRecord.ReadFromHashtable(this, newData);
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x001182A0 File Offset: 0x001164A0
	public ShardInstance GetShardInstance(ShardModel model)
	{
		if (model == null)
		{
			return null;
		}
		ShardInstance shardInstance;
		if (!this.shards.TryGetValue(model.GetId(), out shardInstance))
		{
			shardInstance = new ShardInstance(model, 0);
			this.shards[model.GetId()] = shardInstance;
		}
		return shardInstance;
	}

	// Token: 0x04003960 RID: 14688
	public SecureCharacterRecordEntryCurrency.ShardsUpdated OnShardsUpdated;

	// Token: 0x04003961 RID: 14689
	public Dictionary<int, ShardInstance> shards;

	// Token: 0x02000B8D RID: 2957
	// (Invoke) Token: 0x06005970 RID: 22896
	public delegate void ShardsUpdated();
}
