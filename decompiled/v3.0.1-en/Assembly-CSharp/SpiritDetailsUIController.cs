using System;
using UnityEngine;

// Token: 0x02000A82 RID: 2690
public class SpiritDetailsUIController : FusionScreenUI
{
	// Token: 0x140000E3 RID: 227
	// (add) Token: 0x060052B6 RID: 21174 RVA: 0x001AA2E4 File Offset: 0x001A84E4
	// (remove) Token: 0x060052B7 RID: 21175 RVA: 0x001AA300 File Offset: 0x001A8500
	public event Action OnContinue;

	// Token: 0x140000E4 RID: 228
	// (add) Token: 0x060052B8 RID: 21176 RVA: 0x001AA31C File Offset: 0x001A851C
	// (remove) Token: 0x060052B9 RID: 21177 RVA: 0x001AA338 File Offset: 0x001A8538
	public event Action OnPullAgain;

	// Token: 0x17000D30 RID: 3376
	// (get) Token: 0x060052BA RID: 21178 RVA: 0x001AA354 File Offset: 0x001A8554
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000D31 RID: 3377
	// (get) Token: 0x060052BB RID: 21179 RVA: 0x001AA358 File Offset: 0x001A8558
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060052BC RID: 21180 RVA: 0x001AA35C File Offset: 0x001A855C
	public void SetPullAgain(int cost, string sprite)
	{
		if (this.pullAgainCost != null)
		{
			this.pullAgainCost.SetLiteralText(cost.ToString());
		}
		if (this.pullAgainCurrency != null)
		{
			this.pullAgainCurrency.spriteName = sprite;
		}
		if (this.pullAgainButton != null)
		{
			UIFusionWidgetContainer componentInChildren = this.pullAgainButton.GetComponentInChildren<UIFusionWidgetContainer>();
			if (componentInChildren != null)
			{
				componentInChildren.Center();
			}
		}
	}

	// Token: 0x060052BD RID: 21181 RVA: 0x001AA3D8 File Offset: 0x001A85D8
	public void SetGear(GearInstance gear)
	{
		if (gear == null)
		{
			DebugSystem.LogWarning("Gear was not set on details window.");
			return;
		}
		if (this.spiritStatsContainer != null)
		{
			this.spiritStatsContainer.SetActive(false);
		}
		if (this.equipmentStatsContainer != null)
		{
			this.equipmentStatsContainer.SetActive(false);
		}
		if (this.gemStatsContainer != null)
		{
			this.gemStatsContainer.SetActive(false);
		}
		if (gear is SpiritInstance)
		{
			this.spiritStatsContainer.SetActive(true);
		}
		else if (gear is ItemInstance)
		{
			ItemInstance itemInstance = gear as ItemInstance;
			if (itemInstance.Model.IsEquipment)
			{
				this.equipmentStatsContainer.SetActive(true);
			}
			else if (itemInstance.Model.IsComponent)
			{
				this.gemStatsContainer.SetActive(true);
			}
		}
	}

