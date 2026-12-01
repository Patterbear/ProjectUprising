using System;
using UnityEngine;

// Token: 0x02000AF0 RID: 2800
[ExecuteInEditMode]
public class UIFusionScaledWidgetContainer : UIWidgetContainer
{
	// Token: 0x060055A9 RID: 21929 RVA: 0x001B979C File Offset: 0x001B799C
	private void Update()
	{
		if (this.reposition)
		{
			this.Reposition();
			this.reposition = false;
		}
	}

	// Token: 0x060055AA RID: 21930 RVA: 0x001B97B8 File Offset: 0x001B79B8
	public void Start()
	{
		if (this.repositionOnStart)
		{
			this.reposition = true;
		}
	}

	// Token: 0x060055AB RID: 21931 RVA: 0x001B97CC File Offset: 0x001B79CC
	public void Reposition()
	{
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(base.transform);
		if (this.anchor != null)
		{
			Bounds bounds2 = NGUIMath.CalculateRelativeWidgetBounds(base.transform, this.anchor);
			float num = 1f;
			if (this.scaleSetting != UIFusionScaledWidgetContainer.ScaleSetting.None)
			{
				float num2 = bounds2.size.x / bounds.size.x;
				float num3 = bounds2.size.y / bounds.size.y;
				if (this.scaleSetting == UIFusionScaledWidgetContainer.ScaleSetting.Expand)
				{
					num = Mathf.Max(Mathf.Min(num2, num3), 1f);
				}
				else if (this.scaleSetting == UIFusionScaledWidgetContainer.ScaleSetting.Shrink)
				{
					num = Mathf.Min(new float[]
					{
						num2,
						num3,
						1f
					});
				}
				if (num != 1f)
				{
					Vector3 center = new Vector3(bounds.center.x * num, bounds.center.y * num, bounds.center.z);
					Vector3 size = new Vector3(bounds.size.x * num, bounds.size.y * num, bounds.size.z);
					bounds = new Bounds(center, size);
				}
			}
			Vector3 zero = Vector3.zero;
			switch (this.pivot)
			{
			case UIWidget.Pivot.TopLeft:
			case UIWidget.Pivot.Top:
			case UIWidget.Pivot.TopRight:
				zero.y = bounds2.max.y - bounds.max.y;
				break;
			case UIWidget.Pivot.Left:
			case UIWidget.Pivot.Center:
			case UIWidget.Pivot.Right:
				zero.y = bounds2.center.y - bounds.center.y;
				break;
			case UIWidget.Pivot.BottomLeft:
			case UIWidget.Pivot.Bottom:
			case UIWidget.Pivot.BottomRight:
				zero.y = bounds2.min.y - bounds.min.y;
				break;
			}
			switch (this.pivot)
			{
			case UIWidget.Pivot.TopLeft:
			case UIWidget.Pivot.Left:
			case UIWidget.Pivot.BottomLeft:
				zero.x = bounds2.min.x - bounds.min.x;
				break;
			case UIWidget.Pivot.Top:
			case UIWidget.Pivot.Center:
			case UIWidget.Pivot.Bottom:
				zero.x = bounds2.center.x - bounds.center.x;
				break;
			case UIWidget.Pivot.TopRight:
			case UIWidget.Pivot.Right:
			case UIWidget.Pivot.BottomRight:
				zero.x = bounds2.max.x - bounds.max.x;
				break;
			}
			base.transform.localPosition += new Vector3(base.transform.localScale.x * zero.x, base.transform.localScale.y * zero.y, 0f);
			if (num != 1f)
			{
				base.transform.localScale = new Vector3(base.transform.localScale.x * num, base.transform.localScale.y * num, base.transform.localScale.z);
			}
		}
		if (this.onReposition != null)
		{
			this.onReposition();
		}
	}

	// Token: 0x04005A92 RID: 23186
	public UIWidget.Pivot pivot = UIWidget.Pivot.Center;

	// Token: 0x04005A93 RID: 23187
	public Transform anchor;

	// Token: 0x04005A94 RID: 23188
	public bool repositionOnStart;

	// Token: 0x04005A95 RID: 23189
	public Action onReposition;

	// Token: 0x04005A96 RID: 23190
	public bool reposition;

	// Token: 0x04005A97 RID: 23191
	public UIFusionScaledWidgetContainer.ScaleSetting scaleSetting;

	// Token: 0x02000AF1 RID: 2801
	public enum ScaleSetting
	{
		// Token: 0x04005A99 RID: 23193
		None,
		// Token: 0x04005A9A RID: 23194
		Shrink,
		// Token: 0x04005A9B RID: 23195
		Expand
	}
}
