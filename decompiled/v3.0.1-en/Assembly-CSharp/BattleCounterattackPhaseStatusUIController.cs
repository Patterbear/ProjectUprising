using System;
using EB.Sparx;

// Token: 0x0200078D RID: 1933
public class BattleCounterattackPhaseStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x1700078C RID: 1932
	// (get) Token: 0x06003885 RID: 14469 RVA: 0x0013F8AC File Offset: 0x0013DAAC
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.Counterattack;
		}
	}

	// Token: 0x06003886 RID: 14470 RVA: 0x0013F8B0 File Offset: 0x0013DAB0
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		this.systemName.LiteralText = system.DisplayName;
		this.counterattackDescription.SetFormattedText("ID_UI_SECTORBATTLE_COUNTERATTACK_DESCRIPTION", new object[]
		{
			system.DisplayName.ToUpper()
		});
		this.statusController.ShowPreBattleInfo();
	}

	// Token: 0x06003887 RID: 14471 RVA: 0x0013F908 File Offset: 0x0013DB08
	public void GoToSystem()
	{
		SectorMapBaseUIController<FusionStarSystem>.ShowSystemMap(this._system, false);
	}

	// Token: 0x04004188 RID: 16776
	public UILabel systemName;

	// Token: 0x04004189 RID: 16777
	public UILabel counterattackDescription;
}
