using System;
using UnityEngine;

// Token: 0x0200076D RID: 1901
public class UIItemComparison : MonoBehaviour
{
	// Token: 0x060037B2 RID: 14258 RVA: 0x00139BC0 File Offset: 0x00137DC0
	private void GetComponents()
	{
		GameObject x = PlayerManager.LocalPlayerGameObject();
		if (x != null)
		{
			this._statsComponent = PlayerManager.LocalPlayerGameObject().GetComponent<StatsComponent>();
			this._itemInventory = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
		}
	}

	// Token: 0x060037B3 RID: 14259 RVA: 0x00139C00 File Offset: 0x00137E00
	public void SetItem(ItemInstance item, ItemInstance compareTo = null)
	{
		if (null == this._statsComponent || null == this._itemInventory)
		{
			this.GetComponents();
		}
		int currentOffense = this._statsComponent.GetCurrentOffense(eElement.None);
		int currentDefense = this._statsComponent.GetCurrentDefense(eDamageType.None, false);
		int currentMetaPower = this._statsComponent.GetCurrentMetaPower(eDamageType.None, 1);
		int num = 0;
		int num2 = 0;
		int replacedMetaPower = this._itemInventory.GetReplacedMetaPower(compareTo, item, out num, out num2);
		if (num == currentOffense)
		{
			this.offenseLabel.LiteralText = "---";
			this.offenseLabel.color = GlobalUIData.Instance.offenseAlternativeColor;
		}
		else if (num > currentOffense)
		{
			this.offenseLabel.LiteralText = "+" + (num - currentOffense).ToString();
			this.offenseLabel.color = GlobalUIData.Instance.genericGreen;
		}
		else if (num < currentOffense)
		{
			this.offenseLabel.LiteralText = (num - currentOffense).ToString();
			this.offenseLabel.color = GlobalUIData.Instance.genericRed;
		}
		if (num2 == currentDefense)
		{
			this.defenseLabel.LiteralText = "---";
			this.defenseLabel.color = GlobalUIData.Instance.defenseAlternativeColor;
		}
		else if (num2 > currentDefense)
		{
			this.defenseLabel.LiteralText = "+" + (num2 - currentDefense).ToString();
			this.defenseLabel.color = GlobalUIData.Instance.genericGreen;
		}
		else if (num2 < currentDefense)
		{
			this.defenseLabel.LiteralText = (num2 - currentDefense).ToString();
			this.defenseLabel.color = GlobalUIData.Instance.genericRed;
		}
		if (this.metaPowerLabel != null)
		{
			if (replacedMetaPower == currentMetaPower)
			{
				this.metaPowerLabel.LiteralText = "---";
				this.metaPowerLabel.color = Color.white;
			}
			else if (replacedMetaPower > currentMetaPower)
			{
				this.metaPowerLabel.LiteralText = "+" + (replacedMetaPower - currentMetaPower).ToString();
				this.metaPowerLabel.color = GlobalUIData.Instance.genericGreen;
			}
			else if (replacedMetaPower < currentMetaPower)
			{
				this.metaPowerLabel.LiteralText = (replacedMetaPower - currentMetaPower).ToString();
				this.metaPowerLabel.color = GlobalUIData.Instance.genericRed;
			}
		}
	}

	// Token: 0x04004070 RID: 16496
	public UILabel offenseLabel;

	// Token: 0x04004071 RID: 16497
	public UILabel defenseLabel;

	// Token: 0x04004072 RID: 16498
	public UILabel metaPowerLabel;

	// Token: 0x04004073 RID: 16499
	private StatsComponent _statsComponent;

	// Token: 0x04004074 RID: 16500
	private ItemInventoryComponent _itemInventory;
}
