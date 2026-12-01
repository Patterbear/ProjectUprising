using System;
using UnityEngine;

// Token: 0x02000259 RID: 601
[InputHandler(typeof(LocationAbilityInputHandler), AbilityModel.eInputMode.Location, DoesStartOnButtonPress = true)]
public class LocationAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x060013CE RID: 5070 RVA: 0x00093080 File Offset: 0x00091280
	public LocationAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x060013CF RID: 5071 RVA: 0x00093090 File Offset: 0x00091290
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x00093098 File Offset: 0x00091298
	public virtual void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.GetComponent<CharacterComponent>();
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x000930B4 File Offset: 0x000912B4
	public virtual bool HandleInputEvent(GameEvent e)
	{
		if (e is TouchUpdateEvent)
		{
			this.UpdateTargetLocation((e as TouchUpdateEvent).position);
		}
		else if (e is TouchEndEvent)
		{
			this._rangeTestPercent = 1f;
			this.CastAtLocation((e as TouchEndEvent).position, true);
		}
		else if (e is TapEvent)
		{
			this._rangeTestPercent = 1f;
			this.CastAtLocation((e as TapEvent).position, true);
		}
		else if (e is DoubleTapEvent)
		{
			this._rangeTestPercent = 1f;
			this.CastAtLocation((e as DoubleTapEvent).position, true);
		}
		else if (e is DragFromPlayerGestureUpdateEvent)
		{
			this.UpdateTargetLocation((e as DragFromPlayerGestureUpdateEvent).position);
		}
		else if (e is DragFromPlayerGestureEndEvent)
		{
			this._rangeTestPercent = 1f;
			this.CastAtLocation((e as DragFromPlayerGestureEndEvent).position, true);
		}
		else if (e is TwoFingerTouchUpdateEvent)
		{
			this.UpdateTargetLocation((e as TwoFingerTouchUpdateEvent).positionCenter);
		}
		else if (e is TwoFingerTouchEndEvent)
		{
			this._rangeTestPercent = 1f;
			this.CastAtLocation((e as TwoFingerTouchEndEvent).positionCenter, true);
		}
		else if (e is AbilityButtonEvent)
		{
			AbilityButtonEvent abilityButtonEvent = e as AbilityButtonEvent;
			if (abilityButtonEvent.Type == AbilityButtonEvent.eType.Press)
			{
				if (this._ability.Model.prioritizeEnemyTargets)
				{
					CharacterTargetingComponent targeting = this._playerController.Targeting;
					GameObject gameObject = targeting.AttackTarget;
					if (gameObject == null)
					{
						gameObject = this._playerController.FindTargetInRadius(this._ability.Model.range, false, false, false);
						if (gameObject != null)
						{
							targeting.SetAttackTarget(gameObject, true);
						}
					}
					if (gameObject != null)
					{
						this.TryCasting(gameObject.transform.position, gameObject.transform.position, false);
					}
					else
					{
						this._rangeTestPercent = 1f;
						this.CastAtLocation(this._characterComponent.transform.position + this._characterComponent.transform.forward * this._ability.Model.range, false);
					}
				}
				else if (e is AbilityButtonEvent && this._playerController.Targeting.MovementTarget != null)
				{
					this._rangeTestPercent = 1f;
					this.CastAtLocation(this._playerController.Targeting.MovementTarget.Value, true);
				}
				else
				{
					this._rangeTestPercent = 1f;
					this.CastAtLocation(this._characterComponent.transform.position + this._characterComponent.transform.forward * this._ability.Model.range, false);
				}
			}
		}
		return true;
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x000933B0 File Offset: 0x000915B0
	public virtual void Update()
	{
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x000933B4 File Offset: 0x000915B4
	public void End()
	{
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x000933B8 File Offset: 0x000915B8
	public virtual void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x000933BC File Offset: 0x000915BC
	private void UpdateTargetLocation(Vector3 location)
	{
		this._ability.UpdatePreparingTarget(location);
		if (location != Vector3.zero)
		{
			this._characterComponent.FaceToward(location, false);
		}
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x000933E8 File Offset: 0x000915E8
	protected void CastAtLocation(Vector3 location, bool exactTarget = false)
	{
		if (exactTarget)
		{
			this.TryCasting(location, location, true);
			return;
		}
		if (this._rangeTestPercent <= -1f)
		{
			return;
		}
		if (this._rangeTestPercent <= 0f)
		{
			this.TryCasting(this._characterComponent.transform.position, location, true);
			this._rangeTestPercent = -1f;
			return;
		}
		Vector3 position = this._characterComponent.transform.position;
		float num = (location - position).magnitude;
		num = Mathf.Min(num, this._ability.Model.range);
		Vector3 to = position + this._characterComponent.transform.forward * num * this._rangeTestPercent;
		Vector3 location2 = AStarPathfindingUtils.CalculateExitPointOfNavMeshOptimized(ref position, to, true, null);
		this.TryCasting(location2, location, true);
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x000934C8 File Offset: 0x000916C8
	protected virtual void TryCasting(Vector3 location, Vector3 originalTarget, bool allowRetry = true)
	{
		if (this._finished)
		{
			return;
		}
		this._characterComponent.FaceToward(location, true);
		this._ability.UpdatePreparingTarget(location);
		Ability.eCastResult eCastResult = this._ability.IsValidTarget(null, new Vector3?(location));
		if (eCastResult == Ability.eCastResult.ReadyToCast)
		{
			this.CastAndFinish(location);
		}
		else if (allowRetry && (eCastResult == Ability.eCastResult.TargetOutOfRange || eCastResult == Ability.eCastResult.NoPathToTarget || eCastResult == Ability.eCastResult.TargetInvalid))
		{
			this._rangeTestPercent -= 0.2f;
			this.CastAtLocation(originalTarget, false);
		}
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x00093558 File Offset: 0x00091758
	protected virtual void CastAndFinish(Vector3 location)
	{
		this._playerController.CastAbility(this._ability.Index, null, new Vector3?(location));
		this._finished = true;
	}

	// Token: 0x04001074 RID: 4212
	protected bool _finished;

	// Token: 0x04001075 RID: 4213
	protected PlayerController _playerController;

	// Token: 0x04001076 RID: 4214
	protected CharacterComponent _characterComponent;

	// Token: 0x04001077 RID: 4215
	protected Ability _ability;

	// Token: 0x04001078 RID: 4216
	protected float _rangeTestPercent;
}
