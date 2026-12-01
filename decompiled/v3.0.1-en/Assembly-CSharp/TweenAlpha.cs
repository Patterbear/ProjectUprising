using System;
using UnityEngine;

// Token: 0x0200015A RID: 346
[AddComponentMenu("NGUI/Tween/Tween Alpha")]
public class TweenAlpha : UITweener
{
	// Token: 0x17000175 RID: 373
	// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0006DC50 File Offset: 0x0006BE50
	public UIRect cachedRect
	{
		get
		{
			if (this.mRect == null)
			{
				this.mRect = base.GetComponent<UIRect>();
				if (this.mRect == null)
				{
					this.mRect = base.GetComponentInChildren<UIRect>();
				}
			}
			return this.mRect;
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000C7C RID: 3196 RVA: 0x0006DCA0 File Offset: 0x0006BEA0
	// (set) Token: 0x06000C7D RID: 3197 RVA: 0x0006DCA8 File Offset: 0x0006BEA8
	[Obsolete("Use 'value' instead")]
	public float alpha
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

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000C7E RID: 3198 RVA: 0x0006DCB4 File Offset: 0x0006BEB4
	// (set) Token: 0x06000C7F RID: 3199 RVA: 0x0006DCC4 File Offset: 0x0006BEC4
	public float value
	{
		get
		{
			return this.cachedRect.alpha;
		}
		set
		{
			this.cachedRect.alpha = value;
		}
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0006DCD4 File Offset: 0x0006BED4
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06000C81 RID: 3201 RVA: 0x0006DCF0 File Offset: 0x0006BEF0
	public static TweenAlpha Begin(GameObject go, float duration, float alpha)
	{
		TweenAlpha tweenAlpha = UITweener.Begin<TweenAlpha>(go, duration);
		tweenAlpha.from = tweenAlpha.value;
		tweenAlpha.to = alpha;
		if (duration <= 0f)
		{
			tweenAlpha.Sample(1f, true);
			tweenAlpha.enabled = false;
		}
		return tweenAlpha;
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0006DD38 File Offset: 0x0006BF38
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0006DD48 File Offset: 0x0006BF48
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040009EE RID: 2542
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x040009EF RID: 2543
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x040009F0 RID: 2544
	private UIRect mRect;
}
