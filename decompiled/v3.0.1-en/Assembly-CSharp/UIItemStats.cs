using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000771 RID: 1905
public class UIItemStats : MonoBehaviour
{
	// Token: 0x060037D2 RID: 14290 RVA: 0x0013AD6C File Offset: 0x00138F6C
	public void SetItem(ItemInstance item, bool showComparison, ItemInstance compareTo)
	{
		this._item = item;
		if (this.itemName != null)
		{
			this.itemName.text = ((!string.IsNullOrEmpty(item.Model.displayName)) ? item.Model.displayName : "MISSING");
			this.itemName.color = item.Model.rarity.GetColor();
		}
		UIRarityStars.SetupRarityForItem(item.Model, this.rarityStars, this.rarityLabel, true);
		if (item.Model.IsEquipment)
		{
			if (this.itemLevelContainer != null && item.Model.isVanity && this.hideLevelForVanity)
			{
				this.itemLevelContainer.SetActive(false);
			}
			if (this.itemLevel != null && (this.useSingleLevelLabel || this.itemMaxLevel != null))
			{
				if (item.PowerUpLevel != item.Model.maxPowerUpLevel)
				{
					this.itemLevel.color = Color.white;
					string text = NGUIText.EncodeColor(GlobalUIData.Instance.levelTextColor);
					string text2 = NGUIText.EncodeColor(GlobalUIData.Instance.genericGrey);
					if (this.useSingleLevelLabel)
					{
						this.itemLevel.LiteralText = string.Format("[{0}]{1}[-]/[{2}]{3}[-]", new object[]
						{
							text,
							item.PowerUpLevel,
							text2,
							item.Model.maxPowerUpLevel
						});
					}
					else
					{
						this.itemLevel.LiteralText = string.Format("[{0}]{1}[-]", text, item.PowerUpLevel);
						this.itemMaxLevel.LiteralText = string.Format("[{0}]/{1}[-]", text2, item.Model.maxPowerUpLevel);
					}
				}
				else
				{
					this.itemLevel.color = GlobalUIData.Instance.levelTextColor;
					this.itemLevel.text = "ID_UIPREFAB_Maxed";
					if (this.itemMaxLevel != null)
					{
						this.itemMaxLevel.text = string.Empty;
					}
				}
			}
		}
		else if (this.itemLevelContainer != null)
		{
			this.itemLevelContainer.SetActive(false);
		}
		if (item.Model.IsMaterial)
		{
			if (this.feedPowerContainer != null && this.feedPowerLabel != null)
			{
				this.feedPowerContainer.SetActive(true);
				this.feedPowerLabel.LiteralText = item.GetSacrificeXPValue(null).ToString();
			}
		}
		else if (this.feedPowerContainer != null)
		{
			this.feedPowerContainer.SetActive(false);
		}
		if (this.tierDisplay != null)
		{
			this.tierDisplay.gameObject.SetActive(item.Model.tier > 1);
			this.tierDisplay.SetTier(item.Model.tier);
		}
		bool flag = GlobalUIData.Instance.allowSellCondition.EvaluateCondition();
		if (this.itemTags != null)
		{
			NGUITools.SetActive(this.itemTags.gameObject, true);
			if (flag)
			{
				this.itemTags.SetItem(item);
			}
		}
		if (item.ElementType != eElement.None && this.elementTypeIcon != null)
		{
			NGUITools.SetActive(this.elementBonusTitleContrainer, true);
			this.elementTypeIcon.spriteName = item.ElementType.GetSpriteName();
			this.elementTypeIcon.color = item.ElementType.GetColor();
			this.elementTypeType.text = item.ElementType.GetLocalizedLabelForElement();
			this.elementTypeType.color = this.elementTypeIcon.color;
			ElementInfoController component = this.elementTypeIcon.gameObject.GetComponent<ElementInfoController>();
			component.TooltipData = new ElementTooltipData
			{
				ElementType = item.ElementType
			};
		}
		else
		{
			NGUITools.SetActive(this.elementBonusTitleContrainer, false);
		}
		this.UpdateArmoryStatus();
		if (this.itemType != null)
		{
			this.itemType.text = "ID_UI_" + item.Model.slot.ToString();
		}
		if (this.itemController != null)
		{
			this.itemController.SetGearInstance(eGearDisplayMode.Other, item);
		}
		if (this.itemComparisonAndEquipContainer != null)
		{
			NGUITools.SetActive(this.itemComparisonAndEquipContainer, !item.isComponent());
		}
		if (this.nextUpgrade != null)
		{
			this.nextUpgrade.Gear = item;
		}
		this.UpdateStats(item, showComparison, compareTo);
		if (this.statTable != null)
		{
			this.statTable.repositionNow = true;
		}
	}

