using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x020007A7 RID: 1959
public class SectorBattleRewardDetailsUIController : FusionScreenUI
{
	// Token: 0x060038EB RID: 14571 RVA: 0x00140F9C File Offset: 0x0013F19C
	public void Initialize(FusionSectorBattleInstance battle, eFusionSectorBattleRank rank)
	{
		this._battle = battle;
		this.currentRank.LiteralText = rank.GetLocalizedName();
		this.currentBattleResult.LiteralText = this._battle.GetBattleResult(false).GetLocalizedName();
		eFusionSectorBattleRank[] array = (eFusionSectorBattleRank[])Enum.GetValues(typeof(eFusionSectorBattleRank));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != eFusionSectorBattleRank.Unranked)
			{
				this._rankDisplays.Add(array[i], GameUtils.LoadChild(this.grid.gameObject, "UIPrefabs/SectorMap/UI_ListedBattleReward_Container").GetComponent<TieredBattleRewardsUIController>());
			}
		}
		this.SetSelectedResult(battle.GetBattleResult(false));
	}

	// Token: 0x060038EC RID: 14572 RVA: 0x0014104C File Offset: 0x0013F24C
	public void OnRightArrow()
	{
		if (this._selectedResult == EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory)
		{
			this.SetSelectedResult(EB.Sparx.eFusionSectorBattleInstanceResult.Defeat);
		}
		else
		{
			this.SetSelectedResult(this._selectedResult + 1);
		}
	}

	// Token: 0x060038ED RID: 14573 RVA: 0x00141080 File Offset: 0x0013F280
	public void OnLeftArrow()
	{
		if (this._selectedResult == EB.Sparx.eFusionSectorBattleInstanceResult.Defeat)
		{
			this.SetSelectedResult(EB.Sparx.eFusionSectorBattleInstanceResult.OverwhelmingVictory);
		}
		else
		{
			this.SetSelectedResult(this._selectedResult - 1);
		}
	}

	// Token: 0x060038EE RID: 14574 RVA: 0x001410A8 File Offset: 0x0013F2A8
	public void SetSelectedResult(EB.Sparx.eFusionSectorBattleInstanceResult result)
	{
		this._selectedResult = result;
		this.selectedBattleResult.LiteralText = this._selectedResult.GetLocalizedName();
		if (result == EB.Sparx.eFusionSectorBattleInstanceResult.Defeat)
		{
			this.selectedBattleResult.color = GlobalUIData.Instance.defeatColor;
		}
		else
		{
			this.selectedBattleResult.color = GlobalUIData.Instance.victoryColor;
		}
		foreach (eFusionSectorBattleRank eFusionSectorBattleRank in this._rankDisplays.Keys)
		{
			this._rankDisplays[eFusionSectorBattleRank].Initialize(this._battle, new EB.Sparx.eFusionSectorBattleInstanceResult?(this._selectedResult), new eFusionSectorBattleRank?(eFusionSectorBattleRank));
		}
		this.grid.Reposition();
	}

	// Token: 0x04004202 RID: 16898
	public UILabel currentRank;

	// Token: 0x04004203 RID: 16899
	public UILabel currentBattleResult;

	// Token: 0x04004204 RID: 16900
	public UILabel selectedBattleResult;

	// Token: 0x04004205 RID: 16901
	public UIGrid grid;

	// Token: 0x04004206 RID: 16902
	private FusionSectorBattleInstance _battle;

	// Token: 0x04004207 RID: 16903
	private Dictionary<eFusionSectorBattleRank, TieredBattleRewardsUIController> _rankDisplays = new Dictionary<eFusionSectorBattleRank, TieredBattleRewardsUIController>();

	// Token: 0x04004208 RID: 16904
	private EB.Sparx.eFusionSectorBattleInstanceResult _selectedResult;
}
