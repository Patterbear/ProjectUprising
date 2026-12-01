using System;

// Token: 0x020005DF RID: 1503
[Serializable]
public class WaypointModel : BaseDataModel
{
	// Token: 0x06002F7C RID: 12156 RVA: 0x0011195C File Offset: 0x0010FB5C
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002F7D RID: 12157 RVA: 0x00111964 File Offset: 0x0010FB64
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002F7E RID: 12158 RVA: 0x00111980 File Offset: 0x0010FB80
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002F7F RID: 12159 RVA: 0x00111988 File Offset: 0x0010FB88
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0400386E RID: 14446
	[Parameter("Internal Name", "")]
	public string internalName = "New_Waypoint";

	// Token: 0x0400386F RID: 14447
	[Localized(false)]
	[Parameter("Display Name", "")]
	public string displayName = "New_Waypoint_Display_Name";

	// Token: 0x04003870 RID: 14448
	[Parameter("Quest Prereq", "")]
	public QuestPrerequisite questPrereq = new QuestPrerequisite();

	// Token: 0x04003871 RID: 14449
	[Parameter("Region", "")]
	public OverworldRegionModel region;

	// Token: 0x04003872 RID: 14450
	public int id;
}
