using System;
using EB;
using UnityEngine;

// Token: 0x0200061A RID: 1562
public class PunchScale : EZAnimation
{
	// Token: 0x06002C07 RID: 11271 RVA: 0x000B1474 File Offset: 0x000AF674
	public PunchScale()
	{
		this.type = EZAnimation.ANIM_TYPE.PunchScale;
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x000B1484 File Offset: 0x000AF684
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x000B148C File Offset: 0x000AF68C
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localScale = this.start;
		}
		base._end();
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x000B14C4 File Offset: 0x000AF6C4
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
		this.subTrans.localScale = this.temp;
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x000B1594 File Offset: 0x000AF794
	public static PunchScale Do(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		PunchScale punchScale = (PunchScale)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.PunchScale);
		punchScale.Start(sub, mag, dur, delay, startDel, del);
		return punchScale;
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x000B15C4 File Offset: 0x000AF7C4
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localScale, parms.vec, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x000B162C File Offset: 0x000AF82C
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localScale, mag, dur, delay, startDel, del);
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x000B1654 File Offset: 0x000AF854
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localScale = this.start;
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

	// Token: 0x04001AA0 RID: 6816
	protected Vector3 start;

	// Token: 0x04001AA1 RID: 6817
	protected Vector3 magnitude;

	// Token: 0x04001AA2 RID: 6818
	protected GameObject subject;

	// Token: 0x04001AA3 RID: 6819
	protected Transform subTrans;

	// Token: 0x04001AA4 RID: 6820
	protected Vector3 temp;

	// Token: 0x04001AA5 RID: 6821
	protected float factor;
}