	// Token: 0x060052BE RID: 21182 RVA: 0x001AA4B8 File Offset: 0x001A86B8
	public void SetSpirit(SpiritInstance spirit)
	{
		if (spirit == null)
		{
			DebugSystem.LogWarning("Spirit was not set on spirit stats window.");
			return;
		}
		SpiritInventoryComponent component = PlayerManager.LocalPlayerController().gameObject.GetComponent<SpiritInventoryComponent>();
		if (spirit.Model.evolutionResult != null)
		{
			this.evoCostLabel.LiteralText = spirit.Model.CostToEvolve().ToString();
			this.evoCostLabel.color = (((long)spirit.Model.CostToEvolve() <= CharacterManager.Instance.CurrentCharacter.SparxCharacterData.Gold) ? GlobalUIData.Instance.whiteTextColor : GlobalUIData.Instance.genericRed);
			this.evoFormulaStarter.SetModel(spirit.Model, 1);
			this.evoFormulaStarter.transform.Find("Frame_Owned").GetComponent<UISprite>().color = ((spirit.Level < spirit.Model.maxLevel) ? GlobalUIData.Instance.evoMaterialUnownedColor : GlobalUIData.Instance.evoMaterialOwnedColor);
			this.evoFormulaResult.SetModel(spirit.Model.evolutionResult, 1);
			foreach (FusionIcon fusionIcon in this.evoFormulaIngredients)
			{
				fusionIcon.gameObject.SetActive(true);
			}
			bool[] array2 = spirit.CheckEvoReadiness(component);
			for (int j = 0; j < this.evoFormulaIngredients.Length; j++)
			{
				if (spirit.Model.evolutionIngredients.Count > j)
				{
					SpiritModel spiritModel = spirit.Model.evolutionIngredients[j];
					this.evoFormulaIngredients[j].SetModel(spiritModel, 1);
					this.evoFormulaIngredients[j].transform.Find("Frame_Owned").GetComponent<UISprite>().color = ((!array2[j]) ? GlobalUIData.Instance.evoMaterialUnownedColor : GlobalUIData.Instance.evoMaterialOwnedColor);
					bool flag = !component.HasSeenSpirit(spiritModel) && !array2[j];
					this.evoFormulaIngredients[j].transform.Find("Icon_Unseen").gameObject.SetActive(flag);
					this.evoFormulaIngredients[j].gearTexture.color = ((!flag) ? Color.white : GlobalUIData.Instance.evoMaterialDarkenedColor);
				}
				else
				{
					this.evoFormulaIngredients[j].gameObject.SetActive(false);
				}
			}
		}
		else
		{
			this.evoFormula.SetActive(false);
		}
		PlayerController playerController = PlayerManager.LocalPlayerController();
		AutoAttackSetModel autoAttackSet = spirit.Model.GetAutoAttackSet(CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass);
		if (autoAttackSet != null)
		{
			this.abilityElementIcon.spriteName = autoAttackSet.element.GetSpriteName();
			this.abilityNameLabel.color = autoAttackSet.element.GetColor();
			this.abilityNameLabel.text = autoAttackSet.displayName;
			this.abilityIcon.LoadMainTexture(autoAttackSet.IconPath);
			this.abilityDescriptionLabel.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(autoAttackSet.description, true));
			this.abilityTypeLabel.text = "ID_UI_ABILITY_TYPE_Auto";
			this.abilityGestureIcon.spriteName = eSlotNumberExtensions.GetAutoAttackUISprite();
		}
		else
		{
			AbilityModel ability = spirit.Model.GetAbility(CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass);
			if (ability != null)
			{
				this.abilityElementIcon.spriteName = ability.element.GetSpriteName();
				this.abilityNameLabel.color = ability.element.GetColor();
				this.abilityNameLabel.text = ability.displayName;
				this.abilityIcon.LoadMainTexture(ability.BackgroundIconPath);
				this.abilityDescriptionLabel.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(ability.description, true));
				this.abilityTypeLabel.text = string.Format("ID_UI_ABILITY_TYPE_{0}", ability.slotNumber.ToString());
				this.abilityGestureIcon.spriteName = ability.slotNumber.GetAssociatedUISprite();
			}
			else
			{
				this.abilityDetails.SetActive(false);
				UIWidget component2 = this.abilityDetails.GetComponent<UIWidget>();
				UIWidget component3 = this.description.GetComponent<UIWidget>();
				component3.topAnchor.Set(component2.topAnchor.target, component2.topAnchor.relative, (float)component2.topAnchor.absolute);
				component3.bottomAnchor.Set(component2.bottomAnchor.target, component2.bottomAnchor.relative, (float)component2.bottomAnchor.absolute);
			}
		}
		this.abilitiesBackground.bottomAnchor.Set(this.abilityDescriptionLabel.transform, 0f, (float)((UIUtils.LineCount(this.abilityDescriptionLabel) >= 3) ? -55 : -85));
		this.descriptionLabel.text = spirit.Model.description;
	}

	// Token: 0x060052BF RID: 21183 RVA: 0x001AA9D4 File Offset: 0x001A8BD4
	public void VerticalAnchorTo(GameObject parent)
	{
		this.backgroundSprite.topAnchor.Set(parent.transform, 1f, 50f);
		this.backgroundSprite.bottomAnchor.Set(parent.transform, 0f, -50f);
		this.backgroundSprite.ResetAnchors();
		this.backgroundSprite.UpdateAnchors();
	}

	// Token: 0x060052C0 RID: 21184 RVA: 0x001AAA38 File Offset: 0x001A8C38
	public void ContinueClicked()
	{
		EventManager.instance.Raise(new ContinueBtnClickEvent());
		if (this.OnContinue != null)
		{
			this.OnContinue();
		}
	}

	// Token: 0x060052C1 RID: 21185 RVA: 0x001AAA60 File Offset: 0x001A8C60
	public void FinishClicked()
	{
		if (this.OnFinish != null)
		{
			this.OnFinish();
		}
	}

	// Token: 0x060052C2 RID: 21186 RVA: 0x001AAA78 File Offset: 0x001A8C78
	public void PullAgainClicked()
	{
		if (this.OnPullAgain != null)
		{
			this.OnPullAgain();
		}
	}

	// Token: 0x04005728 RID: 22312
	public Action OnFinish;

	// Token: 0x04005729 RID: 22313
	public UISprite backgroundSprite;

	// Token: 0x0400572A RID: 22314
	public GameObject evoFormula;

	// Token: 0x0400572B RID: 22315
	public FusionIcon evoFormulaStarter;

	// Token: 0x0400572C RID: 22316
	public FusionIcon evoFormulaResult;

	// Token: 0x0400572D RID: 22317
	public FusionIcon[] evoFormulaIngredients;

	// Token: 0x0400572E RID: 22318
	public UILabel evoCostLabel;

	// Token: 0x0400572F RID: 22319
	public UISprite abilityElementIcon;

	// Token: 0x04005730 RID: 22320
	public UILabel abilityNameLabel;

	// Token: 0x04005731 RID: 22321
	public UITextureAsync abilityIcon;

	// Token: 0x04005732 RID: 22322
	public UILabel abilityDescriptionLabel;

	// Token: 0x04005733 RID: 22323
	public UILabel abilityTypeLabel;

	// Token: 0x04005734 RID: 22324
	public UISprite abilityGestureIcon;

	// Token: 0x04005735 RID: 22325
	public UISprite abilitiesBackground;

	// Token: 0x04005736 RID: 22326
	public GameObject abilityDetails;

	// Token: 0x04005737 RID: 22327
	public GameObject description;

	// Token: 0x04005738 RID: 22328
	public UILabel descriptionLabel;

	// Token: 0x04005739 RID: 22329
	[Tutorial("Continue Button", null, null, true, -1, null)]
	public UIWidget continueButton;

	// Token: 0x0400573A RID: 22330
	public UIWidget finishButton;

	// Token: 0x0400573B RID: 22331
	public UIWidget pullAgainButton;

	// Token: 0x0400573C RID: 22332
	public UIWidget buttonsContainer;

	// Token: 0x0400573D RID: 22333
	public UILabel pullAgainCost;

	// Token: 0x0400573E RID: 22334
	public UISprite pullAgainCurrency;

	// Token: 0x0400573F RID: 22335
	public GameObject spiritStatsContainer;

	// Token: 0x04005740 RID: 22336
	public GameObject equipmentStatsContainer;

	// Token: 0x04005741 RID: 22337
	public GameObject gemStatsContainer;
}
