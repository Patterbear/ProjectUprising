using System;
using EB;
using UnityEngine;

// Token: 0x02000618 RID: 1560
public class AnimateScale : EZAnimation
{
	// Token: 0x06002BF2 RID: 11250 RVA: 0x000B0CA8 File Offset: 0x000AEEA8
	public AnimateScale()
	{
		this.type = EZAnimation.ANIM_TYPE.Scale;
	}

	// Token: 0x06002BF3 RID: 11251 RVA: 0x000B0CB8 File Offset: 0x000AEEB8
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002BF4 RID: 11252 RVA: 0x000B0CC0 File Offset: 0x000AEEC0
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.end;
		}
		base._end();
	}

	// Token: 0x06002BF5 RID: 11253 RVA: 0x000B0CF8 File Offset: 0x000AEEF8
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x000B0D34 File Offset: 0x000AEF34
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.temp.x = this.interpolator(this.timeElapsed, this.start.x, this.delta.x, this.interval);
		this.temp.y = this.interpolator(this.timeElapsed, this.start.y, this.delta.y, this.interval);
		this.temp.z = this.interpolator(this.timeElapsed, this.start.z, this.delta.z, this.interval);
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x000B0E14 File Offset: 0x000AF014
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x000B0E48 File Offset: 0x000AF048
	public static AnimateScale Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x000B0E7C File Offset: 0x000AF07C
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06002BFA RID: 11258 RVA: 0x000B0EB8 File Offset: 0x000AF0B8
	public static AnimateScale DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateScale animateScale = (AnimateScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Scale);
		animateScale.isRT = true;
		animateScale.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateScale;
	}

	// Token: 0x06002BFB RID: 11259 RVA: 0x000B0EF4 File Offset: 0x000AF0F4
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		if (parms.mode == EZAnimation.ANIM_MODE.FromTo)
		{
			this.Start(sub, parms.mode, parms.vec, parms.vec2, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		else
		{
			this.Start(sub, parms.mode, sub.transform.localScale, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06002BFC RID: 11260 RVA: 0x000B0FC0 File Offset: 0x000AF1C0
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localScale, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06002BFD RID: 11261 RVA: 0x000B0FEC File Offset: 0x000AF1EC
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		if (sub == null)
		{
			return;
		}
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.m_mode = mode;
		if (mode == EZAnimation.ANIM_MODE.By)
		{
			this.delta = Vector3.Scale(this.start, dest) - this.start;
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
		if (this.isRT)
		{
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localScale = this.start;
		}
	}

	// Token: 0x06002BFE RID: 11262 RVA: 0x000B10F8 File Offset: 0x000AF2F8
	public void Start()
	{
		if (this.subject == null)
		{
			return;
		}
		this.direction = 1f;
		this.timeElapsed = 0f;
		this.wait = this.m_wait;
		if (this.m_mode == EZAnimation.ANIM_MODE.By)
		{
			this.start = this.subject.transform.localEulerAngles;
			this.end = this.start + this.delta;
		}
		if (this.isRT)
		{
			EZAnimator.instance.AddAnimation(this, true);
		}
		else
		{
			EZAnimator.instance.AddAnimation(this);
		}
	}

	// Token: 0x04001A93 RID: 6803
	protected Vector3 start;

	// Token: 0x04001A94 RID: 6804
	protected Vector3 delta;

	// Token: 0x04001A95 RID: 6805
	protected Vector3 end;

	// Token: 0x04001A96 RID: 6806
	protected GameObject subject;

	// Token: 0x04001A97 RID: 6807
	protected Transform subTrans;

	// Token: 0x04001A98 RID: 6808
	protected Vector3 temp;

	// Token: 0x04001A99 RID: 6809
	protected bool isRT;
}
