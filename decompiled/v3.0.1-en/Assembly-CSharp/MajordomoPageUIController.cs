using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009BA RID: 2490
public class MajordomoPageUIController : MonoBehaviour
{
	// Token: 0x06004B7F RID: 19327 RVA: 0x001854EC File Offset: 0x001836EC
	public void Initialize(GuildManager guildManager)
	{
		this._manager = guildManager;
		this.Refresh();
	}

	// Token: 0x06004B80 RID: 19328 RVA: 0x001854FC File Offset: 0x001836FC
	public void Refresh()
	{
		if (this._manager == null)
		{
			this._manager = Hub.Instance.GetManager<GuildManager>();
		}
		this.availableObject.SetActive(false);
		this.completeObject.SetActive(false);
		this.sectorBattleObject.SetActive(false);
		GuildData.eMajordomoState majordomoState = this._manager.GetMajordomoState();
		UINewsTemplate component = this.newsObject.GetComponent<UINewsTemplate>();
		component.subjectLabel.SetLiteralText(this._manager.CurrentGuild.Name);
		component.setUILabelLine(0, this._manager.CurrentGuild.Description);
		FusionOpportunityManager manager = Hub.Instance.GetManager<FusionOpportunityManager>();
		switch (majordomoState)
		{
		case GuildData.eMajordomoState.Available:
		case GuildData.eMajordomoState.Started:
		{
			this.availableObject.SetActive(true);
			component = this.availableObject.GetComponent<UINewsTemplate>();
			int endTime = manager.CartelOpportunityExpiresAt();
			component.SetTimeRemaining(endTime, "ID_UI_ENDSIN");
			break;
		}
		case GuildData.eMajordomoState.Complete:
			this.completeObject.SetActive(true);
			component = this.completeObject.GetComponent<UINewsTemplate>();
			component.subjectLabel.text = "ID_UI_CARTELOPPORTUNITY";
			component.setUILabelLine(1, GlobalStringData.GetLocalizedString("ID_UI_CARTELOPPORTUNITY_COMPLETE", true));
			component.SetTimeRemaining(manager.NextDay, "ID_UI_REFRESHES");
			break;
		case GuildData.eMajordomoState.SectorBattle:
		{
			this.sectorBattleObject.SetActive(true);
			component = this.sectorBattleObject.GetComponent<UINewsTemplate>();
			component.subjectLabel.text = "ID_UI_CARTELOPPORTUNITY";
			component.setUILabelLine(1, GlobalStringData.GetLocalizedString("ID_UI_CARTELOPPORTUNITY_DURINGSECTORBATTLE", true));
			FusionSectorBattleInstance ongoingBattle = SectorMapHelper.GetOngoingBattle();
			if (ongoingBattle != null && ongoingBattle.Status == eFusionSectorBattleInstanceStatus.Live)
			{
				component.SetTimeRemaining(ongoingBattle.EndsAt, "ID_UI_SECTORBATTLE_ACTIVEUNTIL");
			}
			else
			{
				component.SetTimeRemainingToString(GlobalStringData.GetLocalizedString("ID_UI_SECTORBATTLE_ACTIVE", true));
			}
			break;
		}
		}
		this.grid.Reposition();
	}

	// Token: 0x04005075 RID: 20597
	public GameObject newsObject;

	// Token: 0x04005076 RID: 20598
	public GameObject availableObject;

	// Token: 0x04005077 RID: 20599
	public GameObject completeObject;

	// Token: 0x04005078 RID: 20600
	public GameObject sectorBattleObject;

	// Token: 0x04005079 RID: 20601
	public UIGrid grid;

	// Token: 0x0400507A RID: 20602
	private GuildManager _manager;
}
