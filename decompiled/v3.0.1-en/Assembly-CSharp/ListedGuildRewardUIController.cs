using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B8 RID: 2488
public class ListedGuildRewardUIController : ListedGuildPaginatedElement
{
	// Token: 0x06004B78 RID: 19320 RVA: 0x00185140 File Offset: 0x00183340
	public override void SetData(object data)
	{
		this._data = (GuildRewardData)data;
		this.Refresh();
	}

	// Token: 0x06004B79 RID: 19321 RVA: 0x00185154 File Offset: 0x00183354
	private string GetLocalizedDescription()
	{
		int num = (this._data.BuffType != GuildRewardData.eBuffType.UltimateCharger) ? ((int)Mathf.Floor(this._data.BuffAmount * 100f)) : ((int)Mathf.Floor(this._data.BuffAmount));
		return string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_Buff_" + this._data.BuffType, true), num);
	}

	// Token: 0x06004B7A RID: 19322 RVA: 0x001851CC File Offset: 0x001833CC
	private void Refresh()
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		GuildData currentGuild = manager.CurrentGuild;
		this.descriptionLabel.LiteralText = this.GetLocalizedDescription();
		this.levelLabel.LiteralText = this._data.RankRequired.ToString();
		if (currentGuild != null && this._data.IsUnlocked)
		{
			this.statusSprite.spriteName = "Icon_CompleteLocation";
		}
		else
		{
			this.statusSprite.spriteName = "Icon_LockedLocation";
		}
		if (currentGuild != null && this._data.RankRequired == currentGuild.Rank + 1)
		{
			this.xpContainer.SetActive(true);
			string empty = string.Empty;
			float value = 1f;
			GuildUIController.GetXPSliderData(currentGuild, out value, out empty);
			this.xpSlider.value = value;
			this.xpLabel.LiteralText = empty;
		}
	}

	// Token: 0x0400505C RID: 20572
	private const string StatusLockedSprite = "Icon_LockedLocation";

	// Token: 0x0400505D RID: 20573
	private const string StatusUnlockedSprite = "Icon_CompleteLocation";

	// Token: 0x0400505E RID: 20574
	public UILabel descriptionLabel;

	// Token: 0x0400505F RID: 20575
	public UILabel levelLabel;

	// Token: 0x04005060 RID: 20576
	public UISprite statusSprite;

	// Token: 0x04005061 RID: 20577
	public GameObject xpContainer;

	// Token: 0x04005062 RID: 20578
	public UISlider xpSlider;

	// Token: 0x04005063 RID: 20579
	public UILabel xpLabel;

	// Token: 0x04005064 RID: 20580
	private GuildRewardData _data;
}
