using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A91 RID: 2705
public class ShopPackageUIController : UIModalWindow
{
	// Token: 0x0600533E RID: 21310 RVA: 0x001ADAB0 File Offset: 0x001ABCB0
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		UIModalShopPackageModel uimodalShopPackageModel = (UIModalShopPackageModel)model;
		this.acceptButton.gameObject.SetActive(false);
		this.declineButton.gameObject.SetActive(false);
		this.centerBtn.SetActive(true);
		GameObject prefab = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_ShopPackageDialogue_Contents");
		int num = 0;
		for (int i = 0; i < uimodalShopPackageModel.redeemers.Count; i++)
		{
			if (uimodalShopPackageModel.redeemers[i].GetPrizeType() != PrizeData.PrizeType.Unknown)
			{
				num++;
				RedeemerItem redeemer = uimodalShopPackageModel.redeemers[i];
				GameObject gameObject = NGUITools.AddChild(this.contentsGrid.gameObject, prefab);
				GameObject parent = gameObject;
				Transform transform = gameObject.transform.FindChild("IconLocator");
				if (transform != null)
				{
					parent = transform.gameObject;
				}
				RewardIcon.Create(parent, redeemer, false, false);
				gameObject.GetComponentInChildren<UILabel>().LiteralText = uimodalShopPackageModel.redeemers[i].GetLocalizedPrizeName();
			}
		}
		this.contentsGrid.Reposition();
	}

	// Token: 0x040057E7 RID: 22503
	public GameObject centerBtn;

	// Token: 0x040057E8 RID: 22504
	public UIGrid contentsGrid;
}
