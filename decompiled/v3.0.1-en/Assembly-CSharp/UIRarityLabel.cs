using System;
using UnityEngine;

// Token: 0x020009EE RID: 2542
public class UIRarityLabel : MonoBehaviour
{
	// Token: 0x06004D94 RID: 19860 RVA: 0x0018ED24 File Offset: 0x0018CF24
	public void SetupLabel(eItemRarity rarity)
	{
		int num = (int)(rarity + 1);
		this.star.spriteName = rarity.GetFullStarSpriteName();
		this.star.color = rarity.GetColor();
		this.numStars.LiteralText = num.ToString();
		this.rarityLabel.text = "ID_UI_ITEM_VANITY";
		this.star.UpdateAnchors();
		this.rarityLabel.UpdateAnchors();
		ItemExtensions.AssignLabelGradient(rarity, this.numStars);
		ItemExtensions.AssignLabelGradient(rarity, this.rarityLabel);
		if (this.container == null)
		{
			this.container = base.GetComponent<UIFusionScaledWidgetContainer>();
		}
		if (this.container != null)
		{
			this.container.Reposition();
		}
	}

	// Token: 0x040051F1 RID: 20977
	public UISprite star;

	// Token: 0x040051F2 RID: 20978
	public UILabel numStars;

	// Token: 0x040051F3 RID: 20979
	public UILabel rarityLabel;

	// Token: 0x040051F4 RID: 20980
	private UIFusionScaledWidgetContainer container;
}
