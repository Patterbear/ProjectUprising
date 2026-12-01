using System;

// Token: 0x02000556 RID: 1366
[Serializable]
public class FlagsModel : BaseDataModel
{
	// Token: 0x06002B81 RID: 11137 RVA: 0x000FEA68 File Offset: 0x000FCC68
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002B82 RID: 11138 RVA: 0x000FEA70 File Offset: 0x000FCC70
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002B83 RID: 11139 RVA: 0x000FEA8C File Offset: 0x000FCC8C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002B84 RID: 11140 RVA: 0x000FEA94 File Offset: 0x000FCC94
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x040034FD RID: 13565
	[Parameter("Internal Name", "")]
	public string internalName = "Flags";

	// Token: 0x040034FE RID: 13566
	public int id;
}
