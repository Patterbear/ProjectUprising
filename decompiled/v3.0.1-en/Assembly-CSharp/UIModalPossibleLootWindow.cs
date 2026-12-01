using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A2B RID: 2603
public class UIModalPossibleLootWindow : UIModalWindow
{
	// Token: 0x06004F42 RID: 20290 RVA: 0x00197914 File Offset: 0x00195B14
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalPossibleLootModel uimodalPossibleLootModel = model as UIModalPossibleLootModel;
		List<RewardIcon> guaranteedRewards = new List<RewardIcon>();
		int num = 0;
		if (uimodalPossibleLootModel.guaranteedRewards != null)
		{
			bool flag = true;
			int num2 = 0;
			while (num2 < uimodalPossibleLootModel.guaranteedRewards.Count && num < GlobalBalanceData.Instance.maxBestPossibleLootItemsShown)
			{
				RedeemerItem redeemerItem = uimodalPossibleLootModel.guaranteedRewards[num2];
				PrizeData.PrizeType prizeType;
				if (redeemerItem != null && (prizeType = redeemerItem.GetPrizeType()) != PrizeData.PrizeType.Unknown)
				{
					bool showQuantity = flag && prizeType.ShouldShowQuantity();
					RewardIcon item = RewardIcon.Create(this.possibleRewardsGrid.gameObject, redeemerItem, showQuantity, false);
					guaranteedRewards.Add(item);
				}
				num2++;
				num++;
			}
		}
		if (uimodalPossibleLootModel.possibleRewards != null)
		{
			int num3 = 0;
			while (num3 < uimodalPossibleLootModel.possibleRewards.Count && num < GlobalBalanceData.Instance.maxBestPossibleLootItemsShown)
			{
				RewardIcon.Create(this.possibleRewardsGrid.gameObject, uimodalPossibleLootModel.possibleRewards[num3]);
				num3++;
				num++;
			}
		}
		this.possibleRewardsGrid.Reposition();
		if (guaranteedRewards.Count > 0)
		{
			Coroutines.NextFrame(delegate
			{
				if (this == null || guaranteedRewards.Count == 0 || guaranteedRewards[0] == null || this.guaranteedItemsSizeReference == null)
				{
					return;
				}
				Bounds bounds = NGUIMath.CalculateAbsoluteWidgetBounds(guaranteedRewards[0].transform);
				for (int i = 1; i < guaranteedRewards.Count; i++)
				{
					bounds.Encapsulate(NGUIMath.CalculateAbsoluteWidgetBounds(guaranteedRewards[i].transform));
				}
				this.guaranteedItemsSizeReference.transform.position = bounds.center;
				Vector3 vector = this.guaranteedItemsSizeReference.transform.parent.InverseTransformVector(bounds.size);
				this.guaranteedItemsSizeReference.width = Mathf.RoundToInt(vector.x);
				this.guaranteedItemsSizeReference.height = Mathf.RoundToInt(vector.y);
			});
		}
		else
		{
			this.guaranteedItemsDisplay.SetActive(false);
		}
	}

	// Token: 0x040053E7 RID: 21479
	public UIGrid possibleRewardsGrid;

	// Token: 0x040053E8 RID: 21480
	public UIWidget guaranteedItemsSizeReference;

	// Token: 0x040053E9 RID: 21481
	public GameObject guaranteedItemsDisplay;
}
