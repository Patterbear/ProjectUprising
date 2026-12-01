using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000A20 RID: 2592
public class UIModalSpiritMissionSetResultsModel : UIModalModel
{
	// Token: 0x06004EF5 RID: 20213 RVA: 0x00196374 File Offset: 0x00194574
	public UIModalSpiritMissionSetResultsModel()
	{
		this.visualStyle = eModalVisualStyle.SpiritMissionSetResults;
	}

	// Token: 0x04005355 RID: 21333
	public List<FusionMission> missions;

	// Token: 0x04005356 RID: 21334
	public Action onComplete;

	// Token: 0x04005357 RID: 21335
	public eMissionSet missionSet;
}
