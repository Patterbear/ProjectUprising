using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000791 RID: 1937
public class BattlePreparationPhaseStatusUIController : BattleStatusVariationUIController
{
	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x0600389C RID: 14492 RVA: 0x0013FDFC File Offset: 0x0013DFFC
	public override eBattleStatusType Status
	{
		get
		{
			return eBattleStatusType.CountdownToStart;
		}
	}

	// Token: 0x0600389D RID: 14493 RVA: 0x0013FE00 File Offset: 0x0013E000
	public override void SetSystem(MapElementBase currentMapElement, FusionStarSystem system)
	{
		base.SetSystem(currentMapElement, system);
		this.systemName.LiteralText = system.DisplayName;
		this.preparationDescription.SetFormattedText("ID_UI_SECTORBATTLE_PREPARING", new object[]
		{
			system.DisplayName.ToUpper()
		});
		FusionSectorBattleInstance fusionSectorBattleInstance = system.SectorBattleInstances.Find((FusionSectorBattleInstance match) => match.Status == eFusionSectorBattleInstanceStatus.Preparation);
		this.timeBeforeBattleStart.SetExpiration("ID_UI_STARTSIN", fusionSectorBattleInstance.LivedAt, "ID_UI_STARTING");
		if (fusionSectorBattleInstance.Type == eFusionSectorBattleInstanceType.Resistance)
		{
			this.label.color = this.labelResistanceColor;
			this.timeBeforeBattleStart.label.color = this.labelResistanceColor;
			this.bar.color = this.barResistanceColor;
		}
		else
		{
			this.label.color = this.labelImperialColor;
			this.timeBeforeBattleStart.label.color = this.labelImperialColor;
			this.bar.color = this.barImperialColor;
		}
		this.statusController.ShowPreBattleInfo();
	}

	// Token: 0x0400419D RID: 16797
	public UILabel systemName;

	// Token: 0x0400419E RID: 16798
	public UILabel preparationDescription;

	// Token: 0x0400419F RID: 16799
	public UICountdown timeBeforeBattleStart;

	// Token: 0x040041A0 RID: 16800
	public UILabel label;

	// Token: 0x040041A1 RID: 16801
	public UISprite bar;

	// Token: 0x040041A2 RID: 16802
	public Color labelImperialColor;

	// Token: 0x040041A3 RID: 16803
	public Color barImperialColor;

	// Token: 0x040041A4 RID: 16804
	public Color labelResistanceColor;

	// Token: 0x040041A5 RID: 16805
	public Color barResistanceColor;
}