	// Token: 0x060037D3 RID: 14291 RVA: 0x0013B248 File Offset: 0x00139448
	public void UpdateStats(ItemInstance item, bool showComparison, ItemInstance compareTo)
	{
		if (showComparison && this.itemComparison != null)
		{
			this.itemComparison.SetItem(item, compareTo);
		}
		if (this.itemDescription != null)
		{
			NGUITools.SetActive(this.itemDescription.gameObject, item.isComponent() || (item.Model.showDescNotStats && !string.IsNullOrEmpty(item.Model.description)));
			if (item.isComponent())
			{
				this.itemDescription.text = item.Model.description;
			}
			else if (item.Model.showDescNotStats && !string.IsNullOrEmpty(item.Model.description))
			{
				this.itemDescription.text = item.Model.description;
			}
		}
		if (item.Model.itemType != eItemType.Material && !item.Model.showDescNotStats)
		{
			List<StatModifier> combinedModifiers = item.GetCombinedModifiers(null);
			List<StatModifier> list = new List<StatModifier>();
			for (int i = 0; i < 6; i++)
			{
				if (i < combinedModifiers.Count && !combinedModifiers[i].HideInUI)
				{
					list.Add(combinedModifiers[i]);
				}
			}
			for (int j = 0; j < 6; j++)
			{
				if (j < list.Count)
				{
					StatModifier statModifier = list[j];
					eStatCategory statCategory = GlobalBalanceData.Instance.GetStatCategory(statModifier.AffectedStat);
					float num = 1f;
					string id = "ID_TOKEN_ADD";
					if (statModifier.CombinationType == StatModifier.eCombinationType.PlusPercent || statModifier.AffectedStat.AlwaysDisplayAsPercent())
					{
						num = 100f;
						id = "ID_TOKEN_PLUSPERCENT";
					}
					float num2 = statModifier.Value * num;
					if (j < this._statDescriptions.Length)
					{
						UILabel uilabel = this._statDescriptions[j];
						if (uilabel != null)
						{
							uilabel.gameObject.SetActive(true);
							uilabel.SetFormattedText(statModifier.AffectedStat.GetName(), new object[]
							{
								statModifier.ParameterToString()
							});
							if (this.colorizeStats)
							{
								uilabel.color = GlobalUIData.Instance.StatCategoryToAlternativeColor(statCategory);
							}
						}
					}
					if (j < this._statAmounts.Length)
					{
						UILabel uilabel2 = this._statAmounts[j];
						uilabel2.gameObject.SetActive(true);
						uilabel2.SetFormattedText(id, new object[]
						{
							num2.ToString(UIUtils.CultureInfo)
						});
						if (this.colorizeStats)
						{
							uilabel2.color = GlobalUIData.Instance.StatCategoryToAlternativeColor(statCategory);
						}
					}
					if (j < this._statBackgrounds.Length)
					{
						UISprite uisprite = this._statBackgrounds[j];
						if (uisprite != null)
						{
							uisprite.gameObject.SetActive(true);
							if (this.colorizeStats)
							{
								uisprite.color = GlobalUIData.Instance.StatCategoryToPrimaryColor(statCategory);
							}
						}
					}
				}
				else
				{
					if (j < this._statDescriptions.Length && this._statDescriptions[j] != null)
					{
						this._statDescriptions[j].gameObject.SetActive(false);
					}
					if (j < this._statAmounts.Length)
					{
						this._statAmounts[j].gameObject.SetActive(false);
					}
					if (j < this._statBackgrounds.Length && this._statBackgrounds[j] != null)
					{
						this._statBackgrounds[j].gameObject.SetActive(false);
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < 6; k++)
			{
				if (k < this._statDescriptions.Length)
				{
					this._statDescriptions[k].gameObject.SetActive(false);
					this._statAmounts[k].gameObject.SetActive(false);
					this._statBackgrounds[k].gameObject.SetActive(false);
				}
			}
		}
	}

	// Token: 0x060037D4 RID: 14292 RVA: 0x0013B634 File Offset: 0x00139834
	public void PulseStats()
	{
		foreach (UILabel uilabel in this._statAmounts)
		{
			GameUtils.PulseUI(uilabel.gameObject, 0.5f);
		}
	}

	// Token: 0x060037D5 RID: 14293 RVA: 0x0013B670 File Offset: 0x00139870
	public void UpdateArmoryStatus()
	{
		if (this.armoryCheckbox != null && this._item != null)
		{
			bool flag = GlobalUIData.Instance.allowArmoryCondition.EvaluateCondition() && this._item.GearModel.sets != null && this._item.GearModel.sets.Count > 0;
			NGUITools.SetActive(this.armoryCheckbox.gameObject, flag);
			if (flag)
			{
				this.armoryCheckbox.Check(this._item.GearModel.Completed);
			}
		}
	}

	// Token: 0x060037D6 RID: 14294 RVA: 0x0013B710 File Offset: 0x00139910
	private void Awake()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			currentRecord.ArmoryRecord.onItemCompleted += this.UpdateArmoryStatus;
		}
	}

