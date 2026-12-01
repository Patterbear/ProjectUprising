using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000AAF RID: 2735
public class UISuccessDialogueReputationWidget : UISuccessDialogueCountdownWidget
{
	// Token: 0x060053F9 RID: 21497 RVA: 0x001B1518 File Offset: 0x001AF718
	public override bool ShouldDisplay()
	{
		return this._modalModel != null && this._factionReputationRedeemer != null && this._factionReputationRedeemer.GetPrizeType() == PrizeData.PrizeType.CharacterFactionRep && this._factionReputationRedeemer.GetFaction() != null;
	}

	// Token: 0x060053FA RID: 21498 RVA: 0x001B156C File Offset: 0x001AF76C
	public override void Initialize(UIModalModel model)
	{
		base.Initialize(model);
		this._modalModel = (model as IReputationModalModel);
		this._factionReputationRedeemer = ((this._modalModel != null) ? this._modalModel.FactionRepRedeemer : null);
		if (this.ShouldDisplay())
		{
			if (this.factionName != null)
			{
				this.factionName.text = this._factionReputationRedeemer.GetFaction().Value.GetName();
			}
			this.factionSymbol.SetTexture(this._factionReputationRedeemer.GetFaction().Value.GetTexturePath(), this._factionReputationRedeemer.GetFaction().Value.GetSprite());
			this.factionSymbol.tooltipString = this._factionReputationRedeemer.GetLocalizedPrizeName();
			base.Reset();
		}
	}

	// Token: 0x060053FB RID: 21499 RVA: 0x001B1644 File Offset: 0x001AF844
	protected override void InitializeValues()
	{
		if (this._factionReputationRedeemer != null)
		{
			this._factionData = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.FactionReputation;
			this._faction = this._factionReputationRedeemer.GetFaction().Value;
			this._initialGainedValue = this._factionReputationRedeemer.Quantity;
			this._initialTotalValue = this._faction.GetReputation(eFactionDataTime.Current) - this._initialGainedValue;
			this._currentRank = this._factionData.GetRank(this._initialTotalValue, this._faction.GetLeaderboardRank(eFactionDataTime.Current));
			this.factionRepGainedAmount.SetLiteralText("+" + this._factionReputationRedeemer.Quantity);
			this.rankProgressBar.color = this._faction.GetColor();
			this.totalValueLabel.color = this._faction.GetColor();
			this.UpdateUI(this._currentRank, this._initialTotalValue);
			if (this.factionRepBarTitle != null)
			{
				this.factionRepBarTitle.color = this._faction.GetColor();
			}
		}
		this.soundFX = FusionAudio.eEvent.SFX_UI_Countdown_XP;
	}

