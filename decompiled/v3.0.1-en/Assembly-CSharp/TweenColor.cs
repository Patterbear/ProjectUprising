using System;
using UnityEngine;

// Token: 0x0200015B RID: 347
[AddComponentMenu("NGUI/Tween/Tween Color")]
public class TweenColor : UITweener
{
	// Token: 0x06000C85 RID: 3205 RVA: 0x0006DD78 File Offset: 0x0006BF78
	private void Cache()
	{
		this.mCached = true;
		this.mWidget = base.GetComponent<UIWidget>();
		Renderer component = base.GetComponent<Renderer>();
		if (component != null)
		{
			this.mMat = component.material;
		}
		this.mLight = base.GetComponent<Light>();
		if (this.mWidget == null && this.mMat == null && this.mLight == null)
		{
			this.mWidget = base.GetComponentInChildren<UIWidget>();
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x06000C86 RID: 3206 RVA: 0x0006DE04 File Offset: 0x0006C004
	// (set) Token: 0x06000C87 RID: 3207 RVA: 0x0006DE0C File Offset: 0x0006C00C
	[Obsolete("Use 'value' instead")]
	public Color color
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

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x06000C88 RID: 3208 RVA: 0x0006DE18 File Offset: 0x0006C018
	// (set) Token: 0x06000C89 RID: 3209 RVA: 0x0006DE94 File Offset: 0x0006C094
	public Color value
	{
		get
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				return this.mWidget.color;
			}
			if (this.mLight != null)
			{
				return this.mLight.color;
			}
			if (this.mMat != null)
			{
				return this.mMat.color;
			}
			return Color.black;
		}
		set
		{
			if (!this.mCached)
			{
				this.Cache();
			}
			if (this.mWidget != null)
			{
				this.mWidget.color = value;
			}
			if (this.mMat != null)
			{
				this.mMat.color = value;
			}
			if (this.mLight != null)
			{
				this.mLight.color = value;
				this.mLight.enabled = (value.r + value.g + value.b > 0.01f);
			}
		}
	}

	// Token: 0x06000C8A RID: 3210 RVA: 0x0006DF34 File Offset: 0x0006C134
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Color.Lerp(this.from, this.to, factor);
	}

	// Token: 0x06000C8B RID: 3211 RVA: 0x0006DF50 File Offset: 0x0006C150
	public static TweenColor Begin(GameObject go, float duration, Color color)
	{
		TweenColor tweenColor = UITweener.Begin<TweenColor>(go, duration);
		tweenColor.from = tweenColor.value;
		tweenColor.to = color;
		if (duration <= 0f)
		{
			tweenColor.Sample(1f, true);
			tweenColor.enabled = false;
		}
		return tweenColor;
	}

	// Token: 0x06000C8C RID: 3212 RVA: 0x0006DF98 File Offset: 0x0006C198
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0006DFA8 File Offset: 0x0006C1A8
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0006DFB8 File Offset: 0x0006C1B8
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0006DFC8 File Offset: 0x0006C1C8
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040009F1 RID: 2545
	public Color from = Color.white;

	// Token: 0x040009F2 RID: 2546
	public Color to = Color.white;

	// Token: 0x040009F3 RID: 2547
	private bool mCached;

	// Token: 0x040009F4 RID: 2548
	private UIWidget mWidget;

	// Token: 0x040009F5 RID: 2549
	private Material mMat;

	// Token: 0x040009F6 RID: 2550
	private Light mLight;
}
