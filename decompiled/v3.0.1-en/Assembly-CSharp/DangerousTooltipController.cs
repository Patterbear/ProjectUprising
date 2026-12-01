using System;
using EB.Sparx;

// Token: 0x02000A81 RID: 2689
public class DangerousTooltipController : TooltipController, ITooltipController<FusionMission>, ITooltipController
{
	// Token: 0x060052B4 RID: 21172 RVA: 0x001AA2A8 File Offset: 0x001A84A8
	public void SetTooltipData(FusionMission data)
	{
		this.body.SetFormattedText(this.translationId, new object[]
		{
			data.TotalKillChances
		});
	}

	// Token: 0x04005726 RID: 22310
	public UILabel body;

	// Token: 0x04005727 RID: 22311
	public string translationId;
}
