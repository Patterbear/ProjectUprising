using System;
using UnityEngine;

// Token: 0x0200015D RID: 349
[AddComponentMenu("NGUI/Tween/Tween Height")]
[RequireComponent(typeof(UIWidget))]
public class TweenHeight : UITweener
{
	// Token: 0x1700017D RID: 381
	// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0006E114 File Offset: 0x0006C314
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

	// Token: 0x1700017E RID: 382
	// (get) Token: 0x06000C9E RID: 3230 RVA: 0x0006E13C File Offset: 0x0006C33C
	// (set) Token: 0x06000C9F RID: 3231 RVA: 0x0006E144 File Offset: 0x0006C344
	[Obsolete("Use 'value' instead")]
	public int height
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

	// Token: 0x1700017F RID: 383
	// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0006E150 File Offset: 0x0006C350
	// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0006E160 File Offset: 0x0006C360
	public int value
	{
		get
		{
			return this.cachedWidget.height;
		}
		set
		{
			this.cachedWidget.height = value;
		}
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x0006E170 File Offset: 0x0006C370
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

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0006E1F4 File Offset: 0x0006C3F4
	public static TweenHeight Begin(UIWidget widget, float duration, int height)
	{
		TweenHeight tweenHeight = UITweener.Begin<TweenHeight>(widget.gameObject, duration);
		tweenHeight.from = widget.height;
		tweenHeight.to = height;
		if (duration <= 0f)
		{
			tweenHeight.Sample(1f, true);
			tweenHeight.enabled = false;
		}
		return tweenHeight;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0006E240 File Offset: 0x0006C440
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0006E250 File Offset: 0x0006C450
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x0006E260 File Offset: 0x0006C460
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0006E270 File Offset: 0x0006C470
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040009FA RID: 2554
	public int from = 100;

	// Token: 0x040009FB RID: 2555
	public int to = 100;

	// Token: 0x040009FC RID: 2556
	public bool updateTable;

	// Token: 0x040009FD RID: 2557
	private UIWidget mWidget;

	// Token: 0x040009FE RID: 2558
	private UITable mTable;
}
