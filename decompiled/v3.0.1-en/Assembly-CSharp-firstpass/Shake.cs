using System;
using EB;
using UnityEngine;

// Token: 0x0200061E RID: 1566
public class Shake : EZAnimation
{
	// Token: 0x06002C27 RID: 11303 RVA: 0x000B217C File Offset: 0x000B037C
	public Shake()
	{
		this.type = EZAnimation.ANIM_TYPE.Shake;
		this.pingPong = false;
	}

	// Token: 0x06002C28 RID: 11304 RVA: 0x000B2194 File Offset: 0x000B0394
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C29 RID: 11305 RVA: 0x000B219C File Offset: 0x000B039C
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06002C2A RID: 11306 RVA: 0x000B21D4 File Offset: 0x000B03D4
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06002C2B RID: 11307 RVA: 0x000B22AC File Offset: 0x000B04AC
	public static Shake Do(GameObject sub, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		Shake shake = (Shake)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Shake);
		shake.Start(sub, mag, oscill, dur, delay, startDel, del);
		return shake;
	}

	// Token: 0x06002C2C RID: 11308 RVA: 0x000B22DC File Offset: 0x000B04DC
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.floatVal, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x000B234C File Offset: 0x000B054C
	public void Start(GameObject sub, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x000B2378 File Offset: 0x000B0578
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, float oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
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
		if (oscill < 0f)
		{
			oscill = UnityEngine.Random.Range(1f, -oscill);
		}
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

	// Token: 0x04001ABC RID: 6844
	protected const float PIx2 = 6.2831855f;

	// Token: 0x04001ABD RID: 6845
	protected Vector3 start;

	// Token: 0x04001ABE RID: 6846
	protected Vector3 magnitude;

	// Token: 0x04001ABF RID: 6847
	protected float oscillations;

	// Token: 0x04001AC0 RID: 6848
	protected GameObject subject;

	// Token: 0x04001AC1 RID: 6849
	protected Transform subTrans;

	// Token: 0x04001AC2 RID: 6850
	protected Vector3 temp;

	// Token: 0x04001AC3 RID: 6851
	protected float factor;
}
