using System;
using UnityEngine;

// Token: 0x02000AA9 RID: 2729
public class StringTooltipController : TooltipController, ITooltipController<string>, ITooltipController
{
	// Token: 0x060053C3 RID: 21443 RVA: 0x001B04F8 File Offset: 0x001AE6F8
	public override void SetTooltipPosition(GameObject go)
	{
		this._panelOffsetX = NGUIMath.CalculateAbsoluteWidgetBounds(base.transform).size.x * 0.5f + 0.15f;
		base.SetTooltipPosition(go);
	}

	// Token: 0x060053C4 RID: 21444 RVA: 0x001B053C File Offset: 0x001AE73C
	public void SetTooltipData(string value)
	{
		this.textLabel.LiteralText = value;
	}

	// Token: 0x04005865 RID: 22629
	public UILabel textLabel;
}
