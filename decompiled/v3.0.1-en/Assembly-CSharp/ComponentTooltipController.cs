using System;
using UnityEngine;

// Token: 0x02000759 RID: 1881
public class ComponentTooltipController : TooltipController, ITooltipController<ItemInstance>, ITooltipController
{
	// Token: 0x06003706 RID: 14086 RVA: 0x00135F34 File Offset: 0x00134134
	public void SetTooltipData(ItemInstance item)
	{
		if (item == null)
		{
			DebugSystem.LogError("Null equipment!");
			return;
		}
		this.itemStats.SetItem(item, false, null);
		this.descriptionLabel.text = item.Model.description;
		this.feedValueContainer.SetActive(item.Model.IsMaterial);
		this.feedValueLabel.LiteralText = ((!item.Model.IsMaterial) ? string.Empty : item.GetSacrificeXPValue(null).ToString());
	}

	// Token: 0x04003FCE RID: 16334
	public UIItemStats itemStats;

	// Token: 0x04003FCF RID: 16335
	public UILabel descriptionLabel;

	// Token: 0x04003FD0 RID: 16336
	public UILabel feedValueLabel;

	// Token: 0x04003FD1 RID: 16337
	public GameObject feedValueContainer;
}
