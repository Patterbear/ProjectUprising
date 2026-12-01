using System;

// Token: 0x020008CA RID: 2250
public class ElementTooltipController : TooltipController, ITooltipController<ElementTooltipData>, ITooltipController
{
	// Token: 0x0600433A RID: 17210 RVA: 0x00160790 File Offset: 0x0015E990
	public void SetTooltipData(ElementTooltipData data)
	{
		this.nameLabel.text = data.ElementType.GetLocalizedLabelForElement();
		this.icon.spriteName = data.ElementType.GetSpriteName();
		this.icon.color = data.ElementType.GetColor();
		this.descriptionLabel.text = data.ElementType.GetLocalizedDescriptionForElement();
	}

	// Token: 0x04004998 RID: 18840
	public UILabel nameLabel;

	// Token: 0x04004999 RID: 18841
	public UILabel descriptionLabel;

	// Token: 0x0400499A RID: 18842
	public UISprite icon;
}
