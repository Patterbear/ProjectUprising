using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000987 RID: 2439
public class TabbedFactionUIController : FusionScreenUI
{
	// Token: 0x060049A1 RID: 18849 RVA: 0x0017D2D4 File Offset: 0x0017B4D4
	protected void Awake()
	{
		for (int i = 0; i < this.tabbedFactionSymbols.Length; i++)
		{
			eFaction eFaction = (eFaction)i;
			this._tabbedFactions.Add(eFaction);
			if (eFaction.GetRank(eFactionDataTime.Current) != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered)
			{
				this.tabbedFactionSymbols[i].SetSprite(eFaction.GetSprite(), null);
				this.SetTint(this.tabbedFactionSymbols[i], (i != (int)this._currentFaction) ? this.factionUnselectedTint : this.factionSelectedTint);
			}
			else
			{
				this.tabbedFactionSymbols[i].SetTint(this.factionUnselectedTint);
				this.tabbedFactionSymbols[i].GetComponent<UIButton>().isEnabled = false;
			}
		}
	}

	// Token: 0x060049A2 RID: 18850 RVA: 0x0017D380 File Offset: 0x0017B580
	protected void Start()
	{
		if (this._currentFaction == eFaction.Neutral)
		{
			this.SetCurrentFaction(eFaction.Syndicate);
		}
	}

	// Token: 0x060049A3 RID: 18851 RVA: 0x0017D398 File Offset: 0x0017B598
	public void SetCurrentFactionFromButton(GameObject button)
	{
		this.SetCurrentFaction(this._tabbedFactions[Array.FindIndex<FusionIcon>(this.tabbedFactionSymbols, (FusionIcon match) => match.gameObject == button)]);
	}

	// Token: 0x060049A4 RID: 18852 RVA: 0x0017D3DC File Offset: 0x0017B5DC
	public virtual bool SetCurrentFaction(eFaction faction)
	{
		if (faction == this._currentFaction)
		{
			return false;
		}
		if (this._currentFaction > eFaction.Neutral)
		{
			eFaction lastFaction = this._currentFaction;
			base.PushStackAction(delegate
			{
				this.SetCurrentFaction(lastFaction);
			});
			this.SetTint(this.tabbedFactionSymbols[(int)this._currentFaction], this.factionUnselectedTint);
		}
		this._currentFaction = faction;
		FusionGlobalSettingsFactionReputationData.eRankType rank = faction.GetRank(eFactionDataTime.Current);
		FactionReputationPanelUI factionReputationPanelUI = (rank != FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered) ? ((rank >= FusionGlobalSettingsFactionReputationData.eRankType.Trusted) ? this.trustedFactionPanel : this.untrustedFactionPanel) : this.undiscoveredFactionPanel;
		this.SetTint(this.tabbedFactionSymbols[(int)faction], this.factionSelectedTint);
		NGUITools.SetActive(this.undiscoveredFactionPanel.gameObject, rank == FusionGlobalSettingsFactionReputationData.eRankType.Undiscovered);
		NGUITools.SetActive(this.untrustedFactionPanel.gameObject, rank >= FusionGlobalSettingsFactionReputationData.eRankType.Joined && rank < FusionGlobalSettingsFactionReputationData.eRankType.Trusted);
		NGUITools.SetActive(this.trustedFactionPanel.gameObject, rank >= FusionGlobalSettingsFactionReputationData.eRankType.Trusted);
		factionReputationPanelUI.SetFaction(this._currentFaction);
		return true;
	}

	// Token: 0x060049A5 RID: 18853 RVA: 0x0017D4EC File Offset: 0x0017B6EC
	protected void SetTint(FusionIcon button, Color color)
	{
		button.SetTint(color);
		button.GetComponent<UIButton>().defaultColor = color;
		button.GetComponent<UIButton>().hover = color;
		button.GetComponent<UISprite>().color = color;
	}

	// Token: 0x04004F03 RID: 20227
	public FactionReputationPanelUI trustedFactionPanel;

	// Token: 0x04004F04 RID: 20228
	public FactionReputationPanelUI untrustedFactionPanel;

	// Token: 0x04004F05 RID: 20229
	public FactionReputationPanelUI undiscoveredFactionPanel;

	// Token: 0x04004F06 RID: 20230
	public FusionIcon[] tabbedFactionSymbols = new FusionIcon[5];

	// Token: 0x04004F07 RID: 20231
	public Color factionSelectedTint;

	// Token: 0x04004F08 RID: 20232
	public Color factionUnselectedTint;

	// Token: 0x04004F09 RID: 20233
	protected List<eFaction> _tabbedFactions = new List<eFaction>();

	// Token: 0x04004F0A RID: 20234
	private eFaction _currentFaction = eFaction.Neutral;
}
