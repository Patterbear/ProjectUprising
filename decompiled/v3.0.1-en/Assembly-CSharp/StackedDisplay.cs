using System;
using UnityEngine;

// Token: 0x02000769 RID: 1897
public class StackedDisplay : MonoBehaviour
{
	// Token: 0x06003797 RID: 14231 RVA: 0x001396D4 File Offset: 0x001378D4
	public void Hide()
	{
		this.stackedNumberContainer.SetActive(false);
	}

	// Token: 0x06003798 RID: 14232 RVA: 0x001396E4 File Offset: 0x001378E4
	public void SetStackedNumber(eItemRarity rarity, int number)
	{
		this.SetStackedNumber(rarity.GetColor(), rarity.GetStackedFrameSpriteName(), number);
	}

	// Token: 0x06003799 RID: 14233 RVA: 0x001396FC File Offset: 0x001378FC
	public void SetStackedNumber(Color frameColor, string frameSprite, int number)
	{
		if (number > 1)
		{
			this.SetStackedNumberAndColor(frameColor, frameSprite, number, Color.white);
		}
		else
		{
			this.Hide();
		}
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x0013972C File Offset: 0x0013792C
	public void SetRemainingStackedNumber(eItemRarity rarity, int number)
	{
		this.SetStackedNumberAndColor(rarity.GetColor(), rarity.GetStackedFrameSpriteName(), number, Color.red);
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x00139754 File Offset: 0x00137954
	private void SetStackedNumberAndColor(Color frameColor, string frameSprite, int number, Color numberColor)
	{
		this.stackedNumberContainer.SetActive(true);
		this.stackedNumberLabel.LiteralText = string.Format(StringUtils.GetLocalized("ID_UI_STACKED_NUMBER"), number.ToString());
		this.stackedNumberLabel.color = numberColor;
		this.stackedNumberFrame.color = frameColor;
		this.stackedNumberFrame.spriteName = frameSprite;
	}

	// Token: 0x0600379C RID: 14236 RVA: 0x001397B4 File Offset: 0x001379B4
	public static StackedDisplay CreateStackedDisplay(GameObject parent, GameObject stackedNumberContainer, UILabel stackedNumberLabel, UISprite stackedNumberFrame)
	{
		StackedDisplay stackedDisplay = parent.AddComponent<StackedDisplay>();
		stackedDisplay.stackedNumberContainer = stackedNumberContainer;
		stackedDisplay.stackedNumberLabel = stackedNumberLabel;
		stackedDisplay.stackedNumberFrame = stackedNumberFrame;
		return stackedDisplay;
	}

	// Token: 0x0400405C RID: 16476
	public GameObject stackedNumberContainer;

	// Token: 0x0400405D RID: 16477
	public UILabel stackedNumberLabel;

	// Token: 0x0400405E RID: 16478
	public UISprite stackedNumberFrame;
}
