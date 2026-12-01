using System;
using UnityEngine;

// Token: 0x02000500 RID: 1280
public class EffectLeap : Effect
{
	// Token: 0x06002A27 RID: 10791 RVA: 0x000F7C50 File Offset: 0x000F5E50
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectLeapModel effectLeapModel = model as EffectLeapModel;
		this._waitTime = effectLeapModel.waitTime;
		this._trample = effectLeapModel.trample;
		this._trampleDistance = effectLeapModel.trampleDistance;
		this._leapOffset = effectLeapModel.leapOffset;
	}

	// Token: 0x06002A28 RID: 10792 RVA: 0x000F7CA0 File Offset: 0x000F5EA0
	protected override void Reset()
	{
		base.Reset();
		this._startingPosition = default(Vector3);
		this._targetPosition = default(Vector3);
		this._leapOffset = default(Vector3);
		this._rvoController = null;
		this._startTime = 0f;
		this._endDistance = 0.5f;
		this._waitTime = 0f;
		this._trample = false;
		this._trampleDistance = 0f;
	}

	// Token: 0x06002A29 RID: 10793 RVA: 0x000F7D1C File Offset: 0x000F5F1C
	public override void Start()
	{
		LocomotionComponentAPP component = base.Context.Source.GetComponent<LocomotionComponentAPP>();
		if (null != component)
		{
			component.OverrideHostControl(true);
		}
		this._startingPosition = base.Context.Source.transform.position;
		if (null != base.Context.Target)
		{
			this._targetPosition = base.Context.Target.transform.position;
		}
		else
		{
			this._targetPosition = base.Context.TargetPosition;
		}
		Vector3 vector = this._targetPosition - this._startingPosition;
		vector.y = 0f;
		if (vector.sqrMagnitude > 1.0000001E-06f)
		{
			base.Context.Source.transform.rotation = Quaternion.LookRotation(vector.normalized);
		}
		if (this._trample)
		{
			if (vector.sqrMagnitude < 0.001f)
			{
				vector = base.Owner.transform.forward;
			}
			Vector3 to = this._startingPosition + vector.normalized * this._trampleDistance;
			this._targetPosition = AStarPathfindingUtils.CalculateExitPointOfRecastGraph(ref this._startingPosition, to, false);
		}
		if (GameUtils.GetDistSqXZ(this._startingPosition, this._targetPosition) < this._endDistance * this._endDistance)
		{
			this._targetPosition = this._startingPosition;
		}
		else
		{
			Vector3 value = this._startingPosition - this._targetPosition;
			this._targetPosition += Vector3.Normalize(value) * this._endDistance;
		}
		if (base.Context.Source != null)
		{
			this._targetPosition += GameUtils.CalculateOffsetVectorWRTForward(this._targetPosition - this._startingPosition, this._leapOffset);
		}
		this._rvoController = base.Context.Source.GetComponent<RVOController>();
		if (null != this._rvoController)
		{
			float y = GameUtils.CalculateGroundHeight(this._targetPosition, this._rvoController.mask, 5f);
			this._targetPosition.y = y;
			this._targetPosition = this._rvoController.PlacePositionOnTheGround(this._targetPosition);
			this._rvoController.ShouldSnapToGround = false;
		}
		this._startTime = Time.time;
	}

	// Token: 0x06002A2A RID: 10794 RVA: 0x000F7F90 File Offset: 0x000F6190
	protected override void Stop()
	{
		GameObject gameObject = base.Context.Source;
		if (gameObject == null && this._rvoController != null)
		{
			gameObject = this._rvoController.gameObject;
			DebugSystem.LogError("Something has gone seriously wrong with EffectLeap and it's context source has been lost! Attempting to reclaim from RVO controller.");
		}
		if (gameObject == null)
		{
			DebugSystem.Log("Trying to end an effect leap without a context source.", LogType.Log);
			return;
		}
		if (null != this._rvoController)
		{
			this._rvoController.ShouldSnapToGround = true;
		}
		LocomotionComponentAPP component = gameObject.GetComponent<LocomotionComponentAPP>();
		if (null != component)
		{
			component.OverrideHostControl(false);
		}
		NetworkLocomotionComponent component2 = gameObject.GetComponent<NetworkLocomotionComponent>();
		if (null != component2 && !component2.AmILocal())
		{
			component2.Reset();
		}
	}

	// Token: 0x06002A2B RID: 10795 RVA: 0x000F8050 File Offset: 0x000F6250
	protected override void UpdateEffect()
	{
		if (base.Model.duration == 0f)
		{
			Debug.LogError("EffectLeap cannot have a duration of 0 seconds.");
			return;
		}
		float num = Time.time - this._startTime;
		if (num > this._waitTime)
		{
			num -= this._waitTime;
			float num2 = num / (base.Duration - this._waitTime);
			if (base.Context.Source != null && base.Context.Source.transform != null)
			{
				base.Context.Source.transform.position = ((num2 < 1f) ? Vector3.Lerp(this._startingPosition, this._targetPosition, num2) : this._targetPosition);
			}
		}
	}

	// Token: 0x0400337C RID: 13180
	private Vector3 _startingPosition = default(Vector3);

	// Token: 0x0400337D RID: 13181
	private Vector3 _targetPosition = default(Vector3);

	// Token: 0x0400337E RID: 13182
	private RVOController _rvoController;

	// Token: 0x0400337F RID: 13183
	private float _startTime;

	// Token: 0x04003380 RID: 13184
	private float _endDistance = 0.5f;

	// Token: 0x04003381 RID: 13185
	private float _waitTime;

	// Token: 0x04003382 RID: 13186
	private bool _trample;

	// Token: 0x04003383 RID: 13187
	private float _trampleDistance;

	// Token: 0x04003384 RID: 13188
	private Vector3 _leapOffset = default(Vector3);
}
