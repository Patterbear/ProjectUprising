using System;
using EB.Sparx;

// Token: 0x02000794 RID: 1940
public class CartelInfluenceAwardedModalModel : UIModalModel
{
	// Token: 0x060038AC RID: 14508 RVA: 0x00140148 File Offset: 0x0013E348
	public CartelInfluenceAwardedModalModel(FusionStarSystem starSystem, FusionSectorBattleCartelRankReward buffs) : base("UIPrefabs/SectorMap/UI_CartelInfluenceModal_Container")
	{
		this.starSystem = starSystem;
		this.buffs = buffs;
	}

	// Token: 0x040041B6 RID: 16822
	public FusionStarSystem starSystem;

	// Token: 0x040041B7 RID: 16823
	public FusionSectorBattleCartelRankReward buffs;
}