	// Token: 0x060037D7 RID: 14295 RVA: 0x0013B740 File Offset: 0x00139940
	private void OnDestroy()
	{
		CharacterRecord currentRecord = GameUtils.GetCurrentRecord();
		if (currentRecord != null)
		{
			currentRecord.ArmoryRecord.onItemCompleted -= this.UpdateArmoryStatus;
		}
	}

	// Token: 0x040040A1 RID: 16545
	private const int MaxStatsNum = 6;

	// Token: 0x040040A2 RID: 16546
	public UILabel itemName;

	// Token: 0x040040A3 RID: 16547
	public UILabel itemLevel;

	// Token: 0x040040A4 RID: 16548
	public UILabel feedPowerLabel;

	// Token: 0x040040A5 RID: 16549
	public GameObject itemLevelContainer;

	// Token: 0x040040A6 RID: 16550
	public GameObject feedPowerContainer;

	// Token: 0x040040A7 RID: 16551
	public bool useSingleLevelLabel;

	// Token: 0x040040A8 RID: 16552
	public UILabel itemType;

	// Token: 0x040040A9 RID: 16553
	public UILabel itemMaxLevel;

	// Token: 0x040040AA RID: 16554
	public UILabel itemDescription;

	// Token: 0x040040AB RID: 16555
	public UINextUpgrade nextUpgrade;

	// Token: 0x040040AC RID: 16556
	public UITable statTable;

	// Token: 0x040040AD RID: 16557
	[Tutorial("Stat", null, null, true, -1, null)]
	public UISprite[] _statBackgrounds;

	// Token: 0x040040AE RID: 16558
	public UILabel[] _statDescriptions;

	// Token: 0x040040AF RID: 16559
	public UILabel[] _statAmounts;

	// Token: 0x040040B0 RID: 16560
	public UIItemComparison itemComparison;

	// Token: 0x040040B1 RID: 16561
	public UIRarityStars rarityStars;

	// Token: 0x040040B2 RID: 16562
	public UIRarityLabel rarityLabel;

	// Token: 0x040040B3 RID: 16563
	public UITierDisplay tierDisplay;

	// Token: 0x040040B4 RID: 16564
	public UIItemTags itemTags;

	// Token: 0x040040B5 RID: 16565
	public InventoryItemController itemController;

	// Token: 0x040040B6 RID: 16566
	public GameObject itemComparisonAndEquipContainer;

	// Token: 0x040040B7 RID: 16567
	public UICheckbox armoryCheckbox;

	// Token: 0x040040B8 RID: 16568
	public bool colorizeStats;

	// Token: 0x040040B9 RID: 16569
	public bool colorizeName = true;

	// Token: 0x040040BA RID: 16570
	public GameObject elementBonusTitleContrainer;

	// Token: 0x040040BB RID: 16571
	public UISprite elementTypeIcon;

	// Token: 0x040040BC RID: 16572
	public UILabel elementTypeType;

	// Token: 0x040040BD RID: 16573
	public bool hideLevelForVanity;

	// Token: 0x040040BE RID: 16574
	private ItemInstance _item;
}
