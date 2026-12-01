using System;
using UnityEngine;

// Token: 0x0200033D RID: 829
public class RotationController : BaseComponent
{
	// Token: 0x170003EF RID: 1007
	// (get) Token: 0x06001CAA RID: 7338 RVA: 0x000C0A1C File Offset: 0x000BEC1C
	public float AngularSpeed
	{
		get
		{
			float num = 1f;
			SpeedRotationOverrideData speedRotationOverrideData = this._rotationOverrideData as SpeedRotationOverrideData;
			if (speedRotationOverrideData != null)
			{
				return speedRotationOverrideData.GetSpeedDegreesPerFrame();
			}
			if (null != this._statsComp)
			{
				num = this._statsComp.RotationSpeedMultipler.Value;
			}
			else if (null != this._charComp && null != this._charComp.Model)
			{
				num = this._charComp.Model.angularSpeedMultipler;
			}
			return this._locomotionComp.MaxSpeed * num;
		}
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x000C0AB4 File Offset: 0x000BECB4
	public void SetRotationOverride(RotationOverrideData rotationData)
	{
		this._rotationOverrideData = rotationData;
	}

	// Token: 0x06001CAC RID: 7340 RVA: 0x000C0AC0 File Offset: 0x000BECC0
	public bool IsBeingExclusivlyRotated()
	{
		return this._isAlreadyBeingRotated;
	}

	// Token: 0x06001CAD RID: 7341 RVA: 0x000C0AC8 File Offset: 0x000BECC8
	public void ExclusivelyRotate(bool exclusive)
	{
		this._isAlreadyBeingRotated = exclusive;
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x000C0AD4 File Offset: 0x000BECD4
	public void StartLookingAtPosition(Vector3? lookAt, RotationController.eRemovalStratagy stratagy = RotationController.eRemovalStratagy.OnAlignment)
	{
		if (this.IsBeingExclusivlyRotated())
		{
			return;
		}
		this._startingTime = Time.time;
		this._startingRotation = base.transform.rotation;
		this._removalStratagy = stratagy;
		this._lookAtPosition = lookAt;
	}

	// Token: 0x06001CAF RID: 7343 RVA: 0x000C0B18 File Offset: 0x000BED18
	public void UpdateLookAtPosition(Vector3? lookAt, RotationController.eRemovalStratagy stratagy = RotationController.eRemovalStratagy.OnAlignment)
	{
		if (this.IsBeingExclusivlyRotated())
		{
			return;
		}
		this._removalStratagy = stratagy;
		this._lookAtPosition = lookAt;
	}

	// Token: 0x06001CB0 RID: 7344 RVA: 0x000C0B34 File Offset: 0x000BED34
	private void Awake()
	{
		this.CacheComps();
		this.SetRotationSpeedMultiplerBaseValue();
	}

	// Token: 0x06001CB1 RID: 7345 RVA: 0x000C0B44 File Offset: 0x000BED44
	private void CacheComps()
	{
		this._statsComp = base.GetComponent<StatsComponent>();
		this._charComp = base.GetComponent<CharacterComponent>();
		this._locomotionComp = base.GetComponent<LocomotionComponentAPP>();
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x000C0B78 File Offset: 0x000BED78
	public void OnSpawn()
	{
		this.SetRotationSpeedMultiplerBaseValue();
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x000C0B80 File Offset: 0x000BED80
	private void SetRotationSpeedMultiplerBaseValue()
	{
		if (null != this._statsComp && null != this._charComp && null != this._charComp.Model)
		{
			this._statsComp.RotationSpeedMultipler.BaseValue = this._charComp.Model.angularSpeedMultipler;
		}
	}

	// Token: 0x06001CB4 RID: 7348 RVA: 0x000C0BE8 File Offset: 0x000BEDE8
	private CameraLerp.LerpSmoothing GetRotationSmoothing()
	{
		if (this._rotationOverrideData != null)
		{
			return this._rotationOverrideData.smoothing;
		}
		return this.defaultSmoothingStyle;
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x000C0C08 File Offset: 0x000BEE08
	private float GetRotationTime()
	{
		TimeRotationOverrideData timeRotationOverrideData = this._rotationOverrideData as TimeRotationOverrideData;
		if (timeRotationOverrideData != null)
		{
			return timeRotationOverrideData.rotationTimeInSeconds;
		}
		return 1f;
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x000C0C34 File Offset: 0x000BEE34
	private bool IsCurrentlyUsingSpeedBasedRotation()
	{
		return null == this._rotationOverrideData as TimeRotationOverrideData;
	}

	// Token: 0x06001CB7 RID: 7351 RVA: 0x000C0C44 File Offset: 0x000BEE44
	private void Update()
	{
		Vector3? lookAtPosition = this._lookAtPosition;
		if (lookAtPosition != null)
		{
			bool flag = false;
			Vector3 dir = this._lookAtPosition.Value - base.transform.position;
			if (GameUtils.NormalizeXZ(ref dir))
			{
				base.transform.rotation = this.RotateTowards(dir, ref flag);
			}
			else
			{
				flag = true;
			}
			RotationController.eRemovalStratagy removalStratagy = this._removalStratagy;
			if (removalStratagy != RotationController.eRemovalStratagy.OneFrame)
			{
				if (removalStratagy != RotationController.eRemovalStratagy.OnAlignment)
				{
					Debug.LogError("RotationController.Update() : Unsupported _removalStratagy");
				}
				else if (flag)
				{
					this._lookAtPosition = null;
				}
			}
			else
			{
				this._lookAtPosition = null;
			}
		}
	}

	// Token: 0x06001CB8 RID: 7352 RVA: 0x000C0D04 File Offset: 0x000BEF04
	private Quaternion RotateTowards(Vector3 dir, ref bool isAligned)
	{
		dir.y = 0f;
		Quaternion toTarget = Quaternion.LookRotation(dir);
		Quaternion quaternion;
		if (this.IsCurrentlyUsingSpeedBasedRotation())
		{
			quaternion = this.SpeedBasedRotateTowards(toTarget, ref isAligned);
		}
		else
		{
			quaternion = this.TimeBasedRotateTowards(toTarget, ref isAligned);
		}
		Vector3 eulerAngles = quaternion.eulerAngles;
		eulerAngles.z = 0f;
		eulerAngles.x = 0f;
		return Quaternion.Euler(eulerAngles);
	}

	// Token: 0x06001CB9 RID: 7353 RVA: 0x000C0D6C File Offset: 0x000BEF6C
	private Quaternion TimeBasedRotateTowards(Quaternion toTarget, ref bool isAligned)
	{
		float num = Time.time - this._startingTime;
		float rotationTime = this.GetRotationTime();
		float num2 = (!GameUtils.IsVeryCloseToZero(rotationTime)) ? (num / rotationTime) : 1f;
		isAligned = (num2 >= 1f);
		num2 = GameUtils.SmoothMovement.CalculateMovement(num2, this.GetRotationSmoothing());
		return Quaternion.Slerp(this._startingRotation, toTarget, num2);
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x000C0DD0 File Offset: 0x000BEFD0
	private Quaternion SpeedBasedRotateTowards(Quaternion toTarget, ref bool isAligned)
	{
		isAligned = true;
		float num = Quaternion.Angle(base.transform.rotation, toTarget);
		Quaternion rotation = base.transform.rotation;
		if (num > 1f)
		{
			isAligned = false;
			switch (this.GetRotationSmoothing())
			{
			case CameraLerp.LerpSmoothing.linear:
				return Quaternion.RotateTowards(base.transform.rotation, toTarget, this.AngularSpeed);
			case CameraLerp.LerpSmoothing.fastSlow:
				return Quaternion.Slerp(base.transform.rotation, toTarget, this.AngularSpeed / 180f);
			}
			Debug.LogWarning("[RotationController] SpeedBasedRotateTowards() : unsupported speed based smoothing selected");
		}
		return rotation;
	}

	// Token: 0x04001679 RID: 5753
	public CameraLerp.LerpSmoothing defaultSmoothingStyle;

	// Token: 0x0400167A RID: 5754
	private RotationOverrideData _rotationOverrideData;

	// Token: 0x0400167B RID: 5755
	private Vector3? _lookAtPosition;

	// Token: 0x0400167C RID: 5756
	private RotationController.eRemovalStratagy _removalStratagy = RotationController.eRemovalStratagy.OnAlignment;

	// Token: 0x0400167D RID: 5757
	private bool _isAlreadyBeingRotated;

	// Token: 0x0400167E RID: 5758
	private StatsComponent _statsComp;

	// Token: 0x0400167F RID: 5759
	private CharacterComponent _charComp;

	// Token: 0x04001680 RID: 5760
	private LocomotionComponentAPP _locomotionComp;

	// Token: 0x04001681 RID: 5761
	private float _startingTime;

	// Token: 0x04001682 RID: 5762
	private Quaternion _startingRotation = Quaternion.identity;

	// Token: 0x0200033E RID: 830
	public enum eRemovalStratagy
	{
		// Token: 0x04001684 RID: 5764
		OneFrame,
		// Token: 0x04001685 RID: 5765
		OnAlignment
	}
}
