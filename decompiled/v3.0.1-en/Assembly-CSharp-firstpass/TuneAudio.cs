using System;
using EB;
using UnityEngine;

// Token: 0x02000623 RID: 1571
public class TuneAudio : EZAnimation
{
	// Token: 0x06002C50 RID: 11344 RVA: 0x000B30D8 File Offset: 0x000B12D8
	public TuneAudio()
	{
		this.type = EZAnimation.ANIM_TYPE.TuneAudio;
		this.pingPong = false;
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x000B30F0 File Offset: 0x000B12F0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C52 RID: 11346 RVA: 0x000B30F8 File Offset: 0x000B12F8
	public override void _end()
	{
		if (this.subject != null)
		{
			this.subject.volume = this.end;
		}
		base._end();
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x000B3130 File Offset: 0x000B1330
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x000B3168 File Offset: 0x000B1368
	protected override void DoAnim()
	{
		if (this.subject == null)
		{
			base._stop();
			return;
		}
		this.subject.pitch = this.interpolator(this.timeElapsed, this.start, this.delta, this.interval);
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x000B31BC File Offset: 0x000B13BC
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float begin, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, begin, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x06002C56 RID: 11350 RVA: 0x000B31F0 File Offset: 0x000B13F0
	public static TuneAudio Do(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		TuneAudio tuneAudio = (TuneAudio)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.TuneAudio);
		tuneAudio.Start(audio, mode, dest, interp, dur, delay, startDel, del);
		return tuneAudio;
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x000B3224 File Offset: 0x000B1424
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
			this.Start(this.subject, parms.mode, this.subject.pitch, parms.floatVal, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x000B3328 File Offset: 0x000B1528
	public void Start(AudioSource audio, EZAnimation.ANIM_MODE mode, float dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(audio, mode, audio.pitch, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06002C59 RID: 11353 RVA: 0x000B3350 File Offset: 0x000B1550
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
			this.subject.pitch = this.start;
		}
	}

	// Token: 0x04001ADE RID: 6878
	protected float start;

	// Token: 0x04001ADF RID: 6879
	protected AudioSource subject;

	// Token: 0x04001AE0 RID: 6880
	protected float delta;

	// Token: 0x04001AE1 RID: 6881
	protected float end;
}
