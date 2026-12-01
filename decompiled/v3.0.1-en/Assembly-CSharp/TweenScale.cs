using System;
using UnityEngine;

// Token: 0x02000161 RID: 353
[AddComponentMenu("NGUI/Tween/Tween Scale")]
public class TweenScale : UITweener
{
	// Token: 0x17000189 RID: 393
	// (get) Token: 0x06000CCD RID: 3277 RVA: 0x0006E764 File Offset: 0x0006C964
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x1700018A RID: 394
	// (get) Token: 0x06000CCE RID: 3278 RVA: 0x0006E78C File Offset: 0x0006C98C
	// (set) Token: 0x06000CCF RID: 3279 RVA: 0x0006E79C File Offset: 0x0006C99C
	public Vector3 value
	{
		get
		{
			return this.cachedTransform.localScale;
		}
		set
		{
			this.cachedTransform.localScale = value;
		}
	}

	// Token: 0x1700018B RID: 395
	// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x0006E7AC File Offset: 0x0006C9AC
	// (set) Token: 0x06000CD1 RID: 3281 RVA: 0x0006E7B4 File Offset: 0x0006C9B4
	[Obsolete("Use 'value' instead")]
	public Vector3 scale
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

	// Token: 0x06000CD2 RID: 3282 RVA: 0x0006E7C0 File Offset: 0x0006C9C0
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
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

	// Token: 0x06000CD3 RID: 3283 RVA: 0x0006E848 File Offset: 0x0006CA48
	public static TweenScale Begin(GameObject go, float duration, Vector3 scale)
	{
		TweenScale tweenScale = UITweener.Begin<TweenScale>(go, duration);
		tweenScale.from = tweenScale.value;
		tweenScale.to = scale;
		if (duration <= 0f)
		{
			tweenScale.Sample(1f, true);
			tweenScale.enabled = false;
		}
		return tweenScale;
	}

	// Token: 0x06000CD4 RID: 3284 RVA: 0x0006E890 File Offset: 0x0006CA90
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CD5 RID: 3285 RVA: 0x0006E8A0 File Offset: 0x0006CAA0
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000CD6 RID: 3286 RVA: 0x0006E8B0 File Offset: 0x0006CAB0
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000CD7 RID: 3287 RVA: 0x0006E8C0 File Offset: 0x0006CAC0
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000A0A RID: 2570
	public Vector3 from = Vector3.one;

	// Token: 0x04000A0B RID: 2571
	public Vector3 to = Vector3.one;

	// Token: 0x04000A0C RID: 2572
	public bool updateTable;

	// Token: 0x04000A0D RID: 2573
	private Transform mTrans;

	// Token: 0x04000A0E RID: 2574
	private UITable mTable;
}
