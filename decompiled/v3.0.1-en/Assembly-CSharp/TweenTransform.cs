using System;
using UnityEngine;

// Token: 0x02000162 RID: 354
[AddComponentMenu("NGUI/Tween/Tween Transform")]
public class TweenTransform : UITweener
{
	// Token: 0x06000CD9 RID: 3289 RVA: 0x0006E8D8 File Offset: 0x0006CAD8
	protected override void OnUpdate(float factor, bool isFinished)
	{
		if (this.to != null)
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
				this.mPos = this.mTrans.position;
				this.mRot = this.mTrans.rotation;
				this.mScale = this.mTrans.localScale;
			}
			if (this.from != null)
			{
				this.mTrans.position = this.from.position * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.from.localScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.from.rotation, this.to.rotation, factor);
			}
			else
			{
				this.mTrans.position = this.mPos * (1f - factor) + this.to.position * factor;
				this.mTrans.localScale = this.mScale * (1f - factor) + this.to.localScale * factor;
				this.mTrans.rotation = Quaternion.Slerp(this.mRot, this.to.rotation, factor);
			}
			if (this.parentWhenFinished && isFinished)
			{
				this.mTrans.parent = this.to;
			}
		}
	}

	// Token: 0x06000CDA RID: 3290 RVA: 0x0006EAA0 File Offset: 0x0006CCA0
	public static TweenTransform Begin(GameObject go, float duration, Transform to)
	{
		return TweenTransform.Begin(go, duration, null, to);
	}

	// Token: 0x06000CDB RID: 3291 RVA: 0x0006EAAC File Offset: 0x0006CCAC
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to)
	{
		TweenTransform tweenTransform = UITweener.Begin<TweenTransform>(go, duration);
		tweenTransform.from = from;
		tweenTransform.to = to;
		if (duration <= 0f)
		{
			tweenTransform.Sample(1f, true);
			tweenTransform.enabled = false;
		}
		return tweenTransform;
	}

	// Token: 0x04000A0F RID: 2575
	public Transform from;

	// Token: 0x04000A10 RID: 2576
	public Transform to;

	// Token: 0x04000A11 RID: 2577
	public bool parentWhenFinished;

	// Token: 0x04000A12 RID: 2578
	private Transform mTrans;

	// Token: 0x04000A13 RID: 2579
	private Vector3 mPos;

	// Token: 0x04000A14 RID: 2580
	private Quaternion mRot;

	// Token: 0x04000A15 RID: 2581
	private Vector3 mScale;
}
