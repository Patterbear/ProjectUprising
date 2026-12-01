using System;
using EB;
using UnityEngine;

// Token: 0x0200061B RID: 1563
public class PunchRotation : EZAnimation
{
	// Token: 0x06002C0F RID: 11279 RVA: 0x000B1750 File Offset: 0x000AF950
	public PunchRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchRotation;
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x000B1760 File Offset: 0x000AF960
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x000B1768 File Offset: 0x000AF968
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x000B17A0 File Offset: 0x000AF9A0
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = this.timeElapsed / this.interval;
		this.temp.x = this.start.x + EZAnimation.punch(this.magnitude.x, this.factor);
		this.temp.y = this.start.y + EZAnimation.punch(this.magnitude.y, this.factor);
		this.temp.z = this.start.z + EZAnimation.punch(this.magnitude.z, this.factor);
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x000B1878 File Offset: 0x000AFA78
	public static PunchRotation Do(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		PunchRotation punchRotation = (PunchRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchRotation);
		punchRotation.Start(sub, mag, dur, delay, startDel, del);
		return punchRotation;
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x000B18A8 File Offset: 0x000AFAA8
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x000B1910 File Offset: 0x000AFB10
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, dur, delay, startDel, del);
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x000B1938 File Offset: 0x000AFB38
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
		if (mag.x < 0f)
		{
			mag.x = UnityEngine.Random.Range(1f, -mag.x);
		}
		if (mag.y < 0f)
		{
			mag.y = UnityEngine.Random.Range(1f, -mag.y);
		}
		if (mag.z < 0f)
		{
			mag.z = UnityEngine.Random.Range(1f, -mag.z);
		}
		this.magnitude = mag;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04001AA6 RID: 6822
	protected Vector3 start;

	// Token: 0x04001AA7 RID: 6823
	protected Vector3 magnitude;

	// Token: 0x04001AA8 RID: 6824
	protected GameObject subject;

	// Token: 0x04001AA9 RID: 6825
	protected Transform subTrans;

	// Token: 0x04001AAA RID: 6826
	protected Vector3 temp;

	// Token: 0x04001AAB RID: 6827
	protected float factor;
}