	// Token: 0x060053FC RID: 21500 RVA: 0x001B1778 File Offset: 0x001AF978
	protected override void OnUpdate()
	{
		if (!this.ShouldDisplay())
		{
			return;
		}
		FusionGlobalSettingsFactionReputationData.eRankType rank = this._factionData.GetRank(base._currentTotalValue, this._faction.GetLeaderboardRank(eFactionDataTime.Current));
		if (rank > this._currentRank)
		{
			if (this.rankUpVFXPrefab != null)
			{
				if (this._vfxGO == null)
				{
					GameObject gameObject = this.rankUpVFXPrefab.Value as GameObject;
					if (gameObject != null)
					{
						this._vfxGO = NGUITools.AddChild(this.rankUpVfxTarget.gameObject, gameObject);
						this._vfxGO.SetActive(true);
						NGUITools.SetLayer(this._vfxGO, LayerMask.NameToLayer("ParticleFX"));
					}
				}
				if (this._vfxGO != null)
				{
					ParticleSystem component = this._vfxGO.GetComponent<ParticleSystem>();
					if (component != null)
					{
						component.Play(true);
					}
				}
			}
			this._isRankUp = true;
			FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_LevelUp, true);
			this._currentRank = rank;
		}
		this.UpdateUI(this._currentRank, base._currentTotalValue);
	}

	// Token: 0x060053FD RID: 21501 RVA: 0x001B1888 File Offset: 0x001AFA88
	private void UpdateUI(FusionGlobalSettingsFactionReputationData.eRankType currentRank, int totalValue)
	{
		if (this.currentFactionRank != null)
		{
			this.currentFactionRank.SetLiteralText(this._faction.GetLocalizedRankName(currentRank));
		}
		if (currentRank <= FusionGlobalSettingsFactionReputationData.eRankType.Joined)
		{
			int nextRankThreshold = FusionGlobalSettingsFactionReputationData.eRankType.Joined.GetNextRankThreshold();
			this.rankProgressBar.fillAmount = (float)totalValue / (float)nextRankThreshold;
			this.totalValueLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				totalValue,
				nextRankThreshold
			});
		}
		else if (currentRank < FusionGlobalSettingsFactionReputationData.eRankType.Trusted)
		{
			FusionGlobalSettingsFactionReputationData.eRankType rank = currentRank - 1;
			int nextRankThreshold2 = rank.GetNextRankThreshold();
			int nextRankThreshold3 = currentRank.GetNextRankThreshold();
			this.rankProgressBar.fillAmount = ((currentRank < FusionGlobalSettingsFactionReputationData.eRankType.Trusted) ? ((float)(totalValue - nextRankThreshold2) / (float)(nextRankThreshold3 - nextRankThreshold2)) : 1f);
			this.totalValueLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				totalValue,
				nextRankThreshold3
			});
		}
		else
		{
			FusionGlobalSettingsFactionReputationData.eRankType rank2 = FusionGlobalSettingsFactionReputationData.eRankType.Accepted;
			int nextRankThreshold4 = rank2.GetNextRankThreshold();
			this.rankProgressBar.fillAmount = 1f;
			this.totalValueLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				totalValue,
				nextRankThreshold4
			});
		}
	}

	// Token: 0x060053FE RID: 21502 RVA: 0x001B19B8 File Offset: 0x001AFBB8
	protected override void PlayEndTween()
	{
		if (this._factionReputationRedeemer != null)
		{
			FusionGlobalSettingsFactionReputationData.eRankType rank = this._faction.GetRank(eFactionDataTime.Current);
			this.UpdateUI(rank, this._faction.GetReputation(eFactionDataTime.Current));
			if (this._isRankUp)
			{
				this._faction.ShowRankUpModal(rank, delegate(eModalButtons button)
				{
					base.PlayEndTween();
				});
			}
			else
			{
				base.PlayEndTween();
			}
		}
		else
		{
			base.PlayEndTween();
		}
	}

	// Token: 0x04005892 RID: 22674
	public UILabel factionName;

	// Token: 0x04005893 RID: 22675
	public FusionIcon factionSymbol;

	// Token: 0x04005894 RID: 22676
	public UILabel factionRepBarTitle;

	// Token: 0x04005895 RID: 22677
	public UILabel factionRepGainedAmount;

	// Token: 0x04005896 RID: 22678
	public UILabel currentFactionRank;

	// Token: 0x04005897 RID: 22679
	public UISprite rankProgressBar;

	// Token: 0x04005898 RID: 22680
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference rankUpVFXPrefab;

	// Token: 0x04005899 RID: 22681
	public Transform rankUpVfxTarget;

	// Token: 0x0400589A RID: 22682
	private eFaction _faction = eFaction.Neutral;

	// Token: 0x0400589B RID: 22683
	private FusionGlobalSettingsFactionReputationData _factionData;

	// Token: 0x0400589C RID: 22684
	private GameObject _vfxGO;

	// Token: 0x0400589D RID: 22685
	private IReputationModalModel _modalModel;

	// Token: 0x0400589E RID: 22686
	private RedeemerItem _factionReputationRedeemer;

	// Token: 0x0400589F RID: 22687
	private FusionGlobalSettingsFactionReputationData.eRankType _currentRank;

	// Token: 0x040058A0 RID: 22688
	private bool _isRankUp;
}
