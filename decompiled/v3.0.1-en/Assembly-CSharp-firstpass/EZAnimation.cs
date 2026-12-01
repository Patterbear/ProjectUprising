using System;
using EB;
using UnityEngine;

// Token: 0x02000612 RID: 1554
public abstract class EZAnimation : IEZLinkedListItem<EZAnimation>
{
	// Token: 0x17000761 RID: 1889
	// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000AF0E0 File Offset: 0x000AD2E0
	// (set) Token: 0x06002B8E RID: 11150 RVA: 0x000AF0E8 File Offset: 0x000AD2E8
	public object Data
	{
		get
		{
			return this.data;
		}
		set
		{
			this.data = value;
		}
	}

	// Token: 0x17000762 RID: 1890
	// (get) Token: 0x06002B8F RID: 11151 RVA: 0x000AF0F4 File Offset: 0x000AD2F4
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x06002B90 RID: 11152 RVA: 0x000AF0FC File Offset: 0x000AD2FC
	public float Wait
	{
		get
		{
			return this.wait;
		}
	}

	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x06002B91 RID: 11153 RVA: 0x000AF104 File Offset: 0x000AD304
	public EZAnimation.ANIM_MODE Mode
	{
		get
		{
			return this.m_mode;
		}
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x06002B92 RID: 11154 RVA: 0x000AF10C File Offset: 0x000AD30C
	// (set) Token: 0x06002B93 RID: 11155 RVA: 0x000AF114 File Offset: 0x000AD314
	public EB.Action<EZAnimation> CompletedDelegate
	{
		get
		{
			return this.completedDelegate;
		}
		set
		{
			this.completedDelegate = value;
		}
	}

	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x06002B94 RID: 11156 RVA: 0x000AF120 File Offset: 0x000AD320
	// (set) Token: 0x06002B95 RID: 11157 RVA: 0x000AF128 File Offset: 0x000AD328
	public EB.Action<EZAnimation> StartDelegate
	{
		get
		{
			return this.startDelegate;
		}
		set
		{
			this.startDelegate = value;
		}
	}

	// Token: 0x06002B96 RID: 11158 RVA: 0x000AF134 File Offset: 0x000AD334
	public void Clear()
	{
		this.completedDelegate = null;
		this.startDelegate = null;
		this.data = null;
	}

	// Token: 0x06002B97 RID: 11159
	public abstract bool Start(GameObject sub, AnimParams parms);

	// Token: 0x06002B98 RID: 11160
	protected abstract void DoAnim();

	// Token: 0x06002B99 RID: 11161 RVA: 0x000AF14C File Offset: 0x000AD34C
	public virtual bool Step(float timeDelta)
	{
		if (this.paused)
		{
			return true;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			if (this.startDelegate != null)
			{
				this.startDelegate(this);
			}
			timeDelta -= timeDelta + this.wait;
		}
		this.timeElapsed += timeDelta * this.direction;
		if (this.timeElapsed >= this.interval || this.timeElapsed < 0f)
		{
			if (this.duration >= 0f)
			{
				this._end();
				return false;
			}
			if (this.pingPong)
			{
				if (this.timeElapsed >= this.interval)
				{
					this.direction = -1f;
				}
				else
				{
					if (this.repeatDelay)
					{
						this.wait = this.m_wait;
					}
					else if (this.startDelegate != null)
					{
						this.startDelegate(this);
					}
					this.direction = 1f;
				}
			}
			else
			{
				if (this.repeatDelay)
				{
					this.wait = this.m_wait;
				}
				else if (this.startDelegate != null)
				{
					this.startDelegate(this);
				}
				this.LoopReset();
				this.timeElapsed -= this.interval;
			}
		}
		this.DoAnim();
		return true;
	}

	// Token: 0x06002B9A RID: 11162 RVA: 0x000AF2D4 File Offset: 0x000AD4D4
	public virtual void Stop()
	{
		EZAnimator.instance.StopAnimation(this);
	}

	// Token: 0x06002B9B RID: 11163 RVA: 0x000AF2E4 File Offset: 0x000AD4E4
	public void _stop()
	{
		this.running = false;
		if (this.completedDelegate != null)
		{
			EB.Action<EZAnimation> action = this.completedDelegate;
			this.completedDelegate = null;
			action(this);
		}
	}

	// Token: 0x06002B9C RID: 11164 RVA: 0x000AF318 File Offset: 0x000AD518
	public void End()
	{
		EZAnimator.instance.StopAnimation(this, true);
	}

	// Token: 0x06002B9D RID: 11165 RVA: 0x000AF328 File Offset: 0x000AD528
	public void _cancel()
	{
		this.running = false;
		this.Clear();
	}

	// Token: 0x06002B9E RID: 11166 RVA: 0x000AF338 File Offset: 0x000AD538
	public virtual void _end()
	{
		this._stop();
	}

	// Token: 0x06002B9F RID: 11167 RVA: 0x000AF340 File Offset: 0x000AD540
	protected virtual void LoopReset()
	{
	}

	// Token: 0x06002BA0 RID: 11168
	public abstract object GetSubject();

	// Token: 0x06002BA1 RID: 11169 RVA: 0x000AF344 File Offset: 0x000AD544
	protected void StartCommon()
	{
		this.wait = this.m_wait;
		if (this.wait == 0f && this.startDelegate != null)
		{
			this.startDelegate(this);
		}
		this.interval = Mathf.Abs(this.duration);
		this.direction = 1f;
		this.timeElapsed = 0f;
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x000AF3AC File Offset: 0x000AD5AC
	public static float linear(float time, float start, float delta, float duration)
	{
		return delta * time / duration + start;
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x000AF3B8 File Offset: 0x000AD5B8
	public static float quadraticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time + start;
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x000AF3C8 File Offset: 0x000AD5C8
	public static float quadraticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * time * (time - 2f) + start;
	}

	// Token: 0x06002BA5 RID: 11173 RVA: 0x000AF3E0 File Offset: 0x000AD5E0
	public static float quadraticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < duration / 2f)
		{
			return delta / 2f * time * time + start;
		}
		time -= 1f;
		return -delta / 2f * (time * (time - 2f) - 1f) + start;
	}

