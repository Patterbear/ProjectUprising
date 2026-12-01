using System;
using EB;
using UnityEngine;

// Token: 0x0200061F RID: 1567
public class CrashRotation : EZAnimation
{
	// Token: 0x06002C2F RID: 11311 RVA: 0x000B2498 File Offset: 0x000B0698
	public CrashRotation()
	{
		this.type = EZAnimation.ANIM_TYPE.CrashRotation;
		this.pingPong = false;
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x000B24B0 File Offset: 0x000B06B0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x000B24B8 File Offset: 0x000B06B8
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localEulerAngles = this.start;
		}
		base._end();
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x000B24F0 File Offset: 0x000B06F0
	protected override void DoAnim()
	{
		if (this.subTrans == null)
		{
			base._stop();
			return;
		}
		this.factor = this.timeElapsed / this.interval;
		this.invFactor = 1f - this.factor;
		this.factor *= 6.2831855f;
		this.temp.x = this.start.x + Mathf.Sin(this.factor * this.oscillations.x) * this.magnitude.x * this.invFactor;
		this.temp.y = this.start.y + Mathf.Sin(this.factor * this.oscillations.y) * this.magnitude.y * this.invFactor;
		this.temp.z = this.start.z + Mathf.Sin(this.factor * this.oscillations.z) * this.magnitude.z * this.invFactor;
		this.subTrans.localRotation = Quaternion.Euler(this.temp);
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x000B2628 File Offset: 0x000B0828
	public static CrashRotation Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		CrashRotation crashRotation = (CrashRotation)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.CrashRotation);
		crashRotation.Start(sub, mag, oscill, dur, delay, startDel, del);
		return crashRotation;
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x000B2658 File Offset: 0x000B0858
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localEulerAngles, parms.vec, parms.vec2, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x000B26C8 File Offset: 0x000B08C8
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localEulerAngles, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x000B26F4 File Offset: 0x000B08F4
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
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
		if (oscill.x < 0f)
		{
			oscill.x = UnityEngine.Random.Range(1f, -oscill.x);
		}
		if (oscill.y < 0f)
		{
			oscill.y = UnityEngine.Random.Range(1f, -oscill.y);
		}
		if (oscill.z < 0f)
		{
			oscill.z = UnityEngine.Random.Range(1f, -oscill.z);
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

	// Token: 0x04001AC4 RID: 6852
	protected const float PIx2 = 6.2831855f;

	// Token: 0x04001AC5 RID: 6853
	protected Vector3 start;

	// Token: 0x04001AC6 RID: 6854
	protected Vector3 magnitude;

	// Token: 0x04001AC7 RID: 6855
	protected Vector3 oscillations;

	// Token: 0x04001AC8 RID: 6856
	protected GameObject subject;

	// Token: 0x04001AC9 RID: 6857
	protected Transform subTrans;

	// Token: 0x04001ACA RID: 6858
	protected Vector3 temp;

	// Token: 0x04001ACB RID: 6859
	protected float factor;

	// Token: 0x04001ACC RID: 6860
	protected float invFactor;
}
