using System;

// Token: 0x020005DA RID: 1498
[Serializable]
public class TrapEffectModel : BaseDataModel
{
	// Token: 0x06002F58 RID: 12120 RVA: 0x00110FCC File Offset: 0x0010F1CC
	public override string GetName()
	{
		return this.trapEffectName;
	}

	// Token: 0x06002F59 RID: 12121 RVA: 0x00110FD4 File Offset: 0x0010F1D4
	public override void SetName(string newName)
	{
		if (this.trapEffectName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.trapEffectName = newName;
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x00110FF4 File Offset: 0x0010F1F4
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x00110FFC File Offset: 0x0010F1FC
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x04003859 RID: 14425
	public int id;

	// Token: 0x0400385A RID: 14426
	public string trapEffectName = "New Trap";

	// Token: 0x0400385B RID: 14427
	public EffectModel effect;
}
