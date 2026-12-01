using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A05 RID: 2565
public class UILoginBonusConfirmationModel : UIModalModel
{
	// Token: 0x06004E4E RID: 20046 RVA: 0x00192734 File Offset: 0x00190934
	public UILoginBonusConfirmationModel()
	{
		this.visualStyle = eModalVisualStyle.LoginPrizeDialog;
	}

	// Token: 0x04005290 RID: 21136
	public List<RedeemerItem> redeemers;
}
