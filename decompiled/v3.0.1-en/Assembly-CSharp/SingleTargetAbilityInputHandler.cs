using System;
using UnityEngine;

// Token: 0x0200026E RID: 622
[InputHandler(typeof(SingleTargetAbilityInputHandler), AbilityModel.eInputMode.SingleTarget)]
public class SingleTargetAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x06001431 RID: 5169 RVA: 0x00095320 File Offset: 0x00093520
	public SingleTargetAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x06001432 RID: 5170 RVA: 0x00095330 File Offset: 0x00093530
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x06001433 RID: 5171 RVA: 0x00095338 File Offset: 0x00093538
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.CharacterComponent;
		GameObject attackTarget = this._playerController.Targeting.AttackTarget;
		if (attackTarget != null)
		{
			this.Fire(attackTarget.transform);
		}
		DebugSystem.Log("Started", LogType.Log);
	}

	// Token: 0x06001434 RID: 5172 RVA: 0x00095394 File Offset: 0x00093594
	public bool HandleInputEvent(GameEvent e)
	{
		if (this._finished)
		{
			return false;
		}
		if (this._hasCast)
		{
			return false;
		}
		Transform transform = null;
		bool flag = false;
		if (e is TapEvent)
		{
			TapEvent tapEvent = e as TapEvent;
			flag = true;
			transform = tapEvent.target;
		}
		else if (e is DoubleTapEvent)
		{
			DoubleTapEvent doubleTapEvent = e as DoubleTapEvent;
			flag = true;
			transform = doubleTapEvent.target;
		}
		else if (e is TouchStartEvent)
		{
			TouchStartEvent touchStartEvent = e as TouchStartEvent;
			transform = touchStartEvent.target;
		}
		else if (e is TouchUpdateEvent)
		{
			TouchUpdateEvent touchUpdateEvent = e as TouchUpdateEvent;
			transform = touchUpdateEvent.target;
		}
		else if (e is TouchEndEvent)
		{
			TouchEndEvent touchEndEvent = e as TouchEndEvent;
			flag = true;
			transform = touchEndEvent.target;
		}
		else if (e is TwoFingerTouchStartEvent)
		{
			TwoFingerTouchStartEvent twoFingerTouchStartEvent = e as TwoFingerTouchStartEvent;
			transform = twoFingerTouchStartEvent.target1;
		}
		else if (e is TwoFingerTouchUpdateEvent)
		{
			TwoFingerTouchUpdateEvent twoFingerTouchUpdateEvent = e as TwoFingerTouchUpdateEvent;
			transform = twoFingerTouchUpdateEvent.target1;
		}
		else if (e is TwoFingerTouchEndEvent)
		{
			TwoFingerTouchEndEvent twoFingerTouchEndEvent = e as TwoFingerTouchEndEvent;
			flag = true;
			transform = twoFingerTouchEndEvent.target1;
		}
		else if (e is DragFromPlayerGestureStartEvent)
		{
			DragFromPlayerGestureStartEvent dragFromPlayerGestureStartEvent = e as DragFromPlayerGestureStartEvent;
			transform = dragFromPlayerGestureStartEvent.target;
		}
		else if (e is DragFromPlayerGestureUpdateEvent)
		{
			DragFromPlayerGestureUpdateEvent dragFromPlayerGestureUpdateEvent = e as DragFromPlayerGestureUpdateEvent;
			transform = dragFromPlayerGestureUpdateEvent.target;
		}
		else if (e is DragFromPlayerGestureEndEvent)
		{
			DragFromPlayerGestureEndEvent dragFromPlayerGestureEndEvent = e as DragFromPlayerGestureEndEvent;
			flag = true;
			transform = dragFromPlayerGestureEndEvent.target;
		}
		if (flag)
		{
			if (transform == null)
			{
				this._finished = true;
				return false;
			}
			this.Fire(transform);
		}
		else
		{
			this.UpdateTarget(transform);
		}
		return true;
	}

	// Token: 0x06001435 RID: 5173 RVA: 0x00095550 File Offset: 0x00093750
	public void Update()
	{
		GameObject requestedTarget = this._ability.RequestedTarget;
		if (this._hasCast && requestedTarget != null && !requestedTarget.GetComponent<BaseStatsComponent>().IsAlive)
		{
			this._finished = true;
		}
	}

	// Token: 0x06001436 RID: 5174 RVA: 0x00095598 File Offset: 0x00093798
	public void End()
	{
		this._playerController.EndAbility(this._ability.Index);
		this._playerController.CancelWaitingAbility();
	}

	// Token: 0x06001437 RID: 5175 RVA: 0x000955BC File Offset: 0x000937BC
	public void OnAbilityEvent(eEffectEvent eventType)
	{
		if ((eventType & (eEffectEvent.AbilityInterrupt | eEffectEvent.AbilityEnd)) > (eEffectEvent)0)
		{
			this._finished = true;
		}
	}

	// Token: 0x06001438 RID: 5176 RVA: 0x000955D4 File Offset: 0x000937D4
	protected virtual void UpdateTarget(Transform target)
	{
		if (target == null)
		{
			return;
		}
		this._characterComponent.FaceToward(target.position, true);
	}

	// Token: 0x06001439 RID: 5177 RVA: 0x000955F8 File Offset: 0x000937F8
	protected virtual void Fire(Transform target)
	{
		if (target == null)
		{
			return;
		}
		this._characterComponent.FaceToward(target.position, true);
		this._playerController.Targeting.SetAttackTarget(target.gameObject, true);
		this._playerController.TryAbility(this._ability.Index);
		this._hasCast = true;
	}

	// Token: 0x040010DC RID: 4316
	protected bool _finished;

	// Token: 0x040010DD RID: 4317
	protected PlayerController _playerController;

	// Token: 0x040010DE RID: 4318
	protected CharacterComponent _characterComponent;

	// Token: 0x040010DF RID: 4319
	protected Ability _ability;

	// Token: 0x040010E0 RID: 4320
	protected bool _hasCast;
}
