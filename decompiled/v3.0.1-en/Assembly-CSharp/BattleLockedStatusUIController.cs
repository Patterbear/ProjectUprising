using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200078F RID: 1935
public class BattleLockedStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x1700078E RID: 1934
	// (get) Token: 0x06003896 RID: 14486 RVA: 0x0013FD74 File Offset: 0x0013DF74
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.Locked;
		}
	}

	// Token: 0x06003897 RID: 14487 RVA: 0x0013FD78 File Offset: 0x0013DF78
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		this.levelLabel.SetFormattedText("ID_UI_MILESTONE_LEVEL", new object[]
		{
			Mathf.RoundToInt(GlobalUIData.Instance.sectorBattlesAvailable.comparison.value)
		});
		this.statusController.HidePreBattleInfo();
	}

	// Token: 0x0400419C RID: 16796
	public UILabel levelLabel;
}
