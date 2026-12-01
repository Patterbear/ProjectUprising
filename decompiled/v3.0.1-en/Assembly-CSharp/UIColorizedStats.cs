using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000AE7 RID: 2791
public class UIColorizedStats : MonoBehaviour
{
	// Token: 0x06005570 RID: 21872 RVA: 0x001B8160 File Offset: 0x001B6360
	public void SetSpirit(SpiritModel model)
	{
		this.SetColorForTier(model.TierColor);
		this.SetColorForRarity(model.RarityColor);
	}

	// Token: 0x06005571 RID: 21873 RVA: 0x001B8188 File Offset: 0x001B6388
	public void SetItem(ItemModel model)
	{
		this.SetColorForTier(model.TierColor);
		this.SetColorForRarity(model.rarity.GetColor());
	}

	// Token: 0x06005572 RID: 21874 RVA: 0x001B81A8 File Offset: 0x001B63A8
	private void SetColorForTier(Color color)
	{
		foreach (UIWidget uiwidget in this.tierColored)
		{
			uiwidget.color = color;
		}
	}

	// Token: 0x06005573 RID: 21875 RVA: 0x001B8210 File Offset: 0x001B6410
	private void SetColorForRarity(Color color)
	{
		foreach (UIWidget uiwidget in this.rarityColored)
		{
			uiwidget.color = color;
		}
	}

	// Token: 0x04005A52 RID: 23122
	public List<UIWidget> tierColored;

	// Token: 0x04005A53 RID: 23123
	public List<UIWidget> rarityColored;
}
