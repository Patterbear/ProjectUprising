using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A69 RID: 2665
[Tutorial("Crew Runs", "SelectCrewRun", "EditDefault", false, -1, null)]
public class SpiritMissionListedUIComponent : SpiritMissionStatsUIComponent
{
	// Token: 0x060051DC RID: 20956 RVA: 0x001A5614 File Offset: 0x001A3814
	public override void SetMission(FusionMission mission)
	{
		base.SetMission(mission);
		this.tooltipData.TooltipData = mission;
		this.tierDisplay.SetTier(mission.Tier);
		this.progressBar.gameObject.SetActive(mission.Status == eMissionStatus.Started && this._mission.CompletedAt > EB.Time.Now);
		this.dangerousContainer.SetActive(mission.Dangerous);
		this.durationContainer.SetActive(mission.Status != eMissionStatus.Started);
		bool flag = mission.HasCosts && !mission.IsActive;
		this.costContainer.SetActive(flag);
		if (flag)
		{
			for (int i = 0; i < mission.Costs.Count; i++)
			{
				UICurrency uicurrency = (i >= this.currencyCosts.Count) ? null : this.currencyCosts[i];
				if (uicurrency != null)
				{
					uicurrency.SetRedeemer(mission.Costs[i], false);
				}
			}
		}
		if (mission.Queue.IsOpportunity())
		{
			this.frame.color = GlobalUIData.Instance.opportunityFrameColor;
		}
		this.stars.SetStars(mission.TargetRarity - 1);
		bool flag2 = mission.Faction != eFaction.Neutral;
		if (flag2)
		{
			this.factionIcon.spriteName = mission.Faction.GetSprite();
			this.factionIcon.color = mission.Faction.GetModel().color;
			this.factionLabel.text = mission.Faction.GetName();
			this.factionLabel.color = this.factionIcon.color;
		}
		this.factionContainer.SetActive(flag2);
		this.UpdateButton();
	}

	// Token: 0x060051DD RID: 20957 RVA: 0x001A57E4 File Offset: 0x001A39E4
	protected override void UpdateTime()
	{
		base.UpdateTime();
		if (this._mission.Status == eMissionStatus.Started && !this._isCompleted)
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
				this.completeContainer.SetActive(true);
				this.endsInLabel.gameObject.SetActive(false);
				this._isCompleted = true;
			}
		}
		bool flag = this._mission.Status == eMissionStatus.Added && this._mission.ExpiredAt <= EB.Time.Now;
		if (flag && !this._hasRefreshed)
		{
			this._hasRefreshed = true;
			this.missionList.RefreshMissions();
		}
		else if (flag && this._hasRefreshed && !this._hasLogged)
		{
			this._hasLogged = true;
			DebugSystem.LogError("Missions are not being refreshed from server even though they are expired!");
		}
		this.UpdateButton();
	}

	// Token: 0x060051DE RID: 20958 RVA: 0x001A5984 File Offset: 0x001A3B84
	private void UpdateButton()
	{
		if (this._mission.HasCosts && this._mission.Status == eMissionStatus.Added)
		{
			this.selectButtonLabel.LiteralText = string.Empty;
		}
		else
		{
			bool flag;
			if (this._mission.Status == eMissionStatus.Started)
			{
				TimeSpan timeSpan = new TimeSpan(0, 0, this._mission.CompletedAt - EB.Time.Now);
				flag = (timeSpan.TotalSeconds <= 0.0);
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			this.selectButtonLabel.text = ((!flag2) ? "ID_UI_SELECT" : "ID_UI_SPIRITMISSIONS_CLAIM");
		}
	}

	// Token: 0x060051DF RID: 20959 RVA: 0x001A5A2C File Offset: 0x001A3C2C
	public void OnClicked()
	{
		this.selectButton.isEnabled = false;
		if (!this._isCompleted)
		{
			this.missionList.ShowMissionDetails(this._mission);
		}
		else
		{
			this.missionList.Claim(this._mission);
		}
	}

	// Token: 0x04005652 RID: 22098
	public UISprite frame;

	// Token: 0x04005653 RID: 22099
	public UISprite factionIcon;

	// Token: 0x04005654 RID: 22100
	public UILabel factionLabel;

	// Token: 0x04005655 RID: 22101
	public UILabel remainingTimeLabel;

	// Token: 0x04005656 RID: 22102
	public UITierDisplay tierDisplay;

	// Token: 0x04005657 RID: 22103
	public UIButton selectButton;

	// Token: 0x04005658 RID: 22104
	public UILabel selectButtonLabel;

	// Token: 0x04005659 RID: 22105
	public UISlider progressBar;

	// Token: 0x0400565A RID: 22106
	public UIRarityStars stars;

	// Token: 0x0400565B RID: 22107
	public FusionMissionTooltipData tooltipData;

	// Token: 0x0400565C RID: 22108
	public UIFusionDragScrollView scrollDrag;

	// Token: 0x0400565D RID: 22109
	[Tutorial("Background", null, null, true, -1, null)]
	public GameObject background;

	// Token: 0x0400565E RID: 22110
	public GameObject factionContainer;

	// Token: 0x0400565F RID: 22111
	public GameObject dangerousContainer;

	// Token: 0x04005660 RID: 22112
	public GameObject durationContainer;

	// Token: 0x04005661 RID: 22113
	public GameObject costContainer;

	// Token: 0x04005662 RID: 22114
	public GameObject completeContainer;

	// Token: 0x04005663 RID: 22115
	[Tutorial("Select Button", null, null, true, -1, null)]
	public GameObject selectContainer;

	// Token: 0x04005664 RID: 22116
	public List<UICurrency> currencyCosts;

	// Token: 0x04005665 RID: 22117
	[HideInInspector]
	public SpiritMissionListUIController missionList;

	// Token: 0x04005666 RID: 22118
	private bool _isCompleted;

	// Token: 0x04005667 RID: 22119
	private bool _hasRefreshed;

	// Token: 0x04005668 RID: 22120
	private bool _hasLogged;
}
