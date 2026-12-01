using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x0200092A RID: 2346
public class UIArmoryRewardsModalModel : UIModalModel
{
	// Token: 0x17000BC8 RID: 3016
	// (get) Token: 0x060046C5 RID: 18117 RVA: 0x0016D27C File Offset: 0x0016B47C
	public override eModalVisualStyle VisualStyle
	{
		get
		{
			return (!(this.setModel != null) || this.setModel.type != ArmorySetModel.eArmorySetType.Armor) ? ((this.models == null || this.models.Count <= 1) ? eModalVisualStyle.ArmoryRewards : eModalVisualStyle.ArmoryCollection) : eModalVisualStyle.ArmorySetCompletion;
		}
	}

	// Token: 0x04004C46 RID: 19526
	public List<GearModel> models;

	// Token: 0x04004C47 RID: 19527
	public bool isCompleted;

	// Token: 0x04004C48 RID: 19528
	public List<RedeemerItem> redeemers;

	// Token: 0x04004C49 RID: 19529
	public ArmorySetModel setModel;

	// Token: 0x04004C4A RID: 19530
	public BlueprintModel blueprintModel;
}
