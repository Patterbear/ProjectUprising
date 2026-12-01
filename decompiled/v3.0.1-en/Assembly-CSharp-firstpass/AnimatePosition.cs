using System;
using EB;
using UnityEngine;

// Token: 0x02000617 RID: 1559
public class AnimatePosition : EZAnimation
{
	// Token: 0x06002BE5 RID: 11237 RVA: 0x000B07D0 File Offset: 0x000AE9D0
	public AnimatePosition()
	{
		this.type = EZAnimation.ANIM_TYPE.Translate;
	}

	// Token: 0x06002BE6 RID: 11238 RVA: 0x000B07E0 File Offset: 0x000AE9E0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002BE7 RID: 11239 RVA: 0x000B07E8 File Offset: 0x000AE9E8
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.end;
		}
		base._end();
	}

	// Token: 0x06002BE8 RID: 11240 RVA: 0x000B0820 File Offset: 0x000AEA20
	protected override void LoopReset()
	{
		if (base.Mode == EZAnimation.ANIM_MODE.By && !this.restartOnRepeat)
		{
			this.start = this.end;
			this.end = this.start + this.delta;
		}
	}

	// Token: 0x06002BE9 RID: 11241 RVA: 0x000B085C File Offset: 0x000AEA5C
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06002BEA RID: 11242 RVA: 0x000B093C File Offset: 0x000AEB3C
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06002BEB RID: 11243 RVA: 0x000B0970 File Offset: 0x000AEB70
	public static AnimatePosition Do(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06002BEC RID: 11244 RVA: 0x000B09A4 File Offset: 0x000AEBA4
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 begin, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, begin, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06002BED RID: 11245 RVA: 0x000B09E0 File Offset: 0x000AEBE0
	public static AnimatePosition DoRT(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		AnimatePosition animatePosition = (AnimatePosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Translate);
		animatePosition.isRT = true;
		animatePosition.Start(sub, mode, dest, interp, dur, delay, startDel, del);
		return animatePosition;
	}

	// Token: 0x06002BEE RID: 11246 RVA: 0x000B0A18 File Offset: 0x000AEC18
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
			this.Start(sub, parms.mode, sub.transform.localPosition, parms.vec, EZAnimation.GetInterpolator(parms.easing), parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		}
		return true;
	}

	// Token: 0x06002BEF RID: 11247 RVA: 0x000B0AE4 File Offset: 0x000AECE4
	public void Start(GameObject sub, EZAnimation.ANIM_MODE mode, Vector3 dest, EZAnimation.Interpolator interp, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, mode, sub.transform.localPosition, dest, interp, dur, delay, startDel, del);
	}

	// Token: 0x06002BF0 RID: 11248 RVA: 0x000B0B10 File Offset: 0x000AED10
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
			this.subTrans.localPosition = this.start;
		}
	}

	// Token: 0x06002BF1 RID: 11249 RVA: 0x000B0C08 File Offset: 0x000AEE08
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

	// Token: 0x04001A8C RID: 6796
	protected Vector3 start;

	// Token: 0x04001A8D RID: 6797
	protected Vector3 delta;

	// Token: 0x04001A8E RID: 6798
	protected Vector3 end;

	// Token: 0x04001A8F RID: 6799
	protected GameObject subject;

	// Token: 0x04001A90 RID: 6800
	protected Transform subTrans;

	// Token: 0x04001A91 RID: 6801
	protected Vector3 temp;

	// Token: 0x04001A92 RID: 6802
	protected bool isRT;
}
