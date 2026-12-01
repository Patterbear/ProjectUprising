using System;
using UnityEngine;

// Token: 0x0200015E RID: 350
[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	// Token: 0x17000180 RID: 384
	// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0006E2A0 File Offset: 0x0006C4A0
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

	// Token: 0x17000181 RID: 385
	// (get) Token: 0x06000CAA RID: 3242 RVA: 0x0006E2C8 File Offset: 0x0006C4C8
	// (set) Token: 0x06000CAB RID: 3243 RVA: 0x0006E2D0 File Offset: 0x0006C4D0
	[Obsolete("Use 'value' instead")]
	public float orthoSize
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

	// Token: 0x17000182 RID: 386
	// (get) Token: 0x06000CAC RID: 3244 RVA: 0x0006E2DC File Offset: 0x0006C4DC
	// (set) Token: 0x06000CAD RID: 3245 RVA: 0x0006E2EC File Offset: 0x0006C4EC
	public float value
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x0006E2FC File Offset: 0x0006C4FC
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x0006E31C File Offset: 0x0006C51C
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration);
		tweenOrthoSize.from = tweenOrthoSize.value;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0006E364 File Offset: 0x0006C564
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0006E374 File Offset: 0x0006C574
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040009FF RID: 2559
	public float from = 1f;

	// Token: 0x04000A00 RID: 2560
	public float to = 1f;

	// Token: 0x04000A01 RID: 2561
	private Camera mCam;
}
