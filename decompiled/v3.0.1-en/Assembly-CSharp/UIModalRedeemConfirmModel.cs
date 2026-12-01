using System;
using EB.Sparx;

// Token: 0x02000A50 RID: 2640
public class UIModalRedeemConfirmModel : UIModalModel
{
	// Token: 0x06005055 RID: 20565 RVA: 0x0019CC20 File Offset: 0x0019AE20
	public UIModalRedeemConfirmModel(RedeemerItem redeemer)
	{
		this.visualStyle = eModalVisualStyle.RedeemConfirmation;
		this.redeemer = redeemer;
	}

	// Token: 0x040054F4 RID: 21748
	public RedeemerItem redeemer;
}
