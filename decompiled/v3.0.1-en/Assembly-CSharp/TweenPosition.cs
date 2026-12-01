using System;
using UnityEngine;

// Token: 0x0200015F RID: 351
[AddComponentMenu("NGUI/Tween/Tween Position")]
public class TweenPosition : UITweener
{
	// Token: 0x17000183 RID: 387
	// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0006E38C File Offset: 0x0006C58C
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

	// Token: 0x17000184 RID: 388
	// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0006E3B4 File Offset: 0x0006C5B4
	// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x0006E3BC File Offset: 0x0006C5BC
	[Obsolete("Use 'value' instead")]
	public Vector3 position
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

	// Token: 0x17000185 RID: 389
	// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0006E3C8 File Offset: 0x0006C5C8
	// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0006E3FC File Offset: 0x0006C5FC
	public Vector3 value
	{
		get
		{
			return (!this.worldSpace) ? this.cachedTransform.localPosition : this.cachedTransform.position;
		}
		set
		{
			if (this.mRect == null || !this.mRect.isAnchored || this.worldSpace)
			{
				if (this.worldSpace)
				{
					this.cachedTransform.position = value;
				}
				else
				{
					this.cachedTransform.localPosition = value;
				}
			}
			else
			{
				value -= this.cachedTransform.localPosition;
				NGUIMath.MoveRect(this.mRect, value.x, value.y);
			}
		}
	}

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0006E490 File Offset: 0x0006C690
	private void Awake()
	{
		this.mRect = base.GetComponent<UIRect>();
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0006E4A0 File Offset: 0x0006C6A0
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0006E4CC File Offset: 0x0006C6CC
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x0006E514 File Offset: 0x0006C714
	public static TweenPosition Begin(GameObject go, float duration, Vector3 pos, bool worldSpace)
	{
		TweenPosition tweenPosition = UITweener.Begin<TweenPosition>(go, duration);
		tweenPosition.worldSpace = worldSpace;
		tweenPosition.from = tweenPosition.value;
		tweenPosition.to = pos;
		if (duration <= 0f)
		{
			tweenPosition.Sample(1f, true);
			tweenPosition.enabled = false;
		}
		return tweenPosition;
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x0006E564 File Offset: 0x0006C764
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x0006E574 File Offset: 0x0006C774
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x0006E584 File Offset: 0x0006C784
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0006E594 File Offset: 0x0006C794
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000A02 RID: 2562
	public Vector3 from;

	// Token: 0x04000A03 RID: 2563
	public Vector3 to;

	// Token: 0x04000A04 RID: 2564
	[HideInInspector]
	public bool worldSpace;

	// Token: 0x04000A05 RID: 2565
	private Transform mTrans;

	// Token: 0x04000A06 RID: 2566
	private UIRect mRect;
}
