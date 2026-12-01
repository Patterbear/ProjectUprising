using System;

// Token: 0x02000644 RID: 1604
[AbilityAvailabilityHandler(eAbilityAvailabilityHandlers.Distance)]
public class DistanceAbilityHandler : AbilityAvailabilityHandler
{
	// Token: 0x06003300 RID: 13056 RVA: 0x00122828 File Offset: 0x00120A28
	public DistanceAbilityHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x00122834 File Offset: 0x00120A34
	public override bool ShouldFireAbility()
	{
		float sqrMagnitude = (this._context.controller.transform.position - this._context.target.transform.position).sqrMagnitude;
		return base.Action.minDistance * base.Action.minDistance <= sqrMagnitude && sqrMagnitude <= base.Action.maxDistance * base.Action.maxDistance;
	}

	// Token: 0x06003302 RID: 13058 RVA: 0x001228B8 File Offset: 0x00120AB8
	public override void OnUpdate()
	{
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x001228BC File Offset: 0x00120ABC
	public override void OnAbilityFired()
	{
	}
}
