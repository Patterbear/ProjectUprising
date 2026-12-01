using System;

// Token: 0x02000211 RID: 529
public class BlueprintTooltip : TooltipController, ITooltipController<BlueprintModel>, ITooltipController
{
	// Token: 0x0600124F RID: 4687 RVA: 0x0008C244 File Offset: 0x0008A444
	public void SetTooltipData(BlueprintModel data)
	{
		this.nameLabel.text = data.displayName;
		this.stars.SetStars(data.Rarity, data.Rarity);
		this.descriptionLabel.text = data.description;
	}

	// Token: 0x04000E31 RID: 3633
	public UILabel nameLabel;

	// Token: 0x04000E32 RID: 3634
	public UIRarityStars stars;

	// Token: 0x04000E33 RID: 3635
	public UILabel descriptionLabel;
}
