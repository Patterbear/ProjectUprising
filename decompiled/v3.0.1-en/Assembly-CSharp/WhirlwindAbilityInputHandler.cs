using System;
using UnityEngine;

// Token: 0x02000276 RID: 630
[InputHandler(typeof(WhirlwindAbilityInputHandler), AbilityModel.eInputMode.Whirlwind, DoesIgnoreHitEvent = true)]
public class WhirlwindAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x06001460 RID: 5216 RVA: 0x00095CFC File Offset: 0x00093EFC
	public WhirlwindAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06001461 RID: 5217 RVA: 0x00095D0C File Offset: 0x00093F0C
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x00095D14 File Offset: 0x00093F14
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._readyToCast = true;
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x00095D24 File Offset: 0x00093F24
	public bool HandleInputEvent(GameEvent e)
	{
		if (e is AbilityButtonEvent && (e as AbilityButtonEvent).Type == AbilityButtonEvent.eType.Release)
		{
			this._playerController.InterruptAbility();
			this._finished = true;
			return true;
		}
		if (this._readyToCast && e is DragFromPlayerGestureStartEvent)
		{
			this._readyToCast = false;
		}
		if (!this._readyToCast && (e is DragFromPlayerGestureEndEvent || e is TwoFingerTouchEndEvent))
		{
			this._readyToCast = true;
		}
		return false;
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x00095DA8 File Offset: 0x00093FA8
	public void Update()
	{
		if (this._readyToCast && !this._hasCast)
		{
			this._playerController.CastAbility(this._ability.Index, this._playerController.gameObject, new Vector3?(this._playerController.transform.position));
			this._hasCast = true;
		}
		if (this._hasCast && UserData.ControlScheme != VpadInput.eControlScheme.TouchOnly && this._playerController.VpadInput != null && this._playerController.VpadInput.JoystickPosition != null)
		{
			Vector3 vector = this._playerController.transform.position;
			Vector3 value = this._playerController.VpadInput.JoystickPosition.Value;
			Vector3 a = Camera.main.transform.forward * value.y;
			a.y = 0f;
			Vector3 b = Camera.main.transform.right * value.x;
			b.y = 0f;
			Vector3 a2 = (a + b).normalized * 15f;
			Vector2 vector2 = new Vector2(value.x, value.y);
			Vector3 b2 = a2 * vector2.magnitude;
			vector += b2;
			this._playerController.Targeting.SetMovementTarget(new Vector3?(vector), true, false);
		}
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x00095F2C File Offset: 0x0009412C
	public void End()
	{
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x00095F30 File Offset: 0x00094130
	public void OnAbilityEvent(eEffectEvent eventType)
	{
		if ((eventType & (eEffectEvent.AbilityInterrupt | eEffectEvent.AbilityEnd)) > (eEffectEvent)0)
		{
			this._finished = true;
		}
	}

	// Token: 0x0400111D RID: 4381
	private bool _finished;

	// Token: 0x0400111E RID: 4382
	protected PlayerController _playerController;

	// Token: 0x0400111F RID: 4383
	private Ability _ability;

	// Token: 0x04001120 RID: 4384
	private bool _readyToCast;

	// Token: 0x04001121 RID: 4385
	private bool _hasCast;
}
