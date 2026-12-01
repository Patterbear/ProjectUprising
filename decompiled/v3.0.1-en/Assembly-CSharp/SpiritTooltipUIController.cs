using System;
using UnityEngine;

// Token: 0x02000A80 RID: 2688
public class SpiritTooltipUIController : TooltipController, ITooltipController<SpiritInstance>, ITooltipController
{
	// Token: 0x060052B0 RID: 21168 RVA: 0x001A9D24 File Offset: 0x001A7F24
	public void SetTooltipData(SpiritInstance spirit)
	{
		Color typeColor = spirit.Model.GetTypeColor();
		this.spiritTypeIcon.spriteName = spirit.Model.GetTypeIcon();
		this.spiritTypeIcon.color = typeColor;
		this.spiritIcon.LoadMainTexture(spirit.Model.TexturePath);
		this.spiritGestureTypeIcon.color = typeColor;
		this.spiritNameLabel.text = spirit.Model.displayName;
		this.spiritNameLabel.color = spirit.Model.GetTypeColor();
		if (spirit.Level >= spirit.Model.maxLevel)
		{
			this.levelLabel.text = "ID_UI_MAX";
		}
		else
		{
			this.levelLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				spirit.Level,
				spirit.Model.maxLevel
			});
		}
		this.typeLabel.text = SpiritModel.GetSpiritTypeString(spirit.Model.spiritType);
		this.typeIcon.spriteName = spirit.Model.GetTypeIcon();
		this.typeIcon.color = typeColor;
		this.elementLabel.text = spirit.Model.element.GetLocalizedLabelForElement();
		this.elementLabel.color = typeColor;
		this.elementIcon.spriteName = spirit.Model.element.GetSpriteName();
		this.spiritCostLabel.LiteralText = spirit.Model.cost.ToString();
		this.feedValueLabel.LiteralText = spirit.GetSacrificeXPValue(null).ToString();
		this.statsView.SetSpirit(spirit);
		int maxEvoRarity = spirit.Model.MaxEvoRarity;
		int num = maxEvoRarity - spirit.Model.rarity;
		for (int i = 0; i < this.rarityStars.Length; i++)
		{
			this.rarityStars[i].SetActive(i < maxEvoRarity);
			this.rarityStars[i].GetComponent<UISprite>().color = ((i >= num) ? GlobalUIData.Instance.rarityStarOn : GlobalUIData.Instance.rarityStarOff);
		}
		if (spirit.Model.spiritType == SpiritModel.eType.EnhanceMaterial || spirit.Model.spiritType == SpiritModel.eType.EvoMaterial)
		{
			this.equippableSpiritDisplay.SetActive(false);
			this.nonequippableSpiritDisplay.SetActive(true);
			this.nonequippableMessageLabel.text = ((spirit.Model.spiritType != SpiritModel.eType.EnhanceMaterial) ? "ID_UI_SPIRITTOOLTIP_EVO" : "ID_UI_SPIRITTOOLTIP_POW");
			this.spiritGestureTypeIcon.gameObject.SetActive(false);
			this.spiritTypeIcon.gameObject.SetActive(false);
			this.spiritTypeLabel.gameObject.SetActive(true);
			this.spiritTypeLabel.text = ((spirit.Model.spiritType != SpiritModel.eType.EnhanceMaterial) ? "ID_EVO" : "ID_POW");
			this.spiritCostLabel.gameObject.SetActive(false);
			this.spiritCostTitleLabel.gameObject.SetActive(false);
			if (spirit.Model.spiritType == SpiritModel.eType.EvoMaterial)
			{
				this.feedValueLabel.gameObject.SetActive(false);
				this.feedValueTitleLabel.gameObject.SetActive(false);
			}
			this.backgroundSprite.bottomAnchor.Set(this.nonequippableMessageLabel.transform, 0f, -30f);
		}
		else if (spirit.Model.equippableInAutoAttack)
		{
			this.SetAutoAttack(spirit.Model.GetAutoAttackSet(CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass));
		}
		else
		{
			this.SetAbility(spirit.Model.GetAbility(CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass));
		}
	}

	// Token: 0x060052B1 RID: 21169 RVA: 0x001AA0E8 File Offset: 0x001A82E8
	public void SetAbility(AbilityModel ability)
	{
		if (ability == null)
		{
			this.slotLabel.LiteralText = string.Empty;
			this.abilityName.LiteralText = string.Empty;
			this.abilityDescription.LiteralText = string.Empty;
			this.slotIcon.gameObject.SetActive(false);
			this.abilityIconContainer.SetActive(false);
			return;
		}
		this.slotLabel.text = string.Format("ID_UI_ABILITY_TYPE_{0}", ability.slotNumber.ToString());
		this.slotIcon.spriteName = ability.slotNumber.GetAssociatedUISprite();
		this.spiritGestureTypeIcon.spriteName = ability.slotNumber.GetAssociatedUISprite();
		this.abilityIcon.LoadMainTexture(ability.BackgroundIconPath);
		this.abilityName.text = ability.displayName;
		this.abilityName.color = ability.element.GetColor();
		PlayerController playerController = PlayerManager.LocalPlayerController();
		this.abilityDescription.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(ability.description, true));
	}

	// Token: 0x060052B2 RID: 21170 RVA: 0x001AA200 File Offset: 0x001A8400
	public void SetAutoAttack(AutoAttackSetModel autoAttack)
	{
		this.slotLabel.text = "ID_UI_ABILITY_TYPE_Auto";
		this.slotIcon.spriteName = eSlotNumberExtensions.GetAutoAttackUISprite();
		this.spiritGestureTypeIcon.spriteName = eSlotNumberExtensions.GetAutoAttackUISprite();
		this.abilityIcon.LoadMainTexture(autoAttack.IconPath);
		this.abilityName.text = autoAttack.displayName;
		this.abilityName.color = autoAttack.element.GetColor();
		PlayerController playerController = PlayerManager.LocalPlayerController();
		this.abilityDescription.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(autoAttack.description, true));
	}

	// Token: 0x0400570B RID: 22283
	public UISprite backgroundSprite;

	// Token: 0x0400570C RID: 22284
	public UISprite spiritTypeIcon;

	// Token: 0x0400570D RID: 22285
	public UITextureAsync spiritIcon;

	// Token: 0x0400570E RID: 22286
	public UISprite spiritGestureTypeIcon;

	// Token: 0x0400570F RID: 22287
	public UILabel spiritTypeLabel;

	// Token: 0x04005710 RID: 22288
	public UILabel spiritNameLabel;

	// Token: 0x04005711 RID: 22289
	public UILabel levelLabel;

	// Token: 0x04005712 RID: 22290
	public UILabel typeLabel;

	// Token: 0x04005713 RID: 22291
	public UISprite typeIcon;

	// Token: 0x04005714 RID: 22292
	public UILabel elementLabel;

	// Token: 0x04005715 RID: 22293
	public UISprite elementIcon;

	// Token: 0x04005716 RID: 22294
	public UILabel spiritCostTitleLabel;

	// Token: 0x04005717 RID: 22295
	public UILabel spiritCostLabel;

	// Token: 0x04005718 RID: 22296
	public UILabel feedValueTitleLabel;

	// Token: 0x04005719 RID: 22297
	public UILabel feedValueLabel;

	// Token: 0x0400571A RID: 22298
	public GameObject equippableSpiritDisplay;

	// Token: 0x0400571B RID: 22299
	public SpiritStatsUIView statsView;

	// Token: 0x0400571C RID: 22300
	public UISprite powerIcon;

	// Token: 0x0400571D RID: 22301
	public GameObject nonequippableSpiritDisplay;

	// Token: 0x0400571E RID: 22302
	public UILabel nonequippableMessageLabel;

	// Token: 0x0400571F RID: 22303
	public GameObject[] rarityStars;

	// Token: 0x04005720 RID: 22304
	public UILabel slotLabel;

	// Token: 0x04005721 RID: 22305
	public UISprite slotIcon;

	// Token: 0x04005722 RID: 22306
	public UILabel abilityName;

	// Token: 0x04005723 RID: 22307
	public UILabel abilityDescription;

	// Token: 0x04005724 RID: 22308
	public GameObject abilityIconContainer;

	// Token: 0x04005725 RID: 22309
	public UITextureAsync abilityIcon;
}
