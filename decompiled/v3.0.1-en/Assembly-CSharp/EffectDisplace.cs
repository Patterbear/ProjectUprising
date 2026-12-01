using System;
using UnityEngine;

// Token: 0x020004F4 RID: 1268
public abstract class EffectDisplace : Effect
{
	// Token: 0x170005ED RID: 1517
	// (get) Token: 0x060029D9 RID: 10713 RVA: 0x000F67E4 File Offset: 0x000F49E4
	public override bool IsFinished
	{
		get
		{
			return base.IsFinished || this._isFinished;
		}
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x000F67FC File Offset: 0x000F49FC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x000F6808 File Offset: 0x000F4A08
	protected override void Reset()
	{
		base.Reset();
		this._isFinished = false;
		this._endAtDestination = false;
		this._useTimeOverride = false;
		this._displaceDuration = 0f;
		this._ignoreImmunity = false;
		this._startingPosition = default(Vector3);
		this._targetPosition = default(Vector3);
		this._offsetVector = default(Vector3);
		this._locomotion = null;
		this._displaceSpeed = 0f;
	}

	// Token: 0x060029DC RID: 10716
	protected abstract Vector3 GetTargetPosition(float speed, float duration);

	// Token: 0x060029DD RID: 10717
	protected abstract Vector3 GetStartPosition();

	// Token: 0x060029DE RID: 10718
	protected abstract bool HasImmunity();

	// Token: 0x060029DF RID: 10719 RVA: 0x000F6884 File Offset: 0x000F4A84
	public override void Start()
	{
		if (!this._ignoreImmunity && this.HasImmunity())
		{
			this._isFinished = true;
			return;
		}
		this._locomotion = base.Target.GetComponent<LocomotionComponentAPP>();
		if (this._locomotion == null)
		{
			this._isFinished = true;
			return;
		}
		if (!this._locomotion.IsCurrentlyLocallyControlled())
		{
			this._isFinished = true;
			return;
		}
		this._targetPosition = this.GetTargetPosition(this._displaceSpeed, base.Duration);
		this._startingPosition = this.GetStartPosition();
		if (base.Context.Source != null)
		{
			this._targetPosition += GameUtils.CalculateOffsetVectorWRTForward(this._targetPosition - this._startingPosition, this._offsetVector);
		}
		this._targetPosition = AStarPathfindingUtils.CalculateExitPointOfRecastGraph(ref this._startingPosition, this._targetPosition, false);
		this._targetPosition.y = GameUtils.CalculateGroundHeight(this._targetPosition, RVOController.DefaultGroundCollision, 5f);
		if (!this._useTimeOverride)
		{
			float magnitude = (this._targetPosition - this._startingPosition).magnitude;
			this._displaceDuration = magnitude / this._displaceSpeed;
		}
		else
		{
			this._displaceDuration = base.Duration;
		}
		this._locomotion.HardStop();
		EnemyController component = base.Target.GetComponent<EnemyController>();
		if (component != null)
		{
			component.StopAttack();
		}
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x000F6A00 File Offset: 0x000F4C00
	protected override void UpdateEffect()
	{
		if (this._displaceDuration == 0f)
		{
			return;
		}
		if (base.Context.Target != null && base.Context.Target.transform != null)
		{
			base.Context.Target.transform.position = Vector3.Lerp(this._startingPosition, this._targetPosition, Mathf.Clamp01(base.RunningTime / this._displaceDuration));
			if (this._endAtDestination && base.RunningTime >= this._displaceDuration)
			{
				this._isFinished = true;
				return;
			}
		}
	}

	// Token: 0x0400335C RID: 13148
	private float _displaceDuration;

	// Token: 0x0400335D RID: 13149
	private LocomotionComponentAPP _locomotion;

	// Token: 0x0400335E RID: 13150
	private Vector3 _startingPosition;

	// Token: 0x0400335F RID: 13151
	private Vector3 _targetPosition;

	// Token: 0x04003360 RID: 13152
	private bool _isFinished;

	// Token: 0x04003361 RID: 13153
	protected bool _useTimeOverride;

	// Token: 0x04003362 RID: 13154
	protected Vector3 _offsetVector;

	// Token: 0x04003363 RID: 13155
	protected bool _endAtDestination;

	// Token: 0x04003364 RID: 13156
	protected bool _ignoreImmunity;

	// Token: 0x04003365 RID: 13157
	protected float _displaceSpeed;
}
