using System;
using EB;
using UnityEngine;

// Token: 0x02000622 RID: 1570
public class FadeAudio : EZAnimation
{
	// Token: 0x06002C46 RID: 11334 RVA: 0x000B2D88 File Offset: 0x000B0F88
	public FadeAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.FadeAudio;
		this.pingPong = false;
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x000B2DA0 File Offset: 0x000B0FA0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x000B2DA8 File Offset: 0x000B0FA8
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x000B2DE0 File Offset: 0x000B0FE0
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x000B2E18 File Offset: 0x000B1018
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
			return;
		}
		this.subject.volume = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x000B2E6C File Offset: 0x000B106C
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x000B2EA0 File Offset: 0x000B10A0
	public static FadeAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		FadeAudio fadeAudio = (FadeAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.FadeAudio);
		fadeAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return fadeAudio;
	}

	// Token: 0x06002C4D RID: 11341 RVA: 0x000B2ED4 File Offset: 0x000B10D4
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.subject = (AudioSource)sub.GetComponent(typeof(AudioSource));
		if (this.subject == null)
		{
			return false;
		}
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(this.subject, parms.mode, parms.floatVal, parms.floatVal2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(this.subject, parms.mode, this.subject.volume, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06002C4E RID: 11342 RVA: 0x000B2FD8 File Offset: 0x000B11D8
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.volume, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x000B3000 File Offset: 0x000B1200
	public void Start(AudioSource sub, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = dest;
		}
		else
		{
			this.delta = dest - this.start;
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.Stop(this.subject, this.type, mode == EZAnimation.ANIM_MODE.By);
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subject.volume = this.start;
		}
	}

	// Token: 0x04001ADA RID: 6874
	protected float start;

	// Token: 0x04001ADB RID: 6875
	protected AudioSource subject;

	// Token: 0x04001ADC RID: 6876
	protected float delta;

	// Token: 0x04001ADD RID: 6877
	protected float end;
}
