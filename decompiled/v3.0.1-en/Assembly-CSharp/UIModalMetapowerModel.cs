using System;

// Token: 0x02000A1D RID: 2589
public class UIModalMetapowerModel : UIModalModel
{
	// Token: 0x06004EF0 RID: 20208 RVA: 0x00196330 File Offset: 0x00194530
	public UIModalMetapowerModel()
	{
		this.visualStyle = eModalVisualStyle.MetapowerBreakdown;
	}

	// Token: 0x04005347 RID: 21319
	public int basePlayerRating;

	// Token: 0x04005348 RID: 21320
	public int gearRating;

	// Token: 0x04005349 RID: 21321
	public int damageTypeBonus;

	// Token: 0x0400534A RID: 21322
	public int multiplayerBonus;

	// Token: 0x0400534B RID: 21323
	public int totalPlayerRating;

	// Token: 0x0400534C RID: 21324
	public eDamageType damageType;
}
