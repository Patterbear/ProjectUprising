using System;
using EB;
using UnityEngine;

// Token: 0x02000620 RID: 1568
public class ShakeRotation : EZAnimation
{
	// Token: 0x06002C37 RID: 11319 RVA: 0x000B2874 File Offset: 0x000B0A74
	public ShakeRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.ShakeRotation;
		this.pingPong = false;
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x000B288C File Offset: 0x000B0A8C
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x000B2894 File Offset: 0x000B0A94
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06002C3A RID: 11322 RVA: 0x000B28CC File Offset: 0x000B0ACC
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = Mathf.Sin(this.timeElapsed / this.interval * 6.2831855f * this.oscillations);
		this.temp.x = this.start.x + this.factor * this.magnitude.x;
		this.temp.y = this.start.y + this.factor * this.magnitude.y;
		this.temp.z = this.start.z + this.factor * this.magnitude.z;
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x000B29A8 File Offset: 0x000B0BA8
	public static ShakeRotation Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		ShakeRotation shakeRotation = (ShakeRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.ShakeRotation);
		shakeRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shakeRotation;
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x000B29D8 File Offset: 0x000B0BD8
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x000B2A48 File Offset: 0x000B0C48
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x000B2A74 File Offset: 0x000B0C74
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.subject = sub;
		this.subTrans = this.subject.transform;
		this.start = begin;
		this.subTrans.localEulerAngles = this.start;
		this.magnitude = mag;
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04001ACD RID: 6861
	protected const float PIx2 = 6.2831855f;

	// Token: 0x04001ACE RID: 6862
	protected Vector3 start;

	// Token: 0x04001ACF RID: 6863
	protected Vector3 magnitude;

	// Token: 0x04001AD0 RID: 6864
	protected float oscillations;

	// Token: 0x04001AD1 RID: 6865
	protected GameObject subject;

	// Token: 0x04001AD2 RID: 6866
	protected Transform subTrans;

	// Token: 0x04001AD3 RID: 6867
	protected Vector3 temp;

	// Token: 0x04001AD4 RID: 6868
	protected float factor;
}
