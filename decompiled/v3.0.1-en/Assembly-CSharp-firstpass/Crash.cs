using System;
using EB;
using UnityEngine;

// Token: 0x0200061C RID: 1564
public class Crash : EZAnimation
{
	// Token: 0x06002C17 RID: 11287 RVA: 0x000B1A34 File Offset: 0x000AFC34
	public Crash()
	{
		this.type = EZAnimation.ANIM_TYPE.Crash;
		this.pingPong = false;
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x000B1A4C File Offset: 0x000AFC4C
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x000B1A54 File Offset: 0x000AFC54
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x000B1A8C File Offset: 0x000AFC8C
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = this.timeElapsed / this.interval;
		this.tempMag.x = this.magnitude.x - this.factor * this.magnitude.x;
		this.tempMag.y = this.magnitude.y - this.factor * this.magnitude.y;
		this.tempMag.z = this.magnitude.z - this.factor * this.magnitude.z;
		this.temp.x = this.start.x + UnityEngine.Random.Range(-this.tempMag.x, this.tempMag.x);
		this.temp.y = this.start.y + UnityEngine.Random.Range(-this.tempMag.y, this.tempMag.y);
		this.temp.z = this.start.z + UnityEngine.Random.Range(-this.tempMag.z, this.tempMag.z);
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x000B1BEC File Offset: 0x000AFDEC
	public static Crash Do(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		Crash crash = (Crash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.Crash);
		crash.Start(sub, mag, dur, delay, startDel, del);
		return crash;
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x000B1C1C File Offset: 0x000AFE1C
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x000B1C84 File Offset: 0x000AFE84
	public void Start(GameObject sub, Vector3 mag, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, dur, delay, startDel, del);
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x000B1CAC File Offset: 0x000AFEAC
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

	// Token: 0x04001AAC RID: 6828
	protected Vector3 start;

	// Token: 0x04001AAD RID: 6829
	protected Vector3 magnitude;

	// Token: 0x04001AAE RID: 6830
	protected GameObject subject;

	// Token: 0x04001AAF RID: 6831
	protected Transform subTrans;

	// Token: 0x04001AB0 RID: 6832
	protected Vector3 tempMag;

	// Token: 0x04001AB1 RID: 6833
	protected Vector3 temp;

	// Token: 0x04001AB2 RID: 6834
	protected float factor;
}
