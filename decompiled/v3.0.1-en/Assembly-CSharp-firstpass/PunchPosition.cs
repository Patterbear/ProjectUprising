using System;
using EB;
using UnityEngine;

// Token: 0x02000619 RID: 1561
public class PunchPosition : EZAnimation
{
	// Token: 0x06002BFF RID: 11263 RVA: 0x000B1198 File Offset: 0x000AF398
	public PunchPosition()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchPosition;
	}

	// Token: 0x06002C00 RID: 11264 RVA: 0x000B11A8 File Offset: 0x000AF3A8
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C01 RID: 11265 RVA: 0x000B11B0 File Offset: 0x000AF3B0
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06002C02 RID: 11266 RVA: 0x000B11E8 File Offset: 0x000AF3E8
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06002C03 RID: 11267 RVA: 0x000B12B8 File Offset: 0x000AF4B8
	public static PunchPosition Do(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		PunchPosition punchPosition = (PunchPosition)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchPosition);
		punchPosition.Start(sub, mag, dur, delay, startDel, del);
		return punchPosition;
	}

	// Token: 0x06002C04 RID: 11268 RVA: 0x000B12E8 File Offset: 0x000AF4E8
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C05 RID: 11269 RVA: 0x000B1350 File Offset: 0x000AF550
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x000B1378 File Offset: 0x000AF578
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localPosition = this.start;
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

	// Token: 0x04001A9A RID: 6810
	protected Vector3 start;

	// Token: 0x04001A9B RID: 6811
	protected Vector3 magnitude;

	// Token: 0x04001A9C RID: 6812
	protected GameObject subject;

	// Token: 0x04001A9D RID: 6813
	protected Transform subTrans;

	// Token: 0x04001A9E RID: 6814
	protected Vector3 temp;

	// Token: 0x04001A9F RID: 6815
	protected float factor;
}
