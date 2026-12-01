using System;

// Token: 0x02000A8E RID: 2702
public class ShopMenuCarouselPanelModel : ShopCarouselPanelModel
{
	// Token: 0x06005334 RID: 21300 RVA: 0x001AD9A4 File Offset: 0x001ABBA4
	public ShopMenuCarouselPanelModel(eShopScreen screen, bool isBig = false)
	{
		this.MenuItem = screen;
		this._isBig = isBig;
	}

	// Token: 0x17000D54 RID: 3412
	// (get) Token: 0x06005335 RID: 21301 RVA: 0x001AD9BC File Offset: 0x001ABBBC
	// (set) Token: 0x06005336 RID: 21302 RVA: 0x001AD9C4 File Offset: 0x001ABBC4
	public eShopScreen MenuItem { get; private set; }

	// Token: 0x06005337 RID: 21303 RVA: 0x001AD9D0 File Offset: 0x001ABBD0
	public override string GetPrefabPath()
	{
		return string.Format("UIPrefabs/GlobalUI_Elements/{0}", (!this._isBig) ? "UI_ShopMenuItem_Small" : "UI_ShopMenuItem_Big");
	}

	// Token: 0x040057E0 RID: 22496
	private bool _isBig;
}
