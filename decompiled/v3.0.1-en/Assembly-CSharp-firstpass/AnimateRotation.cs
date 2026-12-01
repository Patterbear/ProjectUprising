using System;
using EB;
using UnityEngine;

// Token: 0x02000616 RID: 1558
public class AnimateRotation : EZAnimation
{
	// Token: 0x06002BDA RID: 11226 RVA: 0x000B0374 File Offset: 0x000AE574
	public AnimateRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.Rotate;
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x000B0384 File Offset: 0x000AE584
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x000B038C File Offset: 0x000AE58C
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.end;
		}
		base._end();
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x000B03C4 File Offset: 0x000AE5C4
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x000B0400 File Offset: 0x000AE600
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
		this.subTrans.localEulerAngles = this.temp;
	}

	// Token: 0x06002BDF RID: 11231 RVA: 0x000B04E0 File Offset: 0x000AE6E0
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x06002BE0 RID: 11232 RVA: 0x000B0514 File Offset: 0x000AE714
	public static AnimateRotation Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimateRotation animateRotation = (AnimateRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Rotate);
		animateRotation.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animateRotation;
	}

	// Token: 0x06002BE1 RID: 11233 RVA: 0x000B0548 File Offset: 0x000AE748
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
			this.Start(sub, parms.mode, sub.transform.localEulerAngles, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06002BE2 RID: 11234 RVA: 0x000B0614 File Offset: 0x000AE814
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localEulerAngles, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06002BE3 RID: 11235 RVA: 0x000B0640 File Offset: 0x000AE840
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
			this.delta = dest;
		}
		else
		{
			this.delta = new Vector3(dest.x - this.start.x, dest.y - this.start.y, dest.z - this.start.z);
		}
		this.end = this.start + this.delta;
		this.interpolator = interp;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
		if (mode == EZAnimation.ANIM_MODE.FromTo && delay == 0f)
		{
			this.subTrans.localEulerAngles = this.start;
		}
	}

	// Token: 0x06002BE4 RID: 11236 RVA: 0x000B074C File Offset: 0x000AE94C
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
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04001A86 RID: 6790
	protected Vector3 start;

	// Token: 0x04001A87 RID: 6791
	protected Vector3 delta;

	// Token: 0x04001A88 RID: 6792
	protected Vector3 end;

	// Token: 0x04001A89 RID: 6793
	protected GameObject subject;

	// Token: 0x04001A8A RID: 6794
	protected Transform subTrans;

	// Token: 0x04001A8B RID: 6795
	protected Vector3 temp;
}
