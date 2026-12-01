using System;

// Token: 0x0200078B RID: 1931
public class BattlePlansConvertedModalModel : UIModalModel
{
	// Token: 0x06003881 RID: 14465 RVA: 0x0013F828 File Offset: 0x0013DA28
	public BattlePlansConvertedModalModel(int battleReadiness, int battlePlans)
	{
		this.visualStyle = eModalVisualStyle.Custom;
		this.battleReadiness = battleReadiness;
		this.battlePlans = battlePlans;
		this.prefabName = "UIPrefabs/SectorMap/UI_BattlePlansConverted_Container";
	}

	// Token: 0x04004184 RID: 16772
	public int battleReadiness;

	// Token: 0x04004185 RID: 16773
	public int battlePlans;
}
