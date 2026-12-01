using System;
using UnityEngine;

// Token: 0x02000245 RID: 581
public abstract class CharacterStateHandler : IPoolable
{
	// Token: 0x06001318 RID: 4888 RVA: 0x0008FDBC File Offset: 0x0008DFBC
	public CharacterStateHandler()
	{
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x0600131A RID: 4890 RVA: 0x0008FDEC File Offset: 0x0008DFEC
	// (set) Token: 0x0600131B RID: 4891 RVA: 0x0008FDF4 File Offset: 0x0008DFF4
	public Controller Controller { get; set; }

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x0600131C RID: 4892 RVA: 0x0008FE00 File Offset: 0x0008E000
	// (set) Token: 0x0600131D RID: 4893 RVA: 0x0008FE08 File Offset: 0x0008E008
	public AnimationController AnimController { get; set; }

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x0600131E RID: 4894 RVA: 0x0008FE14 File Offset: 0x0008E014
	// (set) Token: 0x0600131F RID: 4895 RVA: 0x0008FE1C File Offset: 0x0008E01C
	public StatsComponent Stats { get; set; }

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06001320 RID: 4896 RVA: 0x0008FE28 File Offset: 0x0008E028
	// (set) Token: 0x06001321 RID: 4897 RVA: 0x0008FE30 File Offset: 0x0008E030
	public ILocomotionComponent Locomotion { get; set; }

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06001322 RID: 4898 RVA: 0x0008FE3C File Offset: 0x0008E03C
	// (set) Token: 0x06001323 RID: 4899 RVA: 0x0008FE44 File Offset: 0x0008E044
	public CombatController Combat { get; set; }

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06001324 RID: 4900 RVA: 0x0008FE50 File Offset: 0x0008E050
	// (set) Token: 0x06001325 RID: 4901 RVA: 0x0008FE58 File Offset: 0x0008E058
	public ReplicationView ViewRPC { get; set; }

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06001326 RID: 4902 RVA: 0x0008FE64 File Offset: 0x0008E064
	// (set) Token: 0x06001327 RID: 4903 RVA: 0x0008FE6C File Offset: 0x0008E06C
	public EffectReceiver EffectReceiver { get; set; }

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06001328 RID: 4904 RVA: 0x0008FE78 File Offset: 0x0008E078
	// (set) Token: 0x06001329 RID: 4905 RVA: 0x0008FE80 File Offset: 0x0008E080
	public ConditionComponent Conditions { get; set; }

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x0600132A RID: 4906 RVA: 0x0008FE8C File Offset: 0x0008E08C
	// (set) Token: 0x0600132B RID: 4907 RVA: 0x0008FE94 File Offset: 0x0008E094
	public CharacterComponent Character { get; set; }

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x0600132C RID: 4908 RVA: 0x0008FEA0 File Offset: 0x0008E0A0
	// (set) Token: 0x0600132D RID: 4909 RVA: 0x0008FEA8 File Offset: 0x0008E0A8
	public CharacterTargetingComponent Targeting { get; set; }

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x0600132E RID: 4910 RVA: 0x0008FEB4 File Offset: 0x0008E0B4
	// (set) Token: 0x0600132F RID: 4911 RVA: 0x0008FEBC File Offset: 0x0008E0BC
	public RotationController Rotation { get; set; }

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06001330 RID: 4912 RVA: 0x0008FEC8 File Offset: 0x0008E0C8
	// (set) Token: 0x06001331 RID: 4913 RVA: 0x0008FED0 File Offset: 0x0008E0D0
	public bool IsPlayer { get; private set; }

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06001332 RID: 4914 RVA: 0x0008FEDC File Offset: 0x0008E0DC
	// (set) Token: 0x06001333 RID: 4915 RVA: 0x0008FEE4 File Offset: 0x0008E0E4
	public bool IsFinished { get; set; }

	// Token: 0x06001334 RID: 4916 RVA: 0x0008FEF0 File Offset: 0x0008E0F0
	public void OnPoolActivate()
	{
		this.Reset();
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x0008FEF8 File Offset: 0x0008E0F8
	public void OnPoolDeactivate()
	{
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x0008FEFC File Offset: 0x0008E0FC
	protected virtual void Reset()
	{
		this.Controller = null;
		this.AnimController = null;
		this.Stats = null;
		this.Locomotion = null;
		this.Combat = null;
		this.ViewRPC = null;
		this.EffectReceiver = null;
		this.Conditions = null;
		this.Character = null;
		this.Targeting = null;
		this.IsPlayer = false;
		this.IsFinished = false;
		this._canInterruptMove = true;
		this._shouldMoveInterrupt = false;
		this._moveInterruptPosition = default(Vector3);
		this._previousMaxSpeed = 0f;
	}

	// Token: 0x06001337 RID: 4919 RVA: 0x0008FF88 File Offset: 0x0008E188
	public virtual void Begin(eCharacterState previousState)
	{
		this.IsPlayer = (this.Controller is PlayerController);
		if (this.Conditions != null)
		{
			this.Conditions.onConditionApplied += this.OnConditionApplied;
			this.Conditions.onConditionRemoved += this.OnConditionRemoved;
		}
		if (this.Stats != null)
		{
			this._previousMaxSpeed = this.Stats.MovementSpeed.Value;
		}
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x00090010 File Offset: 0x0008E210
	public virtual void End(eCharacterState newState)
	{
		this.IsFinished = true;
		if (this.Conditions != null)
		{
			this.Conditions.onConditionApplied -= this.OnConditionApplied;
			this.Conditions.onConditionRemoved -= this.OnConditionRemoved;
		}
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x00090064 File Offset: 0x0008E264
	public virtual void EarlyUpdate()
	{
		if (this.EffectReceiver != null)
		{
			this.EffectReceiver.Update();
		}
		if (this.Conditions != null)
		{
			if (this.Character.State != eCharacterState.Interrupt && (this.Conditions.IsInterrupted || this.Conditions.IsStunned))
			{
				this.SetState(eCharacterState.Interrupt);
			}
			else if (this.Character.State != eCharacterState.Fear && this.Conditions.IsAfraid)
			{
				this.SetState(eCharacterState.Fear);
			}
		}
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x00090100 File Offset: 0x0008E300
	public virtual void Update()
	{
		if (this.Locomotion != null)
		{
			this.CheckMovementInterrupts();
			if (this.Character.UpdateSpeedEachFrame && null != this.Stats)
			{
				this.Locomotion.MaxSpeed = ((GameStateManager.Instance.State != eGameState.Overworld) ? this.Stats.MovementSpeed.Value : this.Character.Model.overworldSpeed);
			}
			if (this.Character.UseAdvancedLocomotionAnimation)
			{
			}
		}
		if (this._pendingAnimationDelay > 0)
		{
			this._pendingAnimationDelay--;
			if (this._pendingAnimationDelay <= 0)
			{
				this.SetDesiredAnimationState(this._pendingAnimationState);
			}
		}
		if (this.Conditions != null && !this.Conditions.CanMove && this.Locomotion.MaxSpeed > 0f)
		{
			this._previousMaxSpeed = this.Locomotion.MaxSpeed;
			this.Locomotion.MaxSpeed = 0f;
		}
		if (this.Conditions != null && this.Conditions.CanMove && this.Locomotion.MaxSpeed == 0f)
		{
			this.Locomotion.MaxSpeed = this._previousMaxSpeed;
		}
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x00090260 File Offset: 0x0008E460
	public virtual void OnAnimationEvent(eAnimationEvent animEvent)
	{
		if (animEvent == eAnimationEvent.InterruptMove)
		{
			this._canInterruptMove = true;
		}
		else if (animEvent == eAnimationEvent.Footstep)
		{
			if (PlayerManager.IsLocalPlayer(this.Character.gameObject))
			{
				FusionAudio.PostPlayerFootstepEvent(this.Character.gameObject);
			}
			else
			{
				string footstepSoundName = this.Character.Model.footstepSoundName;
				if (!string.IsNullOrEmpty(footstepSoundName))
				{
					FusionAudio.PostSpecialFootstepEvent(this.Character.gameObject, footstepSoundName);
				}
			}
		}
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x000902E0 File Offset: 0x0008E4E0
	public bool TryMove(Vector3 position)
	{
		if (!this._canInterruptMove)
		{
			this._moveInterruptPosition = position;
			this._shouldMoveInterrupt = true;
			return false;
		}
		return true;
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x00090300 File Offset: 0x0008E500
	protected void StopMoving()
	{
		this.Locomotion.Stop();
		this.Targeting.SetMovementTarget(null, true, false);
		this.SetState(eCharacterState.Idle);
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x00090338 File Offset: 0x0008E538
	public void SetDesiredAnimationState(eCharacterStateCommand stateDesired)
	{
		this.AnimController.SetDesiredState(stateDesired);
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x00090348 File Offset: 0x0008E548
	public void FaceToward(Vector3 pos, bool instant = false)
	{
		Transform transform = this.Character.transform;
		Vector3 forward = pos - transform.position;
		forward.y = 0f;
		forward = forward.normalized;
		Quaternion quaternion = Quaternion.LookRotation(forward);
		float num = this.Locomotion.AngularSpeed;
		if (!this.Conditions.CanMove)
		{
			num = this.Stats.MovementSpeed.Value;
		}
		transform.rotation = ((!instant) ? Quaternion.Lerp(transform.rotation, quaternion, Time.deltaTime * num) : quaternion);
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x000903DC File Offset: 0x0008E5DC
	public void UpdateRotationGoal(Vector3 pos)
	{
		Transform transform = this.Character.transform;
		Vector3 normalized = (pos - transform.position).normalized;
		normalized.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation(normalized);
		float value = Mathf.DeltaAngle(transform.rotation.eulerAngles.y, quaternion.eulerAngles.y);
		if (this.AnimController.GetNormalizedTime(0) > 1f)
		{
			this.AnimController.SetFloat(eCharacterAnimationParameter.RotationDistance, 0f);
		}
		else
		{
			this.AnimController.SetFloat(eCharacterAnimationParameter.RotationDistance, value);
		}
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x00090488 File Offset: 0x0008E688
	public virtual void IssueMoveCommand(Vector3 position)
	{
		if ((this.Character.transform.position - position).sqrMagnitude >= this.Locomotion.ArrivalThreshold)
		{
			if (this.Character.State != eCharacterState.Move)
			{
				this.SetState(eCharacterState.Move);
			}
			this.Locomotion.Destination = position;
			this.Character.LastMoveCommandTimestamp = Time.time;
		}
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x000904F8 File Offset: 0x0008E6F8
	public virtual void IssueAttackCommand(GameObject target)
	{
		if ((this.Character.State != eCharacterState.AttackTarget || (this as AttackTargetStateHandler).CurrentTarget != target) && this.Character.State != eCharacterState.Interrupt && this.Character.State != eCharacterState.Fear)
		{
			if (!this.IsPlayer && !this.Combat.IsRanged)
			{
				if (this.Character.State != eCharacterState.ChaseTargetSlot)
				{
					this.SetState(eCharacterState.ChaseTargetSlot);
				}
			}
			else if (this.Character.State != eCharacterState.ChaseTarget)
			{
				this.SetState(eCharacterState.ChaseTarget);
			}
		}
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x000905A4 File Offset: 0x0008E7A4
	protected bool CheckMovementInterrupts()
	{
		if (this._shouldMoveInterrupt && this._canInterruptMove)
		{
			this.Character.IssueMoveCommand(this._moveInterruptPosition);
			this._shouldMoveInterrupt = false;
			return true;
		}
		return false;
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x000905D8 File Offset: 0x0008E7D8
	protected void SetState(eCharacterState state)
	{
		this.Character.State = state;
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x000905E8 File Offset: 0x0008E7E8
	private void OnConditionApplied(ConditionComponent.eCondition condition)
	{
		if (condition == ConditionComponent.eCondition.Stun || condition == ConditionComponent.eCondition.Root || condition == ConditionComponent.eCondition.Frozen)
		{
			if (this.Targeting != null)
			{
				this.Targeting.SetMovementTarget(null, true, false);
			}
		}
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x0009063C File Offset: 0x0008E83C
	private void OnConditionRemoved(ConditionComponent.eCondition condition)
	{
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x00090640 File Offset: 0x0008E840
	protected bool IsCharacterMoving()
	{
		return this.Locomotion.Velocity.sqrMagnitude > 0.0001f;
	}

	// Token: 0x04001022 RID: 4130
	protected bool _canInterruptMove = true;

	// Token: 0x04001023 RID: 4131
	protected bool _shouldMoveInterrupt;

	// Token: 0x04001024 RID: 4132
	protected Vector3 _moveInterruptPosition;

	// Token: 0x04001025 RID: 4133
	private float _previousMaxSpeed;

	// Token: 0x04001026 RID: 4134
	protected int _pendingAnimationDelay = -1;

	// Token: 0x04001027 RID: 4135
	protected eCharacterStateCommand _pendingAnimationState;

	// Token: 0x04001028 RID: 4136
	public static readonly int[] randomAnimationOffsets = new int[]
	{
		1,
		7,
		3,
		8,
		2,
		6,
		4,
		5
	};
}
