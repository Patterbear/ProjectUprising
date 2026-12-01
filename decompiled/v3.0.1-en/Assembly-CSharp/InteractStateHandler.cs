using System;
using UnityEngine;

// Token: 0x02000255 RID: 597
[CharacterStateHandler(eCharacterState.Interact)]
public class InteractStateHandler : CharacterStateHandler
{
	// Token: 0x170002DD RID: 733
	// (get) Token: 0x060013B1 RID: 5041 RVA: 0x00092A7C File Offset: 0x00090C7C
	// (set) Token: 0x060013B2 RID: 5042 RVA: 0x00092A84 File Offset: 0x00090C84
	public AnimatedInteractableComponent Interactable
	{
		get
		{
			return this._interactable;
		}
		set
		{
			this._interactable = value;
			base.AnimController.SetFloat(eCharacterAnimationParameter.InteractVariety, this._interactable.GetInteractVariety());
		}
	}

	// Token: 0x060013B3 RID: 5043 RVA: 0x00092AA8 File Offset: 0x00090CA8
	protected override void Reset()
	{
		base.Reset();
		this._interactable = null;
		this._hasHitEvent = false;
	}

	// Token: 0x060013B4 RID: 5044 RVA: 0x00092AC0 File Offset: 0x00090CC0
	public override void Begin(eCharacterState previousState)
	{
		base.Begin(previousState);
		this._timeWaitingForInteractionCompletion = 0f;
		base.Stats.onAttackedBy += this.OnAttackedBy;
		base.SetDesiredAnimationState(eCharacterStateCommand.Interact);
		base.AnimController.OnHitEvent += this.OnHitEvent;
	}

	// Token: 0x060013B5 RID: 5045 RVA: 0x00092B18 File Offset: 0x00090D18
	public void OnHitEvent()
	{
		if (base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Interact
		}))
		{
			if (this._interactable != null)
			{
				this._interactable.FinishInteract();
			}
			else
			{
				DebugSystem.LogError("Character Interaction Handler received hit event without an interactable");
			}
			this._hasHitEvent = true;
		}
	}

	// Token: 0x060013B6 RID: 5046 RVA: 0x00092B74 File Offset: 0x00090D74
	public override void End(eCharacterState newState)
	{
		base.End(newState);
		base.AnimController.OnHitEvent -= this.OnHitEvent;
		base.Stats.onAttackedBy -= this.OnAttackedBy;
		if (this._interactable != null)
		{
			if (this._interactable.CanBeCancelled())
			{
				this._interactable.CancelInteract();
			}
			else
			{
				this._interactable.FinishInteract();
			}
			this._interactable.OnInteractAnimationEnded();
			this._interactable = null;
		}
	}

	// Token: 0x060013B7 RID: 5047 RVA: 0x00092C04 File Offset: 0x00090E04
	private void OnAttackedBy(GameObject attacker)
	{
		base.SetState(eCharacterState.Idle);
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x00092C10 File Offset: 0x00090E10
	public override void Update()
	{
		base.Update();
		if (this._interactable != null)
		{
			this._timeWaitingForInteractionCompletion += Time.deltaTime;
			if (this._timeWaitingForInteractionCompletion >= InteractStateHandler._timeWaitingForInteractionCompletionMax)
			{
				this._interactable.FinishInteract();
				base.SetState(eCharacterState.Idle);
			}
		}
		if (this._hasHitEvent && !base.AnimController.IsInCharacterState(new eCharacterAnimationState[]
		{
			eCharacterAnimationState.Interact
		}))
		{
			base.SetState(eCharacterState.Idle);
		}
	}

	// Token: 0x04001067 RID: 4199
	private AnimatedInteractableComponent _interactable;

	// Token: 0x04001068 RID: 4200
	private float _timeWaitingForInteractionCompletion;

	// Token: 0x04001069 RID: 4201
	private static readonly float _timeWaitingForInteractionCompletionMax = 10f;

	// Token: 0x0400106A RID: 4202
	private bool _hasHitEvent;
}
