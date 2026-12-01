using System;

// Token: 0x02000785 RID: 1925
public class ArmorBlueprintTooltip : TooltipController, ITooltipController<ArmorySetModel>, ITooltipController
{
	// Token: 0x0600385A RID: 14426 RVA: 0x0013E744 File Offset: 0x0013C944
	public void SetTooltipData(ArmorySetModel data)
	{
		this.nameLabel.text = data.DisplayName;
		this.stars.SetStars(data.Rarity, data.MetaSet.GetMaxRarity());
		ArmoryUtils.PopulateGridWithInstances(data, this.requirementsGrid, ref this.icons, 5, false);
		if (!string.IsNullOrEmpty(data.LocationDescription))
		{
			this.descriptionLabel.overflowMethod = UILabel.Overflow.ResizeHeight;
			this.descriptionLabel.text = data.LocationDescription;
		}
	}

	// Token: 0x0400415B RID: 16731
	public UILabel nameLabel;

	// Token: 0x0400415C RID: 16732
	public UIGrid requirementsGrid;

	// Token: 0x0400415D RID: 16733
	public UIRarityStars stars;

	// Token: 0x0400415E RID: 16734
	public UILabel descriptionLabel;

	// Token: 0x0400415F RID: 16735
	private BaseItemIcon[] icons;
}
