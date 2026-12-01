using System;

// Token: 0x0200059D RID: 1437
[Serializable]
public class MerchantTabModel : BaseDataModel, IComparable<MerchantTabModel>
{
	// Token: 0x170006A5 RID: 1701
	// (get) Token: 0x06002E64 RID: 11876 RVA: 0x0010C70C File Offset: 0x0010A90C
	public string displayNameLocalizationKey
	{
		get
		{
			return string.Format("ID_MERCHANTTAB_{0}", this.GetName());
		}
	}

	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06002E65 RID: 11877 RVA: 0x0010C720 File Offset: 0x0010A920
	public string localizationFile
	{
		get
		{
			return "merchants";
		}
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x0010C728 File Offset: 0x0010A928
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002E67 RID: 11879 RVA: 0x0010C730 File Offset: 0x0010A930
	public override void SetId(int newId)
	{
		if (this.id != newId)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = newId;
	}

	// Token: 0x06002E68 RID: 11880 RVA: 0x0010C74C File Offset: 0x0010A94C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x0010C754 File Offset: 0x0010A954
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x0010C774 File Offset: 0x0010A974
	public int CompareTo(MerchantTabModel other)
	{
		return this.internalName.CompareTo(other.internalName);
	}

	// Token: 0x040036E0 RID: 14048
	[ServerData]
	[Parameter("ID", "Basics")]
	public int id;

	// Token: 0x040036E1 RID: 14049
	[Parameter("Internal Name", "Basics")]
	[ServerData]
	public string internalName = "NewTab";

	// Token: 0x040036E2 RID: 14050
	public string displayName = string.Empty;

	// Token: 0x040036E3 RID: 14051
	public ResourcesReference icon;
}
