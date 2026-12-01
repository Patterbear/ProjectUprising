using System;

// Token: 0x0200078A RID: 1930
public class WeaponBlueprintTooltip : TooltipController, ITooltipController<ArmorySetModel>, ITooltipController
{
	// Token: 0x06003880 RID: 14464 RVA: 0x0013F7C8 File Offset: 0x0013D9C8
	public void SetTooltipData(ArmorySetModel data)
	{
		this.nameLabel.text = data.DisplayName;
		ArmoryUtils.PopulateGridWithInstances(data, this.requirementsGrid, ref this.icons, 1, false);
		if (!string.IsNullOrEmpty(data.LocationDescription))
		{
			this.descriptionLabel.overflowMethod = UILabel.Overflow.ResizeHeight;
			this.descriptionLabel.text = data.LocationDescription;
		}
	}

	// Token: 0x04004180 RID: 16768
	public UILabel nameLabel;

	// Token: 0x04004181 RID: 16769
	public UIGrid requirementsGrid;

	// Token: 0x04004182 RID: 16770
	public UILabel descriptionLabel;

	// Token: 0x04004183 RID: 16771
	private BaseItemIcon[] icons;
}
