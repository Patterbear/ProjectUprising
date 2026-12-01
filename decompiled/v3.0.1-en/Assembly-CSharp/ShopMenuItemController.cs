using System;

// Token: 0x02000A8F RID: 2703
public class ShopMenuItemController : CarouselPanel
{
	// Token: 0x17000D55 RID: 3413
	// (get) Token: 0x06005339 RID: 21305 RVA: 0x001ADA0C File Offset: 0x001ABC0C
	// (set) Token: 0x0600533A RID: 21306 RVA: 0x001ADA14 File Offset: 0x001ABC14
	public new ShopMenuCarouselPanelModel Model { get; private set; }

	// Token: 0x0600533B RID: 21307 RVA: 0x001ADA20 File Offset: 0x001ABC20
	public override void SetData()
	{
		this.Model = (base.Model as ShopMenuCarouselPanelModel);
		NGUITools.SetActive(this.featuredFrame.gameObject, this.Model.MenuItem == eShopScreen.Featured);
		this.menuItemLabel.text = this.Model.MenuItem.GetNameID();
		this.menuItemArt.SetTexture(this.Model.MenuItem.GetArtPath(), string.Empty);
	}

	// Token: 0x040057E2 RID: 22498
	public UIWidget featuredFrame;

	// Token: 0x040057E3 RID: 22499
	public FusionIcon menuItemArt;

	// Token: 0x040057E4 RID: 22500
	public UILabel menuItemLabel;
}
