using System;

// Token: 0x020005C7 RID: 1479
[Serializable]
public class LightingProfileTypeModel : BaseDataModel
{
	// Token: 0x06002F1C RID: 12060 RVA: 0x001106B4 File Offset: 0x0010E8B4
	public override void SetName(string newName)
	{
		if (this.typeName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.typeName = newName;
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x001106D4 File Offset: 0x0010E8D4
	public override string GetName()
	{
		return this.typeName;
	}

	// Token: 0x06002F1E RID: 12062 RVA: 0x001106DC File Offset: 0x0010E8DC
	public override void SetId(int newId)
	{
		if (this.id != newId)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = newId;
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x001106F8 File Offset: 0x0010E8F8
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x04003811 RID: 14353
	public string typeName = "Unknown";

	// Token: 0x04003812 RID: 14354
	public int id;
}
