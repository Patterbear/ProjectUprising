using System;
using UnityEngine;

// Token: 0x02000AF2 RID: 2802
[ExecuteInEditMode]
public class UIFusionWidgetContainer : UIWidgetContainer
{
	// Token: 0x060055AD RID: 21933 RVA: 0x001B9B90 File Offset: 0x001B7D90
	private void Update()
	{
		if (this.center)
		{
			this.Center();
			this.center = false;
		}
	}

	// Token: 0x060055AE RID: 21934 RVA: 0x001B9BAC File Offset: 0x001B7DAC
	public void Start()
	{
		if (this.centerOnStart)
		{
			this.center = true;
		}
	}

	// Token: 0x060055AF RID: 21935 RVA: 0x001B9BC0 File Offset: 0x001B7DC0
	public void Center()
	{
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform);
		base.transform.localPosition = new Vector3(-bounds.center.x, -bounds.center.y, base.transform.position.z);
		if (this.onCenter != null)
		{
			this.onCenter();
		}
	}

	// Token: 0x04005A9C RID: 23196
	public bool center;

	// Token: 0x04005A9D RID: 23197
	public bool centerOnStart;

	// Token: 0x04005A9E RID: 23198
	public Action onCenter;
}
