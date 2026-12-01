using System;
using UnityEngine;

// Token: 0x02000253 RID: 595
[InputHandler(typeof(FriendlyTargetAbilityInputHandler), AbilityModel.eInputMode.FriendlyTarget, DoesStartOnButtonPress = true)]
public class FriendlyTargetAbilityInputHandler : IPlayerInputHandler
{
	// Token: 0x060013A3 RID: 5027 RVA: 0x00092804 File Offset: 0x00090A04
	public FriendlyTargetAbilityInputHandler(Ability ability)
	{
		this._ability = ability;
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x060013A4 RID: 5028 RVA: 0x00092814 File Offset: 0x00090A14
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x060013A5 RID: 5029 RVA: 0x0009281C File Offset: 0x00090A1C
	public virtual void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._characterComponent = this._playerController.GetComponent<CharacterComponent>();
		this.CastAndFinish();
	}

	// Token: 0x060013A6 RID: 5030 RVA: 0x0009283C File Offset: 0x00090A3C
	public virtual bool HandleInputEvent(GameEvent e)
	{
		return true;
	}

	// Token: 0x060013A7 RID: 5031 RVA: 0x00092840 File Offset: 0x00090A40
	public virtual void Update()
	{
	}

	// Token: 0x060013A8 RID: 5032 RVA: 0x00092844 File Offset: 0x00090A44
	public void End()
	{
		this._playerController.EndAbility(this._ability.Index);
		this._playerController.CancelWaitingAbility();
	}

	// Token: 0x060013A9 RID: 5033 RVA: 0x00092868 File Offset: 0x00090A68
	public virtual void OnAbilityEvent(eEffectEvent eventType)
	{
		if ((eventType & (eEffectEvent.AbilityInterrupt | eEffectEvent.AbilityEnd)) > (eEffectEvent)0)
		{
			this._finished = true;
		}
	}

	// Token: 0x060013AA RID: 5034 RVA: 0x00092880 File Offset: 0x00090A80
	protected void CastAndFinish()
	{
		GameObject gameObject = this._playerController.FindFriendInRadius(this._ability.Model.range, true);
		if (gameObject != null && this._ability.IsAvailable(gameObject, new Vector3?(gameObject.transform.position)) == Ability.eCastResult.ReadyToCast && this._ability.IsValidTarget(gameObject, new Vector3?(gameObject.transform.position)) == Ability.eCastResult.ReadyToCast)
		{
			this._playerController.CastAbility(this._ability.Index, gameObject, new Vector3?(gameObject.transform.position));
		}
	}

	// Token: 0x04001061 RID: 4193
	protected bool _finished;

	// Token: 0x04001062 RID: 4194
	protected PlayerController _playerController;

	// Token: 0x04001063 RID: 4195
	protected CharacterComponent _characterComponent;

	// Token: 0x04001064 RID: 4196
	protected Ability _ability;

	// Token: 0x04001065 RID: 4197
	protected bool _hasCast;
}
