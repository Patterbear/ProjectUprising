using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A90 RID: 2704
public class UIModalShopPackageModel : UIModalModel
{
	// Token: 0x0600533C RID: 21308 RVA: 0x001ADA98 File Offset: 0x001ABC98
	public UIModalShopPackageModel()
	{
		this.visualStyle = eModalVisualStyle.ShopPackage;
	}

	// Token: 0x040057E6 RID: 22502
	public List<RedeemerItem> redeemers;
}
