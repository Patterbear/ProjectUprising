using System;
using UnityEngine;

// Token: 0x02000157 RID: 343
[ExecuteInEditMode]
public class AnimatedAlpha : MonoBehaviour
{
	// Token: 0x06000C70 RID: 3184 RVA: 0x0006D8C0 File Offset: 0x0006BAC0
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.mPanel = base.GetComponent<UIPanel>();
		this.LateUpdate();
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x0006D8E0 File Offset: 0x0006BAE0
	private void LateUpdate()
	{
		if (this.mWidget != null)
		{
			this.mWidget.alpha = this.alpha;
		}
		if (this.mPanel != null)
		{
			this.mPanel.alpha = this.alpha;
		}
	}

	// Token: 0x040009DD RID: 2525
	[Range(0f, 1f)]
	public float alpha = 1f;

	// Token: 0x040009DE RID: 2526
	private UIWidget mWidget;

	// Token: 0x040009DF RID: 2527
	private UIPanel mPanel;
}
