using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A86 RID: 2694
public class SpiritStatsUIController : FusionScreenUI, ITooltipController<SpiritInstance>, ITooltipController
{
	// Token: 0x17000D35 RID: 3381
	// (get) Token: 0x060052EC RID: 21228 RVA: 0x001ABB9C File Offset: 0x001A9D9C
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D36 RID: 3382
	// (get) Token: 0x060052ED RID: 21229 RVA: 0x001ABBA0 File Offset: 0x001A9DA0
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060052EE RID: 21230 RVA: 0x001ABBA4 File Offset: 0x001A9DA4
	private void Awake()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (playerController != null)
		{
			this._spiritInventoryComponent = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
		}
		base.GetComponent<UIPanel>().alpha = 0f;
	}

	// Token: 0x060052EF RID: 21231 RVA: 0x001ABBE4 File Offset: 0x001A9DE4
	public void SetTooltipData(SpiritInstance spirit)
	{
		if (spirit == null)
		{
			DebugSystem.LogWarning("Spirit was not set on spirit stats window.");
			return;
		}
		this.elementSprite.spriteName = spirit.Model.GetSpiritElementIcon();
		this.spiritTypeSprite.spriteName = spirit.Model.GetTypeIcon();
		this.spiritTypeSprite.color = spirit.Model.GetAlternativeTypeColor();
		eElement? spiritWeakElement = spirit.Model.GetSpiritWeakElement();
		this.strongAgainstSprite.spriteName = ((spiritWeakElement != null) ? spiritWeakElement.Value.GetSpriteName() : string.Empty);
		this.strongAgainstLabel.text = ((spiritWeakElement != null) ? spiritWeakElement.Value.GetLocalizedLabelForElement() : string.Empty);
		this.spiritNameLabel.text = spirit.Model.displayName;
		this.spiritNameLabel.color = spirit.Model.element.GetColor();
		this.xpAmountLabel.LiteralText = spirit.GetXPString();
		this.spiritCostLabel.LiteralText = spirit.Model.cost.ToString();
		if (spirit.Level >= spirit.Model.maxLevel)
		{
			this.spiritLevelLabel.text = "ID_UI_MAX";
		}
		else
		{
			this.spiritLevelLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				spirit.Level,
				spirit.Model.maxLevel
			});
		}
		this.xpBarSlider.value = spirit.GetNormalizedXP();
		this.SetStatLabel(this.elementalPowerLabel, 0f);
		this.SetStatLabel(this.protectionLabel, 0f);
		this.SetStatLabel(this.recoveryLabel, 0f);
		this.SetStatLabel(this.healingLabel, 0f);
		List<StatModifier> modifiers = spirit.GetModifiers();
		foreach (StatModifier statModifier in modifiers)
		{
			if (statModifier.AffectedStat == eStatType.ProtectionRating)
			{
				this.SetStatLabel(this.protectionLabel, statModifier.Value);
			}
			else if (statModifier.AffectedStat == eStatType.RecoveryRating)
			{
				this.SetStatLabel(this.recoveryLabel, statModifier.Value);
			}
		}
		this.sellPriceLabel.LiteralText = spirit.SellValue.ToString();
		this.feedValueLabel.LiteralText = spirit.GetSacrificeXPValue(null).ToString();
		if (this.descriptionLabel != null)
		{
			this.descriptionLabel.text = spirit.Model.description;
		}
		for (int i = 0; i < this.rarityStars.Length; i++)
		{
			this.rarityStars[i].SetActive(i < spirit.Model.rarity);
		}
		this.SetSpiritEvo(spirit);
		this.SetAbilities(spirit);
		base.StartCoroutine(this.ShowNextFrame());
	}

	// Token: 0x060052F0 RID: 21232 RVA: 0x001ABF0C File Offset: 0x001AA10C
	public void SetStatLabel(UILabel statLabel, float statValue)
	{
		statLabel.SetFormattedText("ID_TOKEN_ADD", new object[]
		{
			statValue
		});
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x001ABF28 File Offset: 0x001AA128
	public void SetSpiritEvo(SpiritInstance spirit)
	{
		if (this._spiritInventoryComponent == null)
		{
			return;
		}
		if (spirit.Model.evolutionResult != null)
		{
			this.evoContainer.SetActive(true);
			List<SpiritInstance> spiritsForEvolution = this._spiritInventoryComponent.GetSpiritsForEvolution(spirit);
			foreach (FusionIcon fusionIcon in this.evoMaterials)
			{
				fusionIcon.gameObject.SetActive(true);
			}
			bool[] array2 = spirit.CheckEvoReadiness(this._spiritInventoryComponent);
			SpiritItemTooltipController spiritItemTooltipController;
			SpiritInstance spirit2;
			for (int j = 0; j < this.evoMaterials.Length; j++)
			{
				if (spirit.Model.evolutionIngredients.Count > j)
				{
					SpiritModel spiritModel = spirit.Model.evolutionIngredients[j];
					spiritItemTooltipController = this.evoMaterials[j].gameObject.AddComponent<SpiritItemTooltipController>();
					spirit2 = new SpiritInstance(spiritModel);
					spiritItemTooltipController.SetSpirit(spirit2);
					this.evoMaterials[j].SetModel(spiritModel, 1);
					foreach (SpiritInstance spiritInstance in spiritsForEvolution)
					{
						if (spiritInstance.Model.Equals(spiritModel))
						{
							this.evoMaterials[j].SetModel(null, 1);
							spiritItemTooltipController.SetSpirit(spiritInstance);
							spiritsForEvolution.Remove(spiritInstance);
							break;
						}
					}
					if (!this._spiritInventoryComponent.HasSeenSpirit(spiritModel))
					{
						this.evoMaterials[j].transform.Find("Icon_Unseen").gameObject.SetActive(true);
						this.evoMaterials[j].gearTexture.color = GlobalUIData.Instance.evoMaterialDarkenedColor;
					}
					if (array2[j])
					{
						this.evoMaterials[j].transform.Find("Frame_Owned").GetComponent<UISprite>().color = GlobalUIData.Instance.evoMaterialOwnedColor;
					}
					else
					{
						this.evoMaterials[j].transform.Find("Frame_Owned").GetComponent<UISprite>().color = GlobalUIData.Instance.evoMaterialUnownedColor;
					}
				}
				else
				{
					this.evoMaterials[j].gameObject.SetActive(false);
				}
			}
			this.evoSpiritIcon.LoadMainTexture(spirit.Model.TexturePath);
			this.evoResultIcon.SetModel(spirit.Model.evolutionResult, 1);
			if (!this._spiritInventoryComponent.HasSeenSpirit(spirit.Model.evolutionResult))
			{
				this.evoResultIcon.transform.Find("Icon_Unseen").gameObject.SetActive(true);
				this.evoResultIcon.gearTexture.color = GlobalUIData.Instance.evoMaterialDarkenedColor;
			}
			spiritItemTooltipController = this.evoResultIcon.gameObject.AddComponent<SpiritItemTooltipController>();
			spirit2 = new SpiritInstance(spirit.Model.evolutionResult);
			spiritItemTooltipController.SetSpirit(spirit2);
			this.evoCostLabel.LiteralText = spirit.CostToEvolve().ToString();
			this.evoTable.Reposition();
			this.evoNoneObject.SetActive(false);
		}
		else
		{
			this.evoContainer.SetActive(false);
			this.evoNoneObject.SetActive(true);
		}
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x001AC290 File Offset: 0x001AA490
	public void SetAbilities(SpiritInstance spirit)
	{
		if (this._spiritInventoryComponent == null)
		{
			return;
		}
		if (this.abilities == null || this.abilities.Length == 0)
		{
			return;
		}
		int i = 0;
		if (null != spirit.Model.GetAutoAttackSet(this._spiritInventoryComponent.Class))
		{
			this.abilities[i++].SetAutoAttack(spirit.Model.GetAutoAttackSet(this._spiritInventoryComponent.Class));
		}
		foreach (object obj in Enum.GetValues(typeof(eSlotNumber)))
		{
			eSlotNumber eSlotNumber = (eSlotNumber)((int)obj);
			if (eSlotNumber != eSlotNumber.None)
			{
				if (spirit.Model.GetAbility(this._spiritInventoryComponent.Class, eSlotNumber))
				{
					this.abilities[i++].SetAbility(spirit.Model.GetAbility(this._spiritInventoryComponent.Class, eSlotNumber));
				}
			}
		}
		while (i < this.abilities.Length)
		{
			this.abilities[i].ShowIcon();
			i++;
		}
	}

	// Token: 0x060052F3 RID: 21235 RVA: 0x001AC3F0 File Offset: 0x001AA5F0
	public void SetTooltipPosition(GameObject tapPosition)
	{
		Camera mainCamera = UICamera.mainCamera;
		Vector2 vector = mainCamera.WorldToScreenPoint(tapPosition.transform.position);
		UIAnchor uianchor = base.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = mainCamera;
		Vector3 localPosition = this.backgroundWidget.transform.localPosition;
		if (vector.x > (float)mainCamera.pixelWidth / 2f)
		{
			uianchor.side = UIAnchor.Side.Left;
			base.GetComponent<UIWidget>().pivot = UIWidget.Pivot.Left;
			localPosition.x = Mathf.Abs(this.backgroundWidget.transform.localPosition.x);
		}
		else
		{
			uianchor.side = UIAnchor.Side.Right;
			base.GetComponent<UIWidget>().pivot = UIWidget.Pivot.Right;
			localPosition.x = -1f * Mathf.Abs(this.backgroundWidget.transform.localPosition.x);
		}
		this.backgroundWidget.transform.localPosition = localPosition;
	}

	// Token: 0x060052F4 RID: 21236 RVA: 0x001AC4E4 File Offset: 0x001AA6E4
	public IEnumerator ShowNextFrame()
	{
		yield return null;
		base.GetComponent<UIPanel>().alpha = 1f;
		yield break;
	}

	// Token: 0x04005780 RID: 22400
	public UISprite elementSprite;

	// Token: 0x04005781 RID: 22401
	public UISprite spiritTypeSprite;

	// Token: 0x04005782 RID: 22402
	public UILabel spiritTypeLabel;

	// Token: 0x04005783 RID: 22403
	public UISprite strongAgainstSprite;

	// Token: 0x04005784 RID: 22404
	public UILabel strongAgainstLabel;

	// Token: 0x04005785 RID: 22405
	public UILabel spiritNameLabel;

	// Token: 0x04005786 RID: 22406
	public UILabel spiritCostLabel;

	// Token: 0x04005787 RID: 22407
	public UILabel spiritLevelLabel;

	// Token: 0x04005788 RID: 22408
	public UILabel xpAmountLabel;

	// Token: 0x04005789 RID: 22409
	public UISlider xpBarSlider;

	// Token: 0x0400578A RID: 22410
	public UISprite elementalPowerIcon;

	// Token: 0x0400578B RID: 22411
	public UILabel elementalPowerTitleLabel;

	// Token: 0x0400578C RID: 22412
	public UILabel elementalPowerLabel;

	// Token: 0x0400578D RID: 22413
	public UILabel protectionLabel;

	// Token: 0x0400578E RID: 22414
	public UILabel recoveryLabel;

	// Token: 0x0400578F RID: 22415
	public UILabel healingLabel;

	// Token: 0x04005790 RID: 22416
	public UILabel sellPriceLabel;

	// Token: 0x04005791 RID: 22417
	public UILabel feedValueLabel;

	// Token: 0x04005792 RID: 22418
	public UILabel abilitySetNameLabel;

	// Token: 0x04005793 RID: 22419
	public UILabel descriptionLabel;

	// Token: 0x04005794 RID: 22420
	public GameObject[] rarityStars;

	// Token: 0x04005795 RID: 22421
	public UITextureAsync evoSpiritIcon;

	// Token: 0x04005796 RID: 22422
	public FusionIcon[] evoMaterials;

	// Token: 0x04005797 RID: 22423
	public FusionIcon evoResultIcon;

	// Token: 0x04005798 RID: 22424
	public UILabel evoCostLabel;

	// Token: 0x04005799 RID: 22425
	public UITable evoTable;

	// Token: 0x0400579A RID: 22426
	public GameObject evoContainer;

	// Token: 0x0400579B RID: 22427
	public GameObject evoNoneObject;

	// Token: 0x0400579C RID: 22428
	public AbilityItemController[] abilities;

	// Token: 0x0400579D RID: 22429
	public UIWidget backgroundWidget;

	// Token: 0x0400579E RID: 22430
	private SpiritInventoryComponent _spiritInventoryComponent;
}
