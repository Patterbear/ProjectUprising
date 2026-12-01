using System;
using EB.Sparx;

// Token: 0x02000777 RID: 1911
public class GenericItemDetails : MerchantInfoItemDetails
{
	// Token: 0x060037F4 RID: 14324 RVA: 0x0013C208 File Offset: 0x0013A408
	public override void Setup(MerchantItem item)
	{
		this.typeLabel.text = item.Type;
	}

	// Token: 0x040040E4 RID: 16612
	public UILabel typeLabel;
}
