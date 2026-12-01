using System;
using UnityEngine;

// Token: 0x02000643 RID: 1603
[AbilityAvailabilityHandler(eAbilityAvailabilityHandlers.StartingTimeBuffer)]
public class BufferTimeAbilityHandler : AbilityAvailabilityHandler
{
	// Token: 0x060032FC RID: 13052 RVA: 0x001227C4 File Offset: 0x001209C4
	public BufferTimeAbilityHandler(AbilityHandlerContext context) : base(context)
	{
		this._initialTimeBuffer = UnityEngine.Random.Range(base.Action.minStartingBufferTime, base.Action.maxStartingBufferTime);
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x001227FC File Offset: 0x001209FC
	public override bool ShouldFireAbility()
	{
		return this._currentTimer >= this._initialTimeBuffer;
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x00122810 File Offset: 0x00120A10
	public override void OnUpdate()
	{
		this._currentTimer += Time.deltaTime;
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x00122824 File Offset: 0x00120A24
	public override void OnAbilityFired()
	{
	}

	// Token: 0x04003B03 RID: 15107
	private float _initialTimeBuffer;

	// Token: 0x04003B04 RID: 15108
	private float _currentTimer;
}
