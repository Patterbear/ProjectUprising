using System;
using EB.Sparx;

// Token: 0x0200079A RID: 1946
public class CartelInfluenceTooltipHandler : TooltipHandler, ITooltippable<FusionSectorBattleCartelRankReward>, ITooltippable
{
	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x060038B7 RID: 14519 RVA: 0x00140448 File Offset: 0x0013E648
	public FusionSectorBattleCartelRankReward TooltipData
	{
		get
		{
			if (this.IsNoInfluence)
			{
				return null;
			}
			return this._buffs;
		}
	}

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x060038B8 RID: 14520 RVA: 0x00140460 File Offset: 0x0013E660
	private bool IsNoInfluence
	{
		get
		{
			return this._buffs != null && this._buffs.InfluenceLevel == eFusionSectorBattleCartelInfluenceLevel.NoInfluence;
		}
	}

	// Token: 0x060038B9 RID: 14521 RVA: 0x00140480 File Offset: 0x0013E680
	public void Awake()
	{
		this._tooltipType = TooltipHandler.eTooltipType.CartelInfluenceBuffs;
	}

	// Token: 0x060038BA RID: 14522 RVA: 0x0014048C File Offset: 0x0013E68C
	public void SetSystem(FusionStarSystem system)
	{
		this.SetBuffs(SectorMapHelper.GetCartelInfluenceInSystem(system));
	}

	// Token: 0x060038BB RID: 14523 RVA: 0x0014049C File Offset: 0x0013E69C
	public void SetBuffs(FusionSectorBattleCartelRankReward buffs)
	{
		if (buffs == null)
		{
			buffs = FusionSectorBattleCartelRankReward.NoInfluence;
		}
		this._buffs = buffs;
		if (this.hideIfNoInfluence && this.IsNoInfluence)
		{
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.SetActive(true);
		if (this.influenceRatingLabel != null)
		{
			this.influenceRatingLabel.text = buffs.InfluenceRatingName;
		}
		if (this.influenceIcon != null)
		{
			this.influenceIcon.LoadMainTexture(buffs.InfluenceLevel.GetIcon());
		}
	}

	// Token: 0x060038BC RID: 14524 RVA: 0x00140538 File Offset: 0x0013E738
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x040041C7 RID: 16839
	public UILabel influenceRatingLabel;

	// Token: 0x040041C8 RID: 16840
	public UITextureAsync influenceIcon;

	// Token: 0x040041C9 RID: 16841
	public bool hideIfNoInfluence = true;

	// Token: 0x040041CA RID: 16842
	private FusionSectorBattleCartelRankReward _buffs;
}
