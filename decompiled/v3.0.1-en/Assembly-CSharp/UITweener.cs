using System;
using System.Collections.Generic;
using AnimationOrTween;
using UnityEngine;

// Token: 0x02000165 RID: 357
public abstract class UITweener : MonoBehaviour
{
	// Token: 0x17000192 RID: 402
	// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x0006EE98 File Offset: 0x0006D098
	public float amountPerDelta
	{
		get
		{
			if (this.mDuration != this.duration)
			{
				this.mDuration = this.duration;
				this.mAmountPerDelta = Mathf.Abs((this.duration <= 0f) ? 1000f : (1f / this.duration)) * Mathf.Sign(this.mAmountPerDelta);
			}
			return this.mAmountPerDelta;
		}
	}

	// Token: 0x17000193 RID: 403
	// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0006EF08 File Offset: 0x0006D108
	// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0006EF10 File Offset: 0x0006D110
	public float tweenFactor
	{
		get
		{
			return this.mFactor;
		}
		set
		{
			this.mFactor = Mathf.Clamp01(value);
		}
	}

	// Token: 0x17000194 RID: 404
	// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0006EF20 File Offset: 0x0006D120
	public Direction direction
	{
		get
		{
			return (this.amountPerDelta >= 0f) ? Direction.Forward : Direction.Reverse;
		}
	}

	// Token: 0x06000CF7 RID: 3319 RVA: 0x0006EF3C File Offset: 0x0006D13C
	private void Reset()
	{
		if (!this.mStarted)
		{
			this.SetStartToCurrentValue();
			this.SetEndToCurrentValue();
		}
	}

	// Token: 0x06000CF8 RID: 3320 RVA: 0x0006EF58 File Offset: 0x0006D158
	protected virtual void Start()
	{
		this.Update();
	}

