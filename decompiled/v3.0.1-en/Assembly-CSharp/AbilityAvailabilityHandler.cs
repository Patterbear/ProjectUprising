using System;

// Token: 0x02000632 RID: 1586
public abstract class AbilityAvailabilityHandler : AbilityHandler<FUSION_CheckAbility>
{
	// Token: 0x060032DE RID: 13022 RVA: 0x00122470 File Offset: 0x00120670
	public AbilityAvailabilityHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x060032DF RID: 13023
	public abstract bool ShouldFireAbility();
}
