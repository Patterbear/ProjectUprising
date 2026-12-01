using System;

// Token: 0x0200063E RID: 1598
public abstract class AbilitySelectionHandler : AbilityHandler<FUSION_CheckAbility>
{
	// Token: 0x060032EF RID: 13039 RVA: 0x00122624 File Offset: 0x00120824
	public AbilitySelectionHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x060032F0 RID: 13040
	public abstract Ability Select();
}
