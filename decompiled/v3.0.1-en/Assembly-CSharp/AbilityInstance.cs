using System;
using System.Collections;
using EB;
using EB.Replication;

// Token: 0x020001D7 RID: 471
public class AbilityInstance : GearInstance<AbilityModel>, EB.Replication.ISerializable
{
	// Token: 0x06001052 RID: 4178 RVA: 0x00084EE8 File Offset: 0x000830E8
	public AbilityInstance() : this(0)
	{
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x00084EF4 File Offset: 0x000830F4
	public AbilityInstance(AbilityModel model) : this(model.GetId())
	{
		this._model = model;
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x00084F0C File Offset: 0x0008310C
	public AbilityInstance(int abilityId)
	{
		this._abilityId = abilityId;
		this.CheckUID();
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06001055 RID: 4181 RVA: 0x00084F24 File Offset: 0x00083124
	public override AbilityModel Model
	{
		get
		{
			if (this._model == null)
			{
				this._model = AbilityCatalog.Instance.GetModel(this._abilityId);
			}
			return this._model;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06001056 RID: 4182 RVA: 0x00084F54 File Offset: 0x00083154
	public int AbilityId
	{
		get
		{
			return this._abilityId;
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06001057 RID: 4183 RVA: 0x00084F5C File Offset: 0x0008315C
	// (set) Token: 0x06001058 RID: 4184 RVA: 0x00084F6C File Offset: 0x0008316C
	public override int UID
	{
		get
		{
			this.CheckUID();
			return this._uid;
		}
		set
		{
			this._uid = value;
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06001059 RID: 4185 RVA: 0x00084F78 File Offset: 0x00083178
	public override bool IsMaxLevel
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x0600105A RID: 4186 RVA: 0x00084F7C File Offset: 0x0008317C
	public override bool Sellable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x0600105B RID: 4187 RVA: 0x00084F80 File Offset: 0x00083180
	public override bool IsNew
	{
		get
		{
			CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
			return currentRecord != null && currentRecord.AbilitiesRecord.IsAbilityNew(this);
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x0600105C RID: 4188 RVA: 0x00084FA8 File Offset: 0x000831A8
	public override bool Equippable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x0600105D RID: 4189 RVA: 0x00084FAC File Offset: 0x000831AC
	public override int SellValue
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x0600105E RID: 4190 RVA: 0x00084FB0 File Offset: 0x000831B0
	public override int RarityValue
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x00084FB4 File Offset: 0x000831B4
	public void Serialize(BitStream bs)
	{
		bs.Serialize(ref this._abilityId);
		bs.Serialize(ref this._uid);
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x00084FD0 File Offset: 0x000831D0
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["abilityId"] = this._abilityId;
		hashtable["uid"] = this._uid;
		return hashtable;
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x00085010 File Offset: 0x00083210
	public static AbilityInstance FromHashtable(Hashtable table)
	{
		int num = Dot.Integer("abilityId", table, 0);
		int uid = Dot.Integer("uid", table, 0);
		if (num == 0)
		{
			return null;
		}
		return new AbilityInstance(num)
		{
			UID = uid
		};
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x00085050 File Offset: 0x00083250
	public override bool IsEqual(GearInstance other)
	{
		if (other == null || !(other is AbilityInstance))
		{
			return false;
		}
		AbilityInstance abilityInstance = other as AbilityInstance;
		return this._uid == abilityInstance._uid;
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x00085088 File Offset: 0x00083288
	private void CheckUID()
	{
		if (this._uid == 0)
		{
			this._uid = SecureCharacterRecordEntry.GetNextUID();
		}
	}

	// Token: 0x04000CF9 RID: 3321
	private AbilityModel _model;

	// Token: 0x04000CFA RID: 3322
	private int _abilityId;

	// Token: 0x04000CFB RID: 3323
	private int _uid;
}
