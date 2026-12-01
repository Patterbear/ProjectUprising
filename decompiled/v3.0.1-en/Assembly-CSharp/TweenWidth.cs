using System;
using UnityEngine;

// Token: 0x02000164 RID: 356
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Tween/Tween Width")]
public class TweenWidth : UITweener
{
	// Token: 0x1700018F RID: 399
	// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0006EC94 File Offset: 0x0006CE94
	public UIWidget cachedWidget
	{
		get
		{
			if (this.mWidget == null)
			{
				this.mWidget = base.GetComponent<UIWidget>();
			}
			return this.mWidget;
		}
	}

	// Token: 0x17000190 RID: 400
	// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x0006ECBC File Offset: 0x0006CEBC
	// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x0006ECC4 File Offset: 0x0006CEC4
	[Obsolete("Use 'value' instead")]
	public int width
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x17000191 RID: 401
	// (get) Token: 0x06000CEA RID: 3306 RVA: 0x0006ECD0 File Offset: 0x0006CED0
	// (set) Token: 0x06000CEB RID: 3307 RVA: 0x0006ECE0 File Offset: 0x0006CEE0
	public int value
	{
		get
		{
			return this.cachedWidget.width;
		}
		set
		{
			this.cachedWidget.width = value;
		}
	}

	// Token: 0x06000CEC RID: 3308 RVA: 0x0006ECF0 File Offset: 0x0006CEF0
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.RoundToInt((float)this.from * (1f - factor) + (float)this.to * factor);
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x06000CED RID: 3309 RVA: 0x0006ED74 File Offset: 0x0006CF74
	public static TweenWidth Begin(UIWidget widget, float duration, int width)
	{
		TweenWidth tweenWidth = UITweener.Begin<TweenWidth>(widget.gameObject, duration);
		tweenWidth.from = widget.width;
		tweenWidth.to = width;
		if (duration <= 0f)
		{
			tweenWidth.Sample(1f, true);
			tweenWidth.enabled = false;
		}
		return tweenWidth;
	}

	// Token: 0x06000CEE RID: 3310 RVA: 0x0006EDC0 File Offset: 0x0006CFC0
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CEF RID: 3311 RVA: 0x0006EDD0 File Offset: 0x0006CFD0
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000CF0 RID: 3312 RVA: 0x0006EDE0 File Offset: 0x0006CFE0
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x0006EDF0 File Offset: 0x0006CFF0
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000A19 RID: 2585
	public int from = 100;

	// Token: 0x04000A1A RID: 2586
	public int to = 100;

	// Token: 0x04000A1B RID: 2587
	public bool updateTable;

	// Token: 0x04000A1C RID: 2588
	private UIWidget mWidget;

	// Token: 0x04000A1D RID: 2589
	private UITable mTable;
}
