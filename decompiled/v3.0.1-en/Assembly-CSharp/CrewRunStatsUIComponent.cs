using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200074B RID: 1867
public class CrewRunStatsUIComponent : SpiritMissionStatsUIComponent
{
	// Token: 0x060036A3 RID: 13987 RVA: 0x00133770 File Offset: 0x00131970
	public override void SetMission(FusionMission mission)
	{
		base.SetMission(mission);
		bool flag = mission.Faction != eFaction.Neutral;
		this.factionContainer.SetActive(flag);
		if (flag)
		{
			this.factionIcon.spriteName = mission.Faction.GetSprite();
			this.factionIcon.color = mission.Faction.GetColor();
			this.factionName.text = mission.Faction.GetName();
		}
		this.rewardsBackground.rightAnchor.relative = ((!flag) ? 1f : 0.5f);
		this.rewardsBackground.rightAnchor.absolute = ((!flag) ? -20 : 0);
		this.tierDisplay.SetTier(mission.Tier);
		this.runTypeLabel.text = mission.Type.GetMissionTypeLabel();
		if (mission.Queue.IsOpportunity())
		{
			this.runFrame.color = GlobalUIData.Instance.opportunityFrameColor;
		}
		this.stars.SetStars(mission.TargetRarity - 1);
		this.timeContainer.SetActive(mission.Status == eMissionStatus.Added);
		this.progressBar.gameObject.SetActive(mission.Status == eMissionStatus.Started);
	}

	// Token: 0x060036A4 RID: 13988 RVA: 0x001338B4 File Offset: 0x00131AB4
	public void ToggleDescription()
	{
		this._isExpanded = !this._isExpanded;
		this.expandedDescription.SetActive(this._isExpanded);
		this.collapsedDescription.SetActive(!this._isExpanded);
		this.detailsContainer.SetActive(!this._isExpanded);
		if (this._isExpanded)
		{
			this.expandedDescriptionLabel.LiteralText = this._mission.Description;
		}
	}

	// Token: 0x060036A5 RID: 13989 RVA: 0x0013392C File Offset: 0x00131B2C
	protected override void UpdateTime()
	{
		if (this._isCompleted)
		{
			return;
		}
		if (this._mission.Status == eMissionStatus.Started)
		{
			TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.CompletedAt - EB.Time.Now);
			if (timeSpan.TotalSeconds > 0.0)
			{
				this.remainingTimeLabel.SetFormattedText("ID_UI_SPIRITMISSIONS_TIME", new object[]
				{
					((int)timeSpan.TotalHours).ToString("00"),
					timeSpan.Minutes.ToString("00"),
					timeSpan.Seconds.ToString("00")
				});
				this.progressBar.value = 1f - (float)timeSpan.TotalSeconds / (float)this._mission.Duration;
			}
			else
			{
				this.progressBar.gameObject.SetActive(false);
				this.timeContainer.SetActive(false);
				this.completeContainer.SetActive(true);
				this._isCompleted = true;
			}
		}
		else
		{
			base.UpdateTime();
		}
	}

	// Token: 0x04003F34 RID: 16180
	public UILabel expandedDescriptionLabel;

	// Token: 0x04003F35 RID: 16181
	public UILabel factionName;

	// Token: 0x04003F36 RID: 16182
	public UILabel remainingTimeLabel;

	// Token: 0x04003F37 RID: 16183
	public UILabel runTypeLabel;

	// Token: 0x04003F38 RID: 16184
	public UISprite factionIcon;

	// Token: 0x04003F39 RID: 16185
	public UISprite rewardsBackground;

	// Token: 0x04003F3A RID: 16186
	public UISprite runFrame;

	// Token: 0x04003F3B RID: 16187
	public UISlider progressBar;

	// Token: 0x04003F3C RID: 16188
	public GameObject completeContainer;

	// Token: 0x04003F3D RID: 16189
	public GameObject factionContainer;

	// Token: 0x04003F3E RID: 16190
	public GameObject expandedDescription;

	// Token: 0x04003F3F RID: 16191
	public GameObject collapsedDescription;

	// Token: 0x04003F40 RID: 16192
	public GameObject detailsContainer;

	// Token: 0x04003F41 RID: 16193
	public GameObject timeContainer;

	// Token: 0x04003F42 RID: 16194
	public UIRarityStars stars;

	// Token: 0x04003F43 RID: 16195
	public UITierDisplay tierDisplay;

	// Token: 0x04003F44 RID: 16196
	private bool _isExpanded;

	// Token: 0x04003F45 RID: 16197
	private bool _isCompleted;
}
