using System;
using EB.Sparx;

// Token: 0x02000790 RID: 1936
public class BattleNoneStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x1700078F RID: 1935
	// (get) Token: 0x06003899 RID: 14489 RVA: 0x0013FDD8 File Offset: 0x0013DFD8
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.None;
		}
	}

	// Token: 0x0600389A RID: 14490 RVA: 0x0013FDDC File Offset: 0x0013DFDC
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		this.statusController.ShowPreBattleInfo();
	}
}
