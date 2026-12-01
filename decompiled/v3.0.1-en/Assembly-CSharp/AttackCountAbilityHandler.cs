using System;
using UnityEngine;

// Token: 0x02000642 RID: 1602
[AbilityAvailabilityHandler(eAbilityAvailabilityHandlers.AttackCount)]
public class AttackCountAbilityHandler : AbilityAvailabilityHandler, IDisposable
{
	// Token: 0x060032F6 RID: 13046 RVA: 0x001226CC File Offset: 0x001208CC
	public AttackCountAbilityHandler(AbilityHandlerContext context) : base(context)
	{
		this._attackCount = UnityEngine.Random.Range(base.Action.minAttackCount, base.Action.maxAttackCount);
		this._owner = base.Action.Owner;
		EventManager.instance.AddListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage), 0);
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x0012272C File Offset: 0x0012092C
	private void OnDamage(OnDamageEvent e)
	{
		if (e.attacker == this._owner)
		{
			this._currentAttackCount++;
		}
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x00122760 File Offset: 0x00120960
	public override bool ShouldFireAbility()
	{
		return !this._isDisabled && this._currentAttackCount >= this._attackCount;
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x00122784 File Offset: 0x00120984
	public override void OnUpdate()
	{
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x00122788 File Offset: 0x00120988
	public override void OnAbilityFired()
	{
		this._isDisabled = true;
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x00122794 File Offset: 0x00120994
	public void Dispose()
	{
		if (EventManager.instance != null)
		{
			EventManager.instance.RemoveListener<OnDamageEvent>(new EventManager.EventDelegate<OnDamageEvent>(this.OnDamage));
		}
	}

	// Token: 0x04003AFF RID: 15103
	private int _attackCount;

	// Token: 0x04003B00 RID: 15104
	private GameObject _owner;

	// Token: 0x04003B01 RID: 15105
	private int _currentAttackCount;

	// Token: 0x04003B02 RID: 15106
	private bool _isDisabled;
}