	// Token: 0x06000CF9 RID: 3321 RVA: 0x0006EF60 File Offset: 0x0006D160
	private void Update()
	{
		float num = (!this.ignoreTimeScale) ? Time.deltaTime : RealTime.deltaTime;
		float num2 = (!this.ignoreTimeScale) ? Time.time : RealTime.time;
		if (!this.mStarted)
		{
			this.mStarted = true;
			this.mStartTime = num2 + this.delay;
		}
		if (num2 < this.mStartTime)
		{
			return;
		}
		this.mFactor += this.amountPerDelta * num;
		if (this.style == UITweener.Style.Loop)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor -= Mathf.Floor(this.mFactor);
			}
		}
		else if (this.style == UITweener.Style.PingPong)
		{
			if (this.mFactor > 1f)
			{
				this.mFactor = 1f - (this.mFactor - Mathf.Floor(this.mFactor));
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
			else if (this.mFactor < 0f)
			{
				this.mFactor = -this.mFactor;
				this.mFactor -= Mathf.Floor(this.mFactor);
				this.mAmountPerDelta = -this.mAmountPerDelta;
			}
		}
		if (this.style == UITweener.Style.Once && (this.duration == 0f || this.mFactor > 1f || this.mFactor < 0f))
		{
			this.mFactor = Mathf.Clamp01(this.mFactor);
			this.Sample(this.mFactor, true);
			if (this.duration == 0f || (this.mFactor == 1f && this.mAmountPerDelta > 0f) || (this.mFactor == 0f && this.mAmountPerDelta < 0f))
			{
				base.enabled = false;
			}
			if (UITweener.current == null)
			{
				UITweener.current = this;
				if (this.onFinished != null)
				{
					this.mTemp = this.onFinished;
					this.onFinished = new List<EventDelegate>();
					EventDelegate.Execute(this.mTemp);
					for (int i = 0; i < this.mTemp.Count; i++)
					{
						EventDelegate eventDelegate = this.mTemp[i];
						if (eventDelegate != null && !eventDelegate.oneShot)
						{
							EventDelegate.Add(this.onFinished, eventDelegate, eventDelegate.oneShot);
						}
					}
					this.mTemp = null;
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				UITweener.current = null;
			}
		}
		else
		{
			this.Sample(this.mFactor, false);
		}
	}

	// Token: 0x06000CFA RID: 3322 RVA: 0x0006F240 File Offset: 0x0006D440
	public void SetOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06000CFB RID: 3323 RVA: 0x0006F250 File Offset: 0x0006D450
	public void SetOnFinished(EventDelegate del)
	{
		EventDelegate.Set(this.onFinished, del);
	}

	// Token: 0x06000CFC RID: 3324 RVA: 0x0006F260 File Offset: 0x0006D460
	public void AddOnFinished(EventDelegate.Callback del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06000CFD RID: 3325 RVA: 0x0006F270 File Offset: 0x0006D470
	public void AddOnFinished(EventDelegate del)
	{
		EventDelegate.Add(this.onFinished, del);
	}

	// Token: 0x06000CFE RID: 3326 RVA: 0x0006F280 File Offset: 0x0006D480
	public void RemoveOnFinished(EventDelegate del)
	{
		if (this.onFinished != null)
		{
			this.onFinished.Remove(del);
		}
		if (this.mTemp != null)
		{
			this.mTemp.Remove(del);
		}
	}

	// Token: 0x06000CFF RID: 3327 RVA: 0x0006F2C0 File Offset: 0x0006D4C0
	private void OnDisable()
	{
		this.mStarted = false;
	}

	// Token: 0x06000D00 RID: 3328 RVA: 0x0006F2CC File Offset: 0x0006D4CC
	public void Sample(float factor, bool isFinished)
	{
		float num = Mathf.Clamp01(factor);
		if (this.method == UITweener.Method.EaseIn)
		{
			num = 1f - Mathf.Sin(1.5707964f * (1f - num));
			if (this.steeperCurves)
			{
				num *= num;
			}
		}
		else if (this.method == UITweener.Method.EaseOut)
		{
			num = Mathf.Sin(1.5707964f * num);
			if (this.steeperCurves)
			{
				num = 1f - num;
				num = 1f - num * num;
			}
		}
		else if (this.method == UITweener.Method.EaseInOut)
		{
			num -= Mathf.Sin(num * 6.2831855f) / 6.2831855f;
			if (this.steeperCurves)
			{
				num = num * 2f - 1f;
				float num2 = Mathf.Sign(num);
				num = 1f - Mathf.Abs(num);
				num = 1f - num * num;
				num = num2 * num * 0.5f + 0.5f;
			}
		}
		else if (this.method == UITweener.Method.BounceIn)
		{
			num = this.BounceLogic(num);
		}
		else if (this.method == UITweener.Method.BounceOut)
		{
			num = 1f - this.BounceLogic(1f - num);
		}
		this.OnUpdate((this.animationCurve == null) ? num : this.animationCurve.Evaluate(num), isFinished);
	}

	// Token: 0x06000D01 RID: 3329 RVA: 0x0006F420 File Offset: 0x0006D620
	private float BounceLogic(float val)
	{
		if (val < 0.363636f)
		{
			val = 7.5685f * val * val;
		}
		else if (val < 0.727272f)
		{
			val = 7.5625f * (val -= 0.545454f) * val + 0.75f;
		}
		else if (val < 0.90909f)
		{
			val = 7.5625f * (val -= 0.818181f) * val + 0.9375f;
		}
		else
		{
			val = 7.5625f * (val -= 0.9545454f) * val + 0.984375f;
		}
		return val;
	}

	// Token: 0x06000D02 RID: 3330 RVA: 0x0006F4B8 File Offset: 0x0006D6B8
	[Obsolete("Use PlayForward() instead")]
	public void Play()
	{
		this.Play(true);
	}

	// Token: 0x06000D03 RID: 3331 RVA: 0x0006F4C4 File Offset: 0x0006D6C4
	public void PlayForward()
	{
		this.Play(true);
	}

	// Token: 0x06000D04 RID: 3332 RVA: 0x0006F4D0 File Offset: 0x0006D6D0
	public void PlayReverse()
	{
		this.Play(false);
	}

	// Token: 0x06000D05 RID: 3333 RVA: 0x0006F4DC File Offset: 0x0006D6DC
	public void Play(bool forward)
	{
		this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		if (!forward)
		{
			this.mAmountPerDelta = -this.mAmountPerDelta;
		}
		base.enabled = true;
		this.Update();
	}

	// Token: 0x06000D06 RID: 3334 RVA: 0x0006F510 File Offset: 0x0006D710
	public void ResetToBeginning()
	{
		this.mStarted = false;
		this.mFactor = ((this.amountPerDelta >= 0f) ? 0f : 1f);
		this.Sample(this.mFactor, false);
	}

	// Token: 0x06000D07 RID: 3335 RVA: 0x0006F54C File Offset: 0x0006D74C
	public void Toggle()
	{
		if (this.mFactor > 0f)
		{
			this.mAmountPerDelta = -this.amountPerDelta;
		}
		else
		{
			this.mAmountPerDelta = Mathf.Abs(this.amountPerDelta);
		}
		base.enabled = true;
	}

	// Token: 0x06000D08 RID: 3336
	protected abstract void OnUpdate(float factor, bool isFinished);

	// Token: 0x06000D09 RID: 3337 RVA: 0x0006F594 File Offset: 0x0006D794
	public static T Begin<T>(GameObject go, float duration) where T : UITweener
	{
		T t = go.GetComponent<T>();
		if (t != null && t.tweenGroup != 0)
		{
			t = (T)((object)null);
			T[] components = go.GetComponents<T>();
			int i = 0;
			int num = components.Length;
			while (i < num)
			{
				t = components[i];
				if (t != null && t.tweenGroup == 0)
				{
					break;
				}
				t = (T)((object)null);
				i++;
			}
		}
		if (t == null)
		{
			t = go.AddComponent<T>();
		}
		t.mStarted = false;
		t.duration = duration;
		t.mFactor = 0f;
		t.mAmountPerDelta = Mathf.Abs(t.amountPerDelta);
		t.style = UITweener.Style.Once;
		t.animationCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f, 0f, 1f),
			new Keyframe(1f, 1f, 1f, 0f)
		});
		t.eventReceiver = null;
		t.callWhenFinished = null;
		t.enabled = true;
		if (duration <= 0f)
		{
			t.Sample(1f, true);
			t.enabled = false;
		}
		return t;
	}

	// Token: 0x06000D0A RID: 3338 RVA: 0x0006F740 File Offset: 0x0006D940
	public virtual void SetStartToCurrentValue()
	{
	}

	// Token: 0x06000D0B RID: 3339 RVA: 0x0006F744 File Offset: 0x0006D944
	public virtual void SetEndToCurrentValue()
	{
	}

	// Token: 0x04000A1E RID: 2590
	public static UITweener current;

	// Token: 0x04000A1F RID: 2591
	[HideInInspector]
	public UITweener.Method method;

	// Token: 0x04000A20 RID: 2592
	[HideInInspector]
	public UITweener.Style style;

	// Token: 0x04000A21 RID: 2593
	[HideInInspector]
	public AnimationCurve animationCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 1f),
		new Keyframe(1f, 1f, 1f, 0f)
	});

	// Token: 0x04000A22 RID: 2594
	[HideInInspector]
	public bool ignoreTimeScale = true;

	// Token: 0x04000A23 RID: 2595
	[HideInInspector]
	public float delay;

	// Token: 0x04000A24 RID: 2596
	[HideInInspector]
	public float duration = 1f;

	// Token: 0x04000A25 RID: 2597
	[HideInInspector]
	public bool steeperCurves;

	// Token: 0x04000A26 RID: 2598
	[HideInInspector]
	public int tweenGroup;

	// Token: 0x04000A27 RID: 2599
	[HideInInspector]
	public List<EventDelegate> onFinished = new List<EventDelegate>();

	// Token: 0x04000A28 RID: 2600
	[HideInInspector]
	public GameObject eventReceiver;

	// Token: 0x04000A29 RID: 2601
	[HideInInspector]
	public string callWhenFinished;

	// Token: 0x04000A2A RID: 2602
	private bool mStarted;

	// Token: 0x04000A2B RID: 2603
	private float mStartTime;

	// Token: 0x04000A2C RID: 2604
	private float mDuration;

	// Token: 0x04000A2D RID: 2605
	private float mAmountPerDelta = 1000f;

	// Token: 0x04000A2E RID: 2606
	private float mFactor;

	// Token: 0x04000A2F RID: 2607
	private List<EventDelegate> mTemp;

	// Token: 0x02000166 RID: 358
	public enum Method
	{
		// Token: 0x04000A31 RID: 2609
		Linear,
		// Token: 0x04000A32 RID: 2610
		EaseIn,
		// Token: 0x04000A33 RID: 2611
		EaseOut,
		// Token: 0x04000A34 RID: 2612
		EaseInOut,
		// Token: 0x04000A35 RID: 2613
		BounceIn,
		// Token: 0x04000A36 RID: 2614
		BounceOut
	}

	// Token: 0x02000167 RID: 359
	public enum Style
	{
		// Token: 0x04000A38 RID: 2616
		Once,
		// Token: 0x04000A39 RID: 2617
		Loop,
		// Token: 0x04000A3A RID: 2618
		PingPong
	}
}
