using System;
using EB;
using UnityEngine;

// Token: 0x02000621 RID: 1569
public class RunAnimClip : EZAnimation
{
	// Token: 0x06002C3F RID: 11327 RVA: 0x000B2AF8 File Offset: 0x000B0CF8
	public RunAnimClip()
	{
		this.type = EZAnimation.ANIM_TYPE.AnimClip;
		this.pingPong = false;
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x000B2B18 File Offset: 0x000B0D18
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x000B2B20 File Offset: 0x000B0D20
	public override bool Step(float timeDelta)
	{
		if (this.subject == null || this.subject.GetComponent<Animation>() == null)
		{
			this._end();
			return false;
		}
		if (this.wait > 0f)
		{
			this.wait -= timeDelta;
			if (this.wait >= 0f)
			{
				return true;
			}
			timeDelta -= timeDelta + this.wait;
		}
		if (!this.playedYet)
		{
			if (this.duration == 0f && this.blending == 0f)
			{
				this.subject.GetComponent<Animation>().Play(this.m_clip);
			}
			else
			{
				this.subject.GetComponent<Animation>().Blend(this.m_clip, this.blending, this.duration);
			}
			this.playedYet = true;
			return true;
		}
		AnimationState animationState = this.subject.GetComponent<Animation>()[this.m_clip];
		if (animationState == null || !animationState.enabled || animationState.normalizedTime >= 0.99f)
		{
			this._end();
			return false;
		}
		return true;
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x000B2C58 File Offset: 0x000B0E58
	protected override void DoAnim()
	{
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x000B2C5C File Offset: 0x000B0E5C
	public static RunAnimClip Do(GameObject sub, string clip, float blend, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		RunAnimClip runAnimClip = (RunAnimClip)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.AnimClip);
		runAnimClip.Start(sub, clip, blend, dur, delay, startDel, del);
		return runAnimClip;
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x000B2C8C File Offset: 0x000B0E8C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		if (sub == null || sub.GetComponent<Animation>() == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, parms.strVal, parms.floatVal, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x000B2D10 File Offset: 0x000B0F10
	public void Start(GameObject sub, string clip, float blend, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		if (sub == null || sub.GetComponent<Animation>() == null)
		{
			return;
		}
		this.playedYet = false;
		this.subject = sub;
		this.m_clip = clip;
		this.blending = blend;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04001AD5 RID: 6869
	protected GameObject subject;

	// Token: 0x04001AD6 RID: 6870
	protected string m_clip;

	// Token: 0x04001AD7 RID: 6871
	protected bool waitForClip = true;

	// Token: 0x04001AD8 RID: 6872
	protected bool playedYet;

	// Token: 0x04001AD9 RID: 6873
	protected float blending;
}
