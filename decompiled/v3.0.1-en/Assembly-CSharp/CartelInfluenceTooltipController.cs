using System;
using EB.Sparx;

// Token: 0x02000799 RID: 1945
public class CartelInfluenceTooltipController : TooltipController, ITooltipController<FusionSectorBattleCartelRankReward>, ITooltipController
{
	// Token: 0x060038B5 RID: 14517 RVA: 0x0014041C File Offset: 0x0013E61C
	public void SetTooltipData(FusionSectorBattleCartelRankReward buffs)
	{
		this.buffsComponent.SetBuffs(buffs);
		this.container.ForceRefreshBounds();
	}

	// Token: 0x040041C5 RID: 16837
	public CartelInfluenceBuffsUIComponent buffsComponent;

	// Token: 0x040041C6 RID: 16838
	public UIRectContainer container;
}
