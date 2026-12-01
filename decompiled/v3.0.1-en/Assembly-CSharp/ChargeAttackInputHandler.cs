using System;
using UnityEngine;

// Token: 0x02000247 RID: 583
public class ChargeAttackInputHandler : IPlayerInputHandler
{
	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06001358 RID: 4952 RVA: 0x00090D60 File Offset: 0x0008EF60
	public bool ShouldBeRemoved
	{
		get
		{
			return this._finished;
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06001359 RID: 4953 RVA: 0x00090D68 File Offset: 0x0008EF68
	public float TimeHeld
	{
		get
		{
			return this._timeHeld;
		}
	}

	// Token: 0x0600135A RID: 4954 RVA: 0x00090D70 File Offset: 0x0008EF70
	public void Start(PlayerController controller)
	{
		this._playerController = controller;
		this._targeting = controller.Targeting;
		this.BeginCharging();
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x00090D8C File Offset: 0x0008EF8C
	public bool HandleInputEvent(GameEvent e)
	{
		if (e is TouchEndEvent)
		{
			if (this._chargeStarted)
			{
				this.EndCharging();
			}
			this._finished = true;
		}
		return this._chargeStarted;
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x00090DB8 File Offset: 0x0008EFB8
	public void Update()
	{
		this._timeHeld += Time.deltaTime;
		if (this._chargeStarted && this._attack.fireAtMaxTime && this._timeHeld > this._attack.maxChargeTime)
		{
			this.EndCharging();
		}
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x00090E10 File Offset: 0x0008F010
	public void End()
	{
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x00090E14 File Offset: 0x0008F014
	public void OnAbilityEvent(eEffectEvent eventType)
	{
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x00090E18 File Offset: 0x0008F018
	private void BeginCharging()
	{
		if (this._targeting.AttackTarget == null)
		{
			this._timeHeld = 0f;
			return;
		}
		this._chargeStarted = true;
		this._attack = this._playerController.CharacterComponent.StartChargeAttack(this._targeting.AttackTarget, this);
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x00090E70 File Offset: 0x0008F070
	private void EndCharging()
	{
		this._playerController.CharacterComponent.FireChargeAttack(this.TimeHeld);
	}

	// Token: 0x04001040 RID: 4160
	private bool _finished;

	// Token: 0x04001041 RID: 4161
	private PlayerController _playerController;

	// Token: 0x04001042 RID: 4162
	private CharacterTargetingComponent _targeting;

	// Token: 0x04001043 RID: 4163
	private float _timeHeld;

	// Token: 0x04001044 RID: 4164
	private bool _chargeStarted;

	// Token: 0x04001045 RID: 4165
	private AutoAttackModel _attack;
}
