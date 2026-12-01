using System;
using UnityEngine;

// Token: 0x02000645 RID: 1605
[AbilityAvailabilityHandler(eAbilityAvailabilityHandlers.Time)]
public class TimedAbilityHandler : AbilityAvailabilityHandler
{
	// Token: 0x06003304 RID: 13060 RVA: 0x001228C0 File Offset: 0x00120AC0
	public TimedAbilityHandler(AbilityHandlerContext context) : base(context)
	{
		this._minTimeBetweenFiring = base.Action.minTimeBetweenAbilities;
		this._maxTimeBetweenFiring = base.Action.maxTimeBetweenAbilities;
		this.ResetTimer();
	}

	// Token: 0x06003305 RID: 13061 RVA: 0x00122914 File Offset: 0x00120B14
	public override void OnUpdate()
	{
		if (this._timeToWait > 0f)
		{
			this._timeToWait -= Time.deltaTime;
		}
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x00122944 File Offset: 0x00120B44
	public override bool ShouldFireAbility()
	{
		return this._timeToWait <= 0f;
	}

	// Token: 0x06003307 RID: 13063 RVA: 0x0012295C File Offset: 0x00120B5C
	public override void OnAbilityFired()
	{
		this.ResetTimer();
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x00122964 File Offset: 0x00120B64
	private void ResetTimer()
	{
		this._timeToWait = UnityEngine.Random.Range(this._minTimeBetweenFiring, this._maxTimeBetweenFiring);
	}

	// Token: 0x04003B05 RID: 15109
	private float _minTimeBetweenFiring = 10f;

	// Token: 0x04003B06 RID: 15110
	private float _maxTimeBetweenFiring = 20f;

	// Token: 0x04003B07 RID: 15111
	private float _timeToWait;
}
