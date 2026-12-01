using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AA8 RID: 2728
public class StoryTaskRewardsGridLogic : MonoBehaviour
{
	// Token: 0x060053BF RID: 21439 RVA: 0x001B0208 File Offset: 0x001AE408
	public void Cleanup()
	{
		if (this._icons != null)
		{
			foreach (RewardIcon rewardIcon in this._icons)
			{
				UnityEngine.Object.Destroy(rewardIcon.gameObject);
			}
		}
		this._icons = new List<RewardIcon>();
	}

	// Token: 0x060053C0 RID: 21440 RVA: 0x001B0288 File Offset: 0x001AE488
	public void SetUp(List<RedeemerItem> guaranteed, List<ItemModel> possible, int maxItems = 5, bool showQuantities = true)
	{
		this.Cleanup();
		int num = 0;
		int num2 = 0;
		while (num2 < guaranteed.Count && maxItems > 0)
		{
			RedeemerItem redeemerItem = guaranteed[num2];
			PrizeData.PrizeType prizeType;
			if (redeemerItem != null && (prizeType = redeemerItem.GetPrizeType()) != PrizeData.PrizeType.Unknown)
			{
				bool showQuantity = showQuantities && prizeType.ShouldShowQuantity();
				RewardIcon item = RewardIcon.Create(this.guaranteedGrid.gameObject, redeemerItem, showQuantity, false);
				this._icons.Add(item);
				num++;
				maxItems--;
			}
			num2++;
		}
		bool flag = num > 0;
		int num3 = 0;
		int num4 = 0;
		while (num4 < possible.Count && maxItems > 0)
		{
			RewardIcon item = RewardIcon.Create(this.possibleGrid.gameObject, possible[num4]);
			this._icons.Add(item);
			num3++;
			maxItems--;
			num4++;
		}
		bool active = num3 > 0;
		if (this.filledPossible != null && this.emptyPossible != null)
		{
			Transform transform = (!flag) ? this.emptyPossible : this.filledPossible;
			this.possibleContainer.transform.localPosition = transform.localPosition;
			this.possibleContainer.transform.localScale = transform.localScale;
		}
		if (this.filledGuaranteed != null && this.emptyGuaranteed != null)
		{
			Transform transform2 = (!flag) ? this.emptyGuaranteed : this.filledGuaranteed;
			this.guaranteedContainer.transform.localPosition = transform2.localPosition;
			this.guaranteedContainer.transform.localScale = transform2.localScale;
		}
		this.possibleContainer.SetActive(active);
		this.guaranteedContainer.SetActive(flag);
		UIRectContainer component = this.guaranteedGrid.gameObject.GetComponent<UIRectContainer>();
		if (component != null)
		{
			component.ForceRefreshBounds();
		}
		UIRectContainer component2 = this.possibleGrid.gameObject.GetComponent<UIRectContainer>();
		if (component2 != null)
		{
			component2.ForceRefreshBounds();
		}
		Coroutines.NextFrame(delegate
		{
			if (this == null)
			{
				return;
			}
			this.guaranteedGrid.Reposition();
			this.possibleGrid.Reposition();
		});
	}

	// Token: 0x0400585C RID: 22620
	public UIGrid possibleGrid;

	// Token: 0x0400585D RID: 22621
	public GameObject possibleContainer;

	// Token: 0x0400585E RID: 22622
	public Transform filledPossible;

	// Token: 0x0400585F RID: 22623
	public Transform emptyPossible;

	// Token: 0x04005860 RID: 22624
	public UIGrid guaranteedGrid;

	// Token: 0x04005861 RID: 22625
	public GameObject guaranteedContainer;

	// Token: 0x04005862 RID: 22626
	public Transform filledGuaranteed;

	// Token: 0x04005863 RID: 22627
	public Transform emptyGuaranteed;

	// Token: 0x04005864 RID: 22628
	private List<RewardIcon> _icons;
}
