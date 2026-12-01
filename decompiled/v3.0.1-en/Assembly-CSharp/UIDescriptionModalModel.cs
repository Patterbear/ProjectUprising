using System;

// Token: 0x020007C2 RID: 1986
public class UIDescriptionModalModel : UIModalModel
{
	// Token: 0x060039A2 RID: 14754 RVA: 0x001450C0 File Offset: 0x001432C0
	public UIDescriptionModalModel(string description)
	{
		this.visualStyle = eModalVisualStyle.Description;
		this.description = description;
		this.isLocked = !GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition();
	}

	// Token: 0x040042C9 RID: 17097
	public string description;

	// Token: 0x040042CA RID: 17098
	public bool isLocked;

	// Token: 0x040042CB RID: 17099
	public bool isSectorBattle;
}
