using System;

// Token: 0x0200063B RID: 1595
public abstract class AbilityPreparationHandler : AbilityHandler<FUSION_PrepareToCastAbility>
{
	// Token: 0x060032EB RID: 13035 RVA: 0x00122588 File Offset: 0x00120788
	public AbilityPreparationHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x060032EC RID: 13036
	public abstract void Prepare();

	// Token: 0x04003AF5 RID: 15093
	public Action OnPreparationOver;
}