	// Token: 0x06002BA6 RID: 11174 RVA: 0x000AF438 File Offset: 0x000AD638
	public static float quadraticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quadraticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quadraticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BA7 RID: 11175 RVA: 0x000AF488 File Offset: 0x000AD688
	public static float cubicIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time + start;
	}

	// Token: 0x06002BA8 RID: 11176 RVA: 0x000AF498 File Offset: 0x000AD698
	public static float cubicOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time + 1f) + start;
	}

	// Token: 0x06002BA9 RID: 11177 RVA: 0x000AF4B8 File Offset: 0x000AD6B8
	public static float cubicInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time + 2f) + start;
	}

	// Token: 0x06002BAA RID: 11178 RVA: 0x000AF50C File Offset: 0x000AD70C
	public static float cubicOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.cubicOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.cubicIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BAB RID: 11179 RVA: 0x000AF55C File Offset: 0x000AD75C
	public static float quarticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time + start;
	}

	// Token: 0x06002BAC RID: 11180 RVA: 0x000AF570 File Offset: 0x000AD770
	public static float quarticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return -delta * (time * time * time * time - 1f) + start;
	}

	// Token: 0x06002BAD RID: 11181 RVA: 0x000AF5A0 File Offset: 0x000AD7A0
	public static float quarticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time + start;
		}
		time -= 2f;
		return -delta / 2f * (time * time * time * time - 2f) + start;
	}

	// Token: 0x06002BAE RID: 11182 RVA: 0x000AF5F8 File Offset: 0x000AD7F8
	public static float quarticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quarticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quarticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BAF RID: 11183 RVA: 0x000AF648 File Offset: 0x000AD848
	public static float quinticIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return delta * time * time * time * time * time + start;
	}

	// Token: 0x06002BB0 RID: 11184 RVA: 0x000AF65C File Offset: 0x000AD85C
	public static float quinticOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * (time * time * time * time * time + 1f) + start;
	}

	// Token: 0x06002BB1 RID: 11185 RVA: 0x000AF680 File Offset: 0x000AD880
	public static float quinticInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * time * time * time * time * time + start;
		}
		time -= 2f;
		return delta / 2f * (time * time * time * time * time + 2f) + start;
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x000AF6DC File Offset: 0x000AD8DC
	public static float quinticOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.quinticOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.quinticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x000AF72C File Offset: 0x000AD92C
	public static float sinusIn(float time, float start, float delta, float duration)
	{
		return -delta * Mathf.Cos(time / duration * 1.5707964f) + delta + start;
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x000AF744 File Offset: 0x000AD944
	public static float sinusOut(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Sin(time / duration * 1.5707964f) + start;
	}

	// Token: 0x06002BB5 RID: 11189 RVA: 0x000AF758 File Offset: 0x000AD958
	public static float sinusInOut(float time, float start, float delta, float duration)
	{
		return -delta / 2f * (Mathf.Cos(3.1415927f * time / duration) - 1f) + start;
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x000AF77C File Offset: 0x000AD97C
	public static float sinusOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.sinusOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.sinusIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x000AF7CC File Offset: 0x000AD9CC
	public static float expIn(float time, float start, float delta, float duration)
	{
		return delta * Mathf.Pow(2f, 10f * (time / duration - 1f)) + start;
	}

	// Token: 0x06002BB8 RID: 11192 RVA: 0x000AF7EC File Offset: 0x000AD9EC
	public static float expOut(float time, float start, float delta, float duration)
	{
		return delta * (-Mathf.Pow(2f, -10f * time / duration) + 1f) + start;
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x000AF80C File Offset: 0x000ADA0C
	public static float expInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return delta / 2f * Mathf.Pow(2f, 10f * (time - 1f)) + start;
		}
		time -= 1f;
		return delta / 2f * (-Mathf.Pow(2f, -10f * time) + 2f) + start;
	}

	// Token: 0x06002BBA RID: 11194 RVA: 0x000AF87C File Offset: 0x000ADA7C
	public static float expOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.expOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.expIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BBB RID: 11195 RVA: 0x000AF8CC File Offset: 0x000ADACC
	public static float circIn(float time, float start, float delta, float duration)
	{
		time /= duration;
		return -delta * (Mathf.Sqrt(1f - time * time) - 1f) + start;
	}

	// Token: 0x06002BBC RID: 11196 RVA: 0x000AF8EC File Offset: 0x000ADAEC
	public static float circOut(float time, float start, float delta, float duration)
	{
		time /= duration;
		time -= 1f;
		return delta * Mathf.Sqrt(1f - time * time) + start;
	}

	// Token: 0x06002BBD RID: 11197 RVA: 0x000AF91C File Offset: 0x000ADB1C
	public static float circInOut(float time, float start, float delta, float duration)
	{
		time /= duration / 2f;
		if (time < 1f)
		{
			return -delta / 2f * (Mathf.Sqrt(1f - time * time) - 1f) + start;
		}
		time -= 2f;
		return delta / 2f * (Mathf.Sqrt(1f - time * time) + 1f) + start;
	}

	// Token: 0x06002BBE RID: 11198 RVA: 0x000AF988 File Offset: 0x000ADB88
	public static float circOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.circOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.circIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BBF RID: 11199 RVA: 0x000AF9D8 File Offset: 0x000ADBD8
	public static float punch(float amplitude, float value)
	{
		if (value == 0f)
		{
			return 0f;
		}
		if (value == 1f)
		{
			return 0f;
		}
		float num = 0.3f;
		float num2 = num / 6.2831855f * Mathf.Asin(0f);
		return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num2) * 6.2831855f / num);
	}

	// Token: 0x06002BC0 RID: 11200 RVA: 0x000AFA50 File Offset: 0x000ADC50
	public static float spring(float time, float start, float delta, float duration)
	{
		float num = time / duration;
		num = Mathf.Clamp01(num);
		num = (Mathf.Sin(num * 3.1415927f * (0.2f + 2.5f * num * num * num)) * Mathf.Pow(1f - num, 2.2f) + num) * (1f + 1.2f * (1f - num));
		return start + delta * num;
	}

	// Token: 0x06002BC1 RID: 11201 RVA: 0x000AFAB4 File Offset: 0x000ADCB4
	public static float elasticIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x06002BC2 RID: 11202 RVA: 0x000AFACC File Offset: 0x000ADCCC
	public static float elasticIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.2831855f * Mathf.Asin(delta / amplitude);
		}
		return -(amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.2831855f / period)) + start;
	}

	// Token: 0x06002BC3 RID: 11203 RVA: 0x000AFB6C File Offset: 0x000ADD6C
	public static float elasticOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOut(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x06002BC4 RID: 11204 RVA: 0x000AFB84 File Offset: 0x000ADD84
	public static float elasticOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration) == 1f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.2831855f * Mathf.Asin(delta / amplitude);
		}
		return amplitude * Mathf.Pow(2f, -10f * time) * Mathf.Sin((time * duration - num) * 6.2831855f / period) + delta + start;
	}

	// Token: 0x06002BC5 RID: 11205 RVA: 0x000AFC1C File Offset: 0x000ADE1C
	public static float elasticInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticInOut(time, start, delta, duration, 0f, duration * 0.3f * 1.5f);
	}

	// Token: 0x06002BC6 RID: 11206 RVA: 0x000AFC3C File Offset: 0x000ADE3C
	public static float elasticInOut(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time == 0f)
		{
			return start;
		}
		if (delta == 0f)
		{
			return start;
		}
		if ((time /= duration / 2f) == 2f)
		{
			return start + delta;
		}
		float num;
		if (amplitude < Mathf.Abs(delta))
		{
			amplitude = delta;
			num = period / 4f;
		}
		else
		{
			num = period / 6.2831855f * Mathf.Asin(delta / amplitude);
		}
		if (time < 1f)
		{
			return -0.5f * (amplitude * Mathf.Pow(2f, 10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.2831855f / period)) + start;
		}
		return amplitude * Mathf.Pow(2f, -10f * (time -= 1f)) * Mathf.Sin((time * duration - num) * 6.2831855f / period) * 0.5f + delta + start;
	}

	// Token: 0x06002BC7 RID: 11207 RVA: 0x000AFD30 File Offset: 0x000ADF30
	public static float elasticOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.elasticOutIn(time, start, delta, duration, 0f, duration * 0.3f);
	}

	// Token: 0x06002BC8 RID: 11208 RVA: 0x000AFD48 File Offset: 0x000ADF48
	public static float elasticOutIn(float time, float start, float delta, float duration, float amplitude, float period)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.elasticOut(time * 2f, start, delta / 2f, duration, amplitude, period);
		}
		return EZAnimation.elasticIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, amplitude, period);
	}

	// Token: 0x06002BC9 RID: 11209 RVA: 0x000AFDA0 File Offset: 0x000ADFA0
	public static float backIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x06002BCA RID: 11210 RVA: 0x000AFDB0 File Offset: 0x000ADFB0
	public static float backIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * (time /= duration) * time * ((overshootAmt + 1f) * time - overshootAmt) + start;
	}

	// Token: 0x06002BCB RID: 11211 RVA: 0x000AFDCC File Offset: 0x000ADFCC
	public static float backOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x06002BCC RID: 11212 RVA: 0x000AFDDC File Offset: 0x000ADFDC
	public static float backOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		return delta * ((time = time / duration - 1f) * time * ((overshootAmt + 1f) * time + overshootAmt) + 1f) + start;
	}

	// Token: 0x06002BCD RID: 11213 RVA: 0x000AFE10 File Offset: 0x000AE010
	public static float backInOut(float time, float start, float delta, float duration)
	{
		return EZAnimation.backInOut(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x06002BCE RID: 11214 RVA: 0x000AFE20 File Offset: 0x000AE020
	public static float backInOut(float time, float start, float delta, float duration, float overshootAmt)
	{
		if ((time /= duration / 2f) < 1f)
		{
			return delta / 2f * (time * time * (((overshootAmt *= 1.525f) + 1f) * time - overshootAmt)) + start;
		}
		return delta / 2f * ((time -= 2f) * time * (((overshootAmt *= 1.525f) + 1f) * time + overshootAmt) + 2f) + start;
	}

	// Token: 0x06002BCF RID: 11215 RVA: 0x000AFE9C File Offset: 0x000AE09C
	public static float backOutIn(float time, float start, float delta, float duration)
	{
		return EZAnimation.backOutIn(time, start, delta, duration, 1.70158f);
	}

	// Token: 0x06002BD0 RID: 11216 RVA: 0x000AFEAC File Offset: 0x000AE0AC
	public static float backOutIn(float time, float start, float delta, float duration, float overshootAmt)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.backOut(time * 2f, start, delta / 2f, duration, overshootAmt);
		}
		return EZAnimation.backIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration, overshootAmt);
	}

	// Token: 0x06002BD1 RID: 11217 RVA: 0x000AFF00 File Offset: 0x000AE100
	public static float bounceIn(float time, float start, float delta, float duration)
	{
		return delta - EZAnimation.bounceOut(duration - time, 0f, delta, duration) + start;
	}

	// Token: 0x06002BD2 RID: 11218 RVA: 0x000AFF18 File Offset: 0x000AE118
	public static float bounceOut(float time, float start, float delta, float duration)
	{
		if ((time /= duration) < 0.36363637f)
		{
			return delta * (7.5625f * time * time) + start;
		}
		if (time < 0.72727275f)
		{
			return delta * (7.5625f * (time -= 0.54545456f) * time + 0.75f) + start;
		}
		if (time < 0.90909094f)
		{
			return delta * (7.5625f * (time -= 0.8181818f) * time + 0.9375f) + start;
		}
		return delta * (7.5625f * (time -= 0.95454544f) * time + 0.984375f) + start;
	}

	// Token: 0x06002BD3 RID: 11219 RVA: 0x000AFFB0 File Offset: 0x000AE1B0
	public static float bounceInOut(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceIn(time * 2f, 0f, delta, duration) * 0.5f + start;
		}
		return EZAnimation.bounceOut(time * 2f - duration, 0f, delta, duration) * 0.5f + delta * 0.5f + start;
	}

	// Token: 0x06002BD4 RID: 11220 RVA: 0x000B000C File Offset: 0x000AE20C
	public static float bounceOutIn(float time, float start, float delta, float duration)
	{
		if (time < duration / 2f)
		{
			return EZAnimation.bounceOut(time * 2f, start, delta / 2f, duration);
		}
		return EZAnimation.bounceIn(time * 2f - duration, start + delta / 2f, delta / 2f, duration);
	}

	// Token: 0x06002BD5 RID: 11221 RVA: 0x000B005C File Offset: 0x000AE25C
	public static EZAnimation.Interpolator GetInterpolator(EZAnimation.EASING_TYPE type)
	{
		switch (type)
		{
		case EZAnimation.EASING_TYPE.Linear:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		case EZAnimation.EASING_TYPE.BackIn:
			return new EZAnimation.Interpolator(EZAnimation.backIn);
		case EZAnimation.EASING_TYPE.BackOut:
			return new EZAnimation.Interpolator(EZAnimation.backOut);
		case EZAnimation.EASING_TYPE.BackInOut:
			return new EZAnimation.Interpolator(EZAnimation.backInOut);
		case EZAnimation.EASING_TYPE.BackOutIn:
			return new EZAnimation.Interpolator(EZAnimation.backOutIn);
		case EZAnimation.EASING_TYPE.BounceIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceIn);
		case EZAnimation.EASING_TYPE.BounceOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceOut);
		case EZAnimation.EASING_TYPE.BounceInOut:
			return new EZAnimation.Interpolator(EZAnimation.bounceInOut);
		case EZAnimation.EASING_TYPE.BounceOutIn:
			return new EZAnimation.Interpolator(EZAnimation.bounceOutIn);
		case EZAnimation.EASING_TYPE.CircularIn:
			return new EZAnimation.Interpolator(EZAnimation.circIn);
		case EZAnimation.EASING_TYPE.CircularOut:
			return new EZAnimation.Interpolator(EZAnimation.circOut);
		case EZAnimation.EASING_TYPE.CircularInOut:
			return new EZAnimation.Interpolator(EZAnimation.circInOut);
		case EZAnimation.EASING_TYPE.CircularOutIn:
			return new EZAnimation.Interpolator(EZAnimation.circOutIn);
		case EZAnimation.EASING_TYPE.CubicIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicIn);
		case EZAnimation.EASING_TYPE.CubicOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicOut);
		case EZAnimation.EASING_TYPE.CubicInOut:
			return new EZAnimation.Interpolator(EZAnimation.cubicInOut);
		case EZAnimation.EASING_TYPE.CubicOutIn:
			return new EZAnimation.Interpolator(EZAnimation.cubicOutIn);
		case EZAnimation.EASING_TYPE.ElasticIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticIn);
		case EZAnimation.EASING_TYPE.ElasticOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticOut);
		case EZAnimation.EASING_TYPE.ElasticInOut:
			return new EZAnimation.Interpolator(EZAnimation.elasticInOut);
		case EZAnimation.EASING_TYPE.ElasticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.elasticOutIn);
		case EZAnimation.EASING_TYPE.ExponentialIn:
			return new EZAnimation.Interpolator(EZAnimation.expIn);
		case EZAnimation.EASING_TYPE.ExponentialOut:
			return new EZAnimation.Interpolator(EZAnimation.expOut);
		case EZAnimation.EASING_TYPE.ExponentialInOut:
			return new EZAnimation.Interpolator(EZAnimation.expInOut);
		case EZAnimation.EASING_TYPE.ExponentialOutIn:
			return new EZAnimation.Interpolator(EZAnimation.expOutIn);
		case EZAnimation.EASING_TYPE.QuadraticIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticIn);
		case EZAnimation.EASING_TYPE.QuadraticOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOut);
		case EZAnimation.EASING_TYPE.QuadraticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quadraticInOut);
		case EZAnimation.EASING_TYPE.QuadraticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quadraticOutIn);
		case EZAnimation.EASING_TYPE.QuarticIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticIn);
		case EZAnimation.EASING_TYPE.QuarticOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticOut);
		case EZAnimation.EASING_TYPE.QuarticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quarticInOut);
		case EZAnimation.EASING_TYPE.QuarticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quarticOutIn);
		case EZAnimation.EASING_TYPE.QuinticIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticIn);
		case EZAnimation.EASING_TYPE.QuinticOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticOut);
		case EZAnimation.EASING_TYPE.QuinticInOut:
			return new EZAnimation.Interpolator(EZAnimation.quinticInOut);
		case EZAnimation.EASING_TYPE.QuinticOutIn:
			return new EZAnimation.Interpolator(EZAnimation.quinticOutIn);
		case EZAnimation.EASING_TYPE.SinusoidalIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusIn);
		case EZAnimation.EASING_TYPE.SinusoidalOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusOut);
		case EZAnimation.EASING_TYPE.SinusoidalInOut:
			return new EZAnimation.Interpolator(EZAnimation.sinusInOut);
		case EZAnimation.EASING_TYPE.SinusoidalOutIn:
			return new EZAnimation.Interpolator(EZAnimation.sinusOutIn);
		case EZAnimation.EASING_TYPE.Spring:
			return new EZAnimation.Interpolator(EZAnimation.spring);
		default:
			return new EZAnimation.Interpolator(EZAnimation.linear);
		}
	}

	// Token: 0x17000767 RID: 1895
	// (get) Token: 0x06002BD6 RID: 11222 RVA: 0x000B034C File Offset: 0x000AE54C
	// (set) Token: 0x06002BD7 RID: 11223 RVA: 0x000B0354 File Offset: 0x000AE554
	public EZAnimation prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x17000768 RID: 1896
	// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000B0360 File Offset: 0x000AE560
	// (set) Token: 0x06002BD9 RID: 11225 RVA: 0x000B0368 File Offset: 0x000AE568
	public EZAnimation next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x04001A32 RID: 6706
	public EZAnimation.ANIM_TYPE type;

	// Token: 0x04001A33 RID: 6707
	public bool pingPong = true;

	// Token: 0x04001A34 RID: 6708
	public bool repeatDelay;

	// Token: 0x04001A35 RID: 6709
	public bool restartOnRepeat;

	// Token: 0x04001A36 RID: 6710
	public bool running;

	// Token: 0x04001A37 RID: 6711
	public bool paused;

	// Token: 0x04001A38 RID: 6712
	protected object data;

	// Token: 0x04001A39 RID: 6713
	protected EZAnimation.ANIM_MODE m_mode;

	// Token: 0x04001A3A RID: 6714
	protected float direction = 1f;

	// Token: 0x04001A3B RID: 6715
	protected float timeElapsed;

	// Token: 0x04001A3C RID: 6716
	protected float wait;

	// Token: 0x04001A3D RID: 6717
	protected float m_wait;

	// Token: 0x04001A3E RID: 6718
	protected float duration;

	// Token: 0x04001A3F RID: 6719
	protected float interval;

	// Token: 0x04001A40 RID: 6720
	protected EB.Action<EZAnimation> completedDelegate;

	// Token: 0x04001A41 RID: 6721
	protected EB.Action<EZAnimation> startDelegate;

	// Token: 0x04001A42 RID: 6722
	protected EZAnimation.Interpolator interpolator;

	// Token: 0x04001A43 RID: 6723
	protected EZAnimation m_prev;

	// Token: 0x04001A44 RID: 6724
	protected EZAnimation m_next;

	// Token: 0x02000613 RID: 1555
	public enum ANIM_TYPE
	{
		// Token: 0x04001A46 RID: 6726
		AnimClip,
		// Token: 0x04001A47 RID: 6727
		FadeSprite,
		// Token: 0x04001A48 RID: 6728
		FadeMaterial,
		// Token: 0x04001A49 RID: 6729
		FadeText,
		// Token: 0x04001A4A RID: 6730
		Translate,
		// Token: 0x04001A4B RID: 6731
		PunchPosition,
		// Token: 0x04001A4C RID: 6732
		Crash,
		// Token: 0x04001A4D RID: 6733
		SmoothCrash,
		// Token: 0x04001A4E RID: 6734
		Shake,
		// Token: 0x04001A4F RID: 6735
		Scale,
		// Token: 0x04001A50 RID: 6736
		PunchScale,
		// Token: 0x04001A51 RID: 6737
		Rotate,
		// Token: 0x04001A52 RID: 6738
		PunchRotation,
		// Token: 0x04001A53 RID: 6739
		ShakeRotation,
		// Token: 0x04001A54 RID: 6740
		CrashRotation,
		// Token: 0x04001A55 RID: 6741
		FadeAudio,
		// Token: 0x04001A56 RID: 6742
		TuneAudio
	}

	// Token: 0x02000614 RID: 1556
	public enum ANIM_MODE
	{
		// Token: 0x04001A58 RID: 6744
		By,
		// Token: 0x04001A59 RID: 6745
		To,
		// Token: 0x04001A5A RID: 6746
		FromTo
	}

	// Token: 0x02000615 RID: 1557
	public enum EASING_TYPE
	{
		// Token: 0x04001A5C RID: 6748
		Linear,
		// Token: 0x04001A5D RID: 6749
		BackIn,
		// Token: 0x04001A5E RID: 6750
		BackOut,
		// Token: 0x04001A5F RID: 6751
		BackInOut,
		// Token: 0x04001A60 RID: 6752
		BackOutIn,
		// Token: 0x04001A61 RID: 6753
		BounceIn,
		// Token: 0x04001A62 RID: 6754
		BounceOut,
		// Token: 0x04001A63 RID: 6755
		BounceInOut,
		// Token: 0x04001A64 RID: 6756
		BounceOutIn,
		// Token: 0x04001A65 RID: 6757
		CircularIn,
		// Token: 0x04001A66 RID: 6758
		CircularOut,
		// Token: 0x04001A67 RID: 6759
		CircularInOut,
		// Token: 0x04001A68 RID: 6760
		CircularOutIn,
		// Token: 0x04001A69 RID: 6761
		CubicIn,
		// Token: 0x04001A6A RID: 6762
		CubicOut,
		// Token: 0x04001A6B RID: 6763
		CubicInOut,
		// Token: 0x04001A6C RID: 6764
		CubicOutIn,
		// Token: 0x04001A6D RID: 6765
		ElasticIn,
		// Token: 0x04001A6E RID: 6766
		ElasticOut,
		// Token: 0x04001A6F RID: 6767
		ElasticInOut,
		// Token: 0x04001A70 RID: 6768
		ElasticOutIn,
		// Token: 0x04001A71 RID: 6769
		ExponentialIn,
		// Token: 0x04001A72 RID: 6770
		ExponentialOut,
		// Token: 0x04001A73 RID: 6771
		ExponentialInOut,
		// Token: 0x04001A74 RID: 6772
		ExponentialOutIn,
		// Token: 0x04001A75 RID: 6773
		QuadraticIn,
		// Token: 0x04001A76 RID: 6774
		QuadraticOut,
		// Token: 0x04001A77 RID: 6775
		QuadraticInOut,
		// Token: 0x04001A78 RID: 6776
		QuadraticOutIn,
		// Token: 0x04001A79 RID: 6777
		QuarticIn,
		// Token: 0x04001A7A RID: 6778
		QuarticOut,
		// Token: 0x04001A7B RID: 6779
		QuarticInOut,
		// Token: 0x04001A7C RID: 6780
		QuarticOutIn,
		// Token: 0x04001A7D RID: 6781
		QuinticIn,
		// Token: 0x04001A7E RID: 6782
		QuinticOut,
		// Token: 0x04001A7F RID: 6783
		QuinticInOut,
		// Token: 0x04001A80 RID: 6784
		QuinticOutIn,
		// Token: 0x04001A81 RID: 6785
		SinusoidalIn,
		// Token: 0x04001A82 RID: 6786
		SinusoidalOut,
		// Token: 0x04001A83 RID: 6787
		SinusoidalInOut,
		// Token: 0x04001A84 RID: 6788
		SinusoidalOutIn,
		// Token: 0x04001A85 RID: 6789
		Spring
	}

	// Token: 0x02000937 RID: 2359
	// (Invoke) Token: 0x06003CAD RID: 15533
	public delegate float Interpolator(float time, float start, float delta, float duration);
}
