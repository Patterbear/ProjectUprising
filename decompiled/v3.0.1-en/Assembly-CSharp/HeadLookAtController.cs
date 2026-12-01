using System;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x020001FD RID: 509
[ExecuteInEditMode]
public class HeadLookAtController : MonoBehaviour
{
	// Token: 0x1700026F RID: 623
	// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00089C70 File Offset: 0x00087E70
	private float _angularSpeedInternal
	{
		get
		{
			if (this._lookAtAction != null && this._lookAtAction.overrideAngularSpeed)
			{
				return this._lookAtAction.angularSpeed;
			}
			return this.AngularSpeed;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00089CA0 File Offset: 0x00087EA0
	// (set) Token: 0x060011A4 RID: 4516 RVA: 0x00089CA8 File Offset: 0x00087EA8
	public bool EnableLookAt
	{
		get
		{
			return this._enableLookAt;
		}
		set
		{
			if (value != this._enableLookAt)
			{
				if (value)
				{
					this._willDisable = false;
					this._enableLookAt = true;
					this._lastRotation = Quaternion.identity;
					this.Optimized = this._enableLookAt;
				}
				else if (!this._willDisable)
				{
					this._willDisable = true;
				}
			}
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x060011A5 RID: 4517 RVA: 0x00089D04 File Offset: 0x00087F04
	// (set) Token: 0x060011A6 RID: 4518 RVA: 0x00089D0C File Offset: 0x00087F0C
	public bool Optimized
	{
		get
		{
			return this._enableAllTransforms;
		}
		set
		{
			if (value && !this._enableAllTransforms)
			{
				this._enableAllTransforms = true;
				AnimatorUtility.DeoptimizeTransformHierarchy(base.gameObject);
			}
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x060011A7 RID: 4519 RVA: 0x00089D34 File Offset: 0x00087F34
	private Animator animator
	{
		get
		{
			if (this._animator == null)
			{
				this._animator = base.GetComponentInChildren<Animator>();
			}
			return this._animator;
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00089D5C File Offset: 0x00087F5C
	private Transform neckTransform
	{
		get
		{
			if (this._neckTransform == null)
			{
				this._neckTransform = this._animator.transform.Find(eSkeletonBone.Neck.SkeletonPath());
			}
			return this._neckTransform;
		}
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x00089D94 File Offset: 0x00087F94
	public void SetHeadLookAtAction(DialogueActionHeadLookAt.HeadLookAtAction action)
	{
		this._lookAtAction = action;
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x00089DA0 File Offset: 0x00087FA0
	public void LateUpdate()
	{
		if (this._enableLookAt && this.animator != null && this.neckTransform != null)
		{
			Vector3 a;
			this.GetTargetPosition(out a);
			Quaternion a2 = (!(this._lastRotation == Quaternion.identity)) ? this._lastRotation : this.neckTransform.rotation;
			Quaternion b = (!this._willDisable && !(this._targetlookAtTransform == null)) ? Quaternion.LookRotation(a - this.neckTransform.position) : this.neckTransform.rotation;
			Quaternion rotation = Quaternion.Slerp(a2, b, this._angularSpeedInternal * Time.deltaTime);
			bool flag;
			float num;
			Quaternion quaternion = this.LimitAngles(out flag, out num, rotation);
			this.neckTransform.rotation = quaternion;
			this._lastRotation = quaternion;
			bool flag2 = this.AlignmentAngle > Quaternion.Angle(this.neckTransform.rotation, b);
			if (flag2 && this._willDisable)
			{
				this._enableLookAt = false;
			}
		}
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x00089EBC File Offset: 0x000880BC
	public Quaternion LimitAngles(out bool clamped, out float deltaYaw, Quaternion rotation)
	{
		bool flag = false;
		Quaternion lhs = rotation * Quaternion.Inverse(base.transform.rotation);
		Vector3 eulerAngles = lhs.eulerAngles;
		eulerAngles.y = this.ClampAngle(eulerAngles.y, 360f - this.headTurnLimit, this.headTurnLimit, out clamped);
		deltaYaw = Mathf.Abs(lhs.eulerAngles.y - eulerAngles.y);
		eulerAngles.x = this.ClampAngle(eulerAngles.x, 360f - this.headNodLimit, this.headNodLimit, out flag);
		lhs.eulerAngles = eulerAngles;
		return lhs * base.transform.rotation;
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x00089F74 File Offset: 0x00088174
	private bool GetTargetPosition(out Vector3 targetPosition)
	{
		targetPosition = Vector3.zero;
		if (this._enableLookAt && this.animator != null && this.neckTransform != null)
		{
			targetPosition = ((!(this._targetlookAtTransform != null)) ? Vector3.zero : (this._targetlookAtTransform.position + this._headLookAtTargetOffset));
			return true;
		}
		return false;
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x00089FF4 File Offset: 0x000881F4
	private float ClampAngle(float value, float min, float max, out bool clamped)
	{
		clamped = false;
		float num = value;
		if (num < min && num > max)
		{
			if (num > 180f)
			{
				num = min;
			}
			else
			{
				num = max;
			}
			clamped = true;
		}
		return num;
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0008A030 File Offset: 0x00088230
	public void SetLookAtTarget(Transform target, [Optional] Vector3 offset)
	{
		this._targetlookAtTransform = target;
		this._headLookAtTargetOffset = offset;
	}

	// Token: 0x04000DD8 RID: 3544
	public float AlignmentAngle = 1f;

	// Token: 0x04000DD9 RID: 3545
	public float AngularSpeed = 6.5f;

	// Token: 0x04000DDA RID: 3546
	public float headNodLimit = 30f;

	// Token: 0x04000DDB RID: 3547
	public float headTurnLimit = 70f;

	// Token: 0x04000DDC RID: 3548
	private bool _willDisable;

	// Token: 0x04000DDD RID: 3549
	private bool _enableLookAt;

	// Token: 0x04000DDE RID: 3550
	private bool _enableAllTransforms;

	// Token: 0x04000DDF RID: 3551
	private Quaternion _lastRotation = Quaternion.identity;

	// Token: 0x04000DE0 RID: 3552
	private Animator _animator;

	// Token: 0x04000DE1 RID: 3553
	private Transform _neckTransform;

	// Token: 0x04000DE2 RID: 3554
	private Transform _targetlookAtTransform;

	// Token: 0x04000DE3 RID: 3555
	private Vector3 _headLookAtTargetOffset;

	// Token: 0x04000DE4 RID: 3556
	private DialogueActionHeadLookAt.HeadLookAtAction _lookAtAction;
}
