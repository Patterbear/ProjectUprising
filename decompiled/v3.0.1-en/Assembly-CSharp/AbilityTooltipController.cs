using System;

// Token: 0x02000740 RID: 1856
public class AbilityTooltipController : TooltipController, ITooltipController<AbilityModel>, ITooltipController
{
	// Token: 0x0600365C RID: 13916 RVA: 0x001320D4 File Offset: 0x001302D4
	public void SetTooltipData(AbilityModel ability)
	{
		this.abilityName.text = ability.displayName;
		this.rankNumberLabel.LiteralText = ability.rank.ToString();
		this.rankLongLabel.SetFormattedText("ID_UI_RANK:", new object[]
		{
			ability.rank
		});
		this.abilityIcon.LoadMainTexture(ability.BackgroundIconPath);
		PlayerController playerController = PlayerManager.LocalPlayerController();
		this.descriptionLabel.LiteralText = playerController.Stats.GetTaggedDescription(GlobalStringData.GetLocalizedString(ability.description, true));
		this.gestureLabel.text = string.Format("ID_UI_ABILITY_TYPE_{0}", ability.slotNumber.ToString());
		this.gestureIcon.spriteName = ability.slotNumber.GetAssociatedUISprite();
	}

	// Token: 0x04003EEB RID: 16107
	public UILabel abilityName;

	// Token: 0x04003EEC RID: 16108
	public UILabel rankLongLabel;

	// Token: 0x04003EED RID: 16109
	public UILabel rankNumberLabel;

	// Token: 0x04003EEE RID: 16110
	public UITextureAsync abilityIcon;

	// Token: 0x04003EEF RID: 16111
	public UILabel descriptionLabel;

	// Token: 0x04003EF0 RID: 16112
	public UILabel gestureLabel;

	// Token: 0x04003EF1 RID: 16113
	public UISprite gestureIcon;
}
