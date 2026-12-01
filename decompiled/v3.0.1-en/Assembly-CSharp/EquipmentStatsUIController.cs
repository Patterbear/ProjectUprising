using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200075B RID: 1883
public class EquipmentStatsUIController : MonoBehaviour
{
	// Token: 0x140000AB RID: 171
	// (add) Token: 0x0600370A RID: 14090 RVA: 0x00136128 File Offset: 0x00134328
	// (remove) Token: 0x0600370B RID: 14091 RVA: 0x00136144 File Offset: 0x00134344
	public event Action onExpanded;

	// Token: 0x1700076F RID: 1903
	// (get) Token: 0x0600370C RID: 14092 RVA: 0x00136160 File Offset: 0x00134360
	private StatsComponent StatsComponent
	{
		get
		{
			if (this._statsComponent == null)
			{
				GameObject gameObject = PlayerManager.LocalPlayerGameObject();
				if (gameObject != null && gameObject.GetComponent<StatsComponent>() != null)
				{
					this._statsComponent = PlayerManager.LocalPlayerGameObject().GetComponent<StatsComponent>();
				}
			}
			return this._statsComponent;
		}
	}

	// Token: 0x17000770 RID: 1904
	// (get) Token: 0x0600370D RID: 14093 RVA: 0x001361B8 File Offset: 0x001343B8
	private ItemInventoryComponent ItemInventoryComponent
	{
		get
		{
			if (this._itemInventory == null)
			{
				GameObject gameObject = PlayerManager.LocalPlayerGameObject();
				if (gameObject != null && gameObject.GetComponent<ItemInventoryComponent>() != null)
				{
					this._itemInventory = PlayerManager.LocalPlayerGameObject().GetComponent<ItemInventoryComponent>();
				}
			}
			return this._itemInventory;
		}
	}

