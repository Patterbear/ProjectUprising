using System;
using UnityEngine;

// Token: 0x0200015C RID: 348
[AddComponentMenu("NGUI/Tween/Tween Field of View")]
[RequireComponent(typeof(Camera))]
public class TweenFOV : UITweener
{
	// Token: 0x1700017A RID: 378
	// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0006DFF8 File Offset: 0x0006C1F8
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.GetComponent<Camera>();
			}
			return this.mCam;
		}
	}

	// Token: 0x1700017B RID: 379
	// (get) Token: 0x06000C92 RID: 3218 RVA: 0x0006E020 File Offset: 0x0006C220
	// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0006E028 File Offset: 0x0006C228
	[Obsolete("Use 'value' instead")]
	public float fov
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

	// Token: 0x1700017C RID: 380
	// (get) Token: 0x06000C94 RID: 3220 RVA: 0x0006E034 File Offset: 0x0006C234
	// (set) Token: 0x06000C95 RID: 3221 RVA: 0x0006E044 File Offset: 0x0006C244
	public float value
	{
		get
		{
			return this.cachedCamera.fieldOfView;
		}
		set
		{
			this.cachedCamera.fieldOfView = value;
		}
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x0006E054 File Offset: 0x0006C254
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x0006E074 File Offset: 0x0006C274
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration);
		tweenFOV.from = tweenFOV.value;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0006E0BC File Offset: 0x0006C2BC
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0006E0CC File Offset: 0x0006C2CC
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0006E0DC File Offset: 0x0006C2DC
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0006E0EC File Offset: 0x0006C2EC
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040009F7 RID: 2551
	public float from = 45f;

	// Token: 0x040009F8 RID: 2552
	public float to = 45f;

	// Token: 0x040009F9 RID: 2553
	private Camera mCam;
}
