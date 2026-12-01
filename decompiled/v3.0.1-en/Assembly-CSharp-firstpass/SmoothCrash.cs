using System;
using EB;
using UnityEngine;

// Token: 0x0200061D RID: 1565
public class SmoothCrash : EZAnimation
{
	// Token: 0x06002C1F RID: 11295 RVA: 0x000B1DA8 File Offset: 0x000AFFA8
	public SmoothCrash()
	{
		this.type = EZAnimation.ANIM_TYPE.SmoothCrash;
		this.pingPong = false;
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x000B1DC0 File Offset: 0x000AFFC0
	public override object GetSubject()
	{
		return this.subject;
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x000B1DC8 File Offset: 0x000AFFC8
	public override void _end()
	{
		if (this.subTrans != null)
		{
			this.subTrans.localPosition = this.start;
		}
		base._end();
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x000B1E00 File Offset: 0x000B0000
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
		this.subTrans.localPosition = this.temp;
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x000B1F30 File Offset: 0x000B0130
	public static SmoothCrash Do(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		SmoothCrash smoothCrash = (SmoothCrash)EZAnimator.instance.GetAnimation(EZAnimation.ANIM_TYPE.SmoothCrash);
		smoothCrash.Start(sub, mag, oscill, dur, delay, startDel, del);
		return smoothCrash;
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x000B1F60 File Offset: 0x000B0160
	public override bool Start(GameObject sub, AnimParams parms)
	{
		this.pingPong = parms.pingPong;
		this.restartOnRepeat = parms.restartOnRepeat;
		this.repeatDelay = parms.repeatDelay;
		this.Start(sub, sub.transform.localPosition, parms.vec, parms.vec2, parms.duration, parms.delay, null, new EB.Action<EZAnimation>(parms.transition.OnAnimEnd));
		return true;
	}

	// Token: 0x06002C25 RID: 11301 RVA: 0x000B1FD0 File Offset: 0x000B01D0
	public void Start(GameObject sub, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
	{
		this.Start(sub, sub.transform.localPosition, mag, oscill, dur, delay, startDel, del);
	}

	// Token: 0x06002C26 RID: 11302 RVA: 0x000B1FFC File Offset: 0x000B01FC
	public void Start(GameObject sub, Vector3 begin, Vector3 mag, Vector3 oscill, float dur, float delay, EB.Action<EZAnimation> startDel, EB.Action<EZAnimation> del)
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
		this.oscillations = oscill;
		this.m_mode = EZAnimation.ANIM_MODE.By;
		this.duration = dur;
		this.m_wait = delay;
		this.completedDelegate = del;
		this.startDelegate = startDel;
		base.StartCommon();
		EZAnimator.instance.AddAnimation(this);
	}

	// Token: 0x04001AB3 RID: 6835
	protected const float PIx2 = 6.2831855f;

	// Token: 0x04001AB4 RID: 6836
	protected Vector3 start;

	// Token: 0x04001AB5 RID: 6837
	protected Vector3 magnitude;

	// Token: 0x04001AB6 RID: 6838
	protected Vector3 oscillations;

	// Token: 0x04001AB7 RID: 6839
	protected GameObject subject;

	// Token: 0x04001AB8 RID: 6840
	protected Transform subTrans;

	// Token: 0x04001AB9 RID: 6841
	protected Vector3 temp;

	// Token: 0x04001ABA RID: 6842
	protected float factor;

	// Token: 0x04001ABB RID: 6843
	protected float invFactor;
}