	// Token: 0x0600370E RID: 14094 RVA: 0x00136210 File Offset: 0x00134410
	public void SetItem(ItemInstance item)
	{
		this._item = item;
		if (this.nameLabel != null)
		{
			this.nameLabel.text = ((!string.IsNullOrEmpty(item.Model.displayName)) ? item.Model.displayName : "MISSING");
			this.nameLabel.color = item.Rarity.GetColor();
		}
		if (this.levelLabel != null)
		{
			this.levelLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				item.PowerUpLevel,
				item.Model.maxPowerUpLevel
			});
		}
		UIRarityStars.SetupRarityForItem(item.Model, this.rarityStars, this.rarityLabel, true);
		if (this.tier != null)
		{
			if (item.Model.tier > 1)
			{
				this.tier.gameObject.SetActive(true);
				this.tier.SetTier(item.Model.tier);
			}
			else
			{
				this.tier.gameObject.SetActive(false);
			}
		}
		if (this.metaPowerLabel != null)
		{
			int currentOffense = this.StatsComponent.GetCurrentOffense(eElement.None);
			int currentDefense = this.StatsComponent.GetCurrentDefense(eDamageType.None, false);
			int num = 0;
			int num2 = 0;
			eItemSlot slot = item.Model.slot;
			ItemInstance equippedItemBySlot = CharacterManager.Instance.CurrentCharacter.EquipmentRecord.GetEquippedItemBySlot(slot);
			this.ItemInventoryComponent.GetReplacedMetaPower(equippedItemBySlot, item, out num, out num2);
			int num3 = num - currentOffense + (num2 - currentDefense);
			if (num3 > 0)
			{
				this.metaPowerLabel.LiteralText = "+" + num3.ToString();
				this.metaPowerLabel.color = GlobalUIData.Instance.genericGreen;
			}
			else if (num3 < 0)
			{
				this.metaPowerLabel.LiteralText = num3.ToString();
				this.metaPowerLabel.color = GlobalUIData.Instance.genericRed;
			}
			else
			{
				this.metaPowerLabel.LiteralText = "---";
				this.metaPowerLabel.color = GlobalUIData.Instance.offenseAlternativeColor;
			}
		}
		if (item.Model.elementType != eElement.None)
		{
			this.elementContainer.SetActive(true);
			this.elementIcon.spriteName = item.Model.elementType.GetSpriteName();
			this.elementIcon.color = item.Model.elementType.GetColor();
			this.elementLabel.color = this.elementIcon.color;
			ElementInfoController component = this.elementIcon.GetComponent<ElementInfoController>();
			component.TooltipData = new ElementTooltipData
			{
				ElementType = item.Model.elementType
			};
		}
		else
		{
			this.elementContainer.SetActive(false);
		}
		this.GenerateDetailedStats();
	}

	// Token: 0x0600370F RID: 14095 RVA: 0x001364F8 File Offset: 0x001346F8
	private void GenerateDetailedStats()
	{
		if (null == this.StatsComponent)
		{
			return;
		}
		GameObject prefab = (GameObject)this.statsContainerPrefab.Value;
		this._statLabels = new List<UIListedItemStat>();
		List<StatModifier> combinedModifiers = this._item.GetCombinedModifiers(null);
		int i = 0;
		while (i < combinedModifiers.Count)
		{
			StatModifier statModifier = combinedModifiers[i];
			eStatCategory statCategory = GlobalBalanceData.Instance.GetStatCategory(statModifier.AffectedStat);
			int scrollOrder;
			if (statCategory == eStatCategory.Offense)
			{
				scrollOrder = 53 + i;
				goto IL_A0;
			}
			if (statCategory == eStatCategory.Defense)
			{
				scrollOrder = 253 + i;
				goto IL_A0;
			}
			if (statCategory == eStatCategory.Utility)
			{
				scrollOrder = 453 + i;
				goto IL_A0;
			}
			IL_AA:
			i++;
			continue;
			IL_A0:
			this.AddStat(prefab, statModifier, scrollOrder);
			goto IL_AA;
		}
		this.statTable.Reposition();
	}

	// Token: 0x06003710 RID: 14096 RVA: 0x001365CC File Offset: 0x001347CC
	private void AddStat(GameObject prefab, StatModifier modifier, int scrollOrder)
	{
		GameObject gameObject = NGUITools.AddChild(this.statTable.gameObject, prefab);
		gameObject.GetComponent<UIListedItemStat>().SetStat(modifier);
		gameObject.transform.localPosition = new Vector3(0f, (float)(-(float)scrollOrder), 0f);
		UIWidget component = gameObject.GetComponent<UIWidget>();
		component.leftAnchor.target = this.scrollView.transform;
		component.leftAnchor.absolute = 0;
		component.rightAnchor.target = this.scrollView.transform;
		component.rightAnchor.absolute = 0;
		this._statLabels.Add(gameObject.GetComponent<UIListedItemStat>());
	}

	// Token: 0x06003711 RID: 14097 RVA: 0x00136670 File Offset: 0x00134870
	public void OnExpanded()
	{
		if (this.onExpanded != null)
		{
			this.onExpanded();
		}
	}

	// Token: 0x04003FDB RID: 16347
	private const int kOffensiveOffset = 53;

	// Token: 0x04003FDC RID: 16348
	private const int kDefensiveOffset = 253;

	// Token: 0x04003FDD RID: 16349
	private const int kSecondaryOffset = 453;

	// Token: 0x04003FDE RID: 16350
	public UILabel nameLabel;

	// Token: 0x04003FDF RID: 16351
	public UILabel levelLabel;

	// Token: 0x04003FE0 RID: 16352
	public UIRarityStars rarityStars;

	// Token: 0x04003FE1 RID: 16353
	public UIRarityLabel rarityLabel;

	// Token: 0x04003FE2 RID: 16354
	public UITierDisplay tier;

	// Token: 0x04003FE3 RID: 16355
	public UILabel metaPowerLabel;

	// Token: 0x04003FE4 RID: 16356
	public UIScrollView scrollView;

	// Token: 0x04003FE5 RID: 16357
	public UITable statTable;

	// Token: 0x04003FE6 RID: 16358
	public GameObject elementContainer;

	// Token: 0x04003FE7 RID: 16359
	public UISprite elementIcon;

	// Token: 0x04003FE8 RID: 16360
	public UILabel elementLabel;

	// Token: 0x04003FE9 RID: 16361
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference statsContainerPrefab;

	// Token: 0x04003FEA RID: 16362
	private List<UIListedItemStat> _statLabels;

	// Token: 0x04003FEB RID: 16363
	private ItemInstance _item;

	// Token: 0x04003FEC RID: 16364
	private StatsComponent _statsComponent;

	// Token: 0x04003FED RID: 16365
	private ItemInventoryComponent _itemInventory;
}
