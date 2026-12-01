using System;
using UnityEngine;

// Token: 0x02000160 RID: 352
[AddComponentMenu("NGUI/Tween/Tween Rotation")]
public class TweenRotation : UITweener
{
	// Token: 0x17000186 RID: 390
	// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0006E5AC File Offset: 0x0006C7AC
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

	// Token: 0x17000187 RID: 391
	// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0006E5D4 File Offset: 0x0006C7D4
	// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x0006E5DC File Offset: 0x0006C7DC
	[Obsolete("Use 'value' instead")]
	public Quaternion rotation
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

	// Token: 0x17000188 RID: 392
	// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0006E5E8 File Offset: 0x0006C7E8
	// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0006E5F8 File Offset: 0x0006C7F8
	public Quaternion value
	{
		get
		{
			return this.cachedTransform.localRotation;
		}
		set
		{
			this.cachedTransform.localRotation = value;
		}
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0006E608 File Offset: 0x0006C808
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Quaternion.Euler(new Vector3(Mathf.Lerp(this.from.x, this.to.x, factor), Mathf.Lerp(this.from.y, this.to.y, factor), Mathf.Lerp(this.from.z, this.to.z, factor)));
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0006E67C File Offset: 0x0006C87C
	public static TweenRotation Begin(GameObject go, float duration, Quaternion rot)
	{
		TweenRotation tweenRotation = UITweener.Begin<TweenRotation>(go, duration);
		tweenRotation.from = tweenRotation.value.eulerAngles;
		tweenRotation.to = rot.eulerAngles;
		if (duration <= 0f)
		{
			tweenRotation.Sample(1f, true);
			tweenRotation.enabled = false;
		}
		return tweenRotation;
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0006E6D4 File Offset: 0x0006C8D4
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value.eulerAngles;
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x0006E6F8 File Offset: 0x0006C8F8
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value.eulerAngles;
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0006E71C File Offset: 0x0006C91C
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = Quaternion.Euler(this.from);
	}

	// Token: 0x06000CCB RID: 3275 RVA: 0x0006E730 File Offset: 0x0006C930
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = Quaternion.Euler(this.to);
	}

	// Token: 0x04000A07 RID: 2567
	public Vector3 from;

	// Token: 0x04000A08 RID: 2568
	public Vector3 to;

	// Token: 0x04000A09 RID: 2569
	private Transform mTrans;
}
