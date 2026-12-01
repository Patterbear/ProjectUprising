using System;

// Token: 0x020003A2 RID: 930
[Serializable]
public class DifficultyRatingModel : BaseDataModel
{
	// Token: 0x06002067 RID: 8295 RVA: 0x000CF254 File Offset: 0x000CD454
	public override string GetName()
	{
		return this.drSetName;
	}

	// Token: 0x06002068 RID: 8296 RVA: 0x000CF25C File Offset: 0x000CD45C
	public override void SetName(string newName)
	{
		if (this.drSetName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.drSetName = newName;
	}

	// Token: 0x06002069 RID: 8297 RVA: 0x000CF27C File Offset: 0x000CD47C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600206A RID: 8298 RVA: 0x000CF284 File Offset: 0x000CD484
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x040018A6 RID: 6310
	public int id;

	// Token: 0x040018A7 RID: 6311
	[Parameter("Name", "Basics")]
	public string drSetName = "New Set";

	// Token: 0x040018A8 RID: 6312
	[Parameter("Total DR Value", "Basics")]
	public int drValue;

	// Token: 0x040018A9 RID: 6313
	[Parameter("Refilling", "Basics")]
	public bool isRefilling;

	// Token: 0x040018AA RID: 6314
	[Parameter("Max Concurrent DR", "Refill")]
	public int refillMaxConcurrentDR;

	// Token: 0x040018AB RID: 6315
	[Parameter("Min Concurrent DR", "Refill")]
	public int refillMinConcurrentDR;
}
