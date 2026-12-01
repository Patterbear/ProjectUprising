using System;

// Token: 0x02000634 RID: 1588
public abstract class AbilityHandler<T> where T : FUSION_AIAction
{
	// Token: 0x060032E0 RID: 13024 RVA: 0x0012247C File Offset: 0x0012067C
	public AbilityHandler(AbilityHandlerContext context)
	{
		this._context = context;
		this.Action = (T)((object)this._context.action);
	}

	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x060032E1 RID: 13025 RVA: 0x001224A4 File Offset: 0x001206A4
	// (set) Token: 0x060032E2 RID: 13026 RVA: 0x001224AC File Offset: 0x001206AC
	private protected T Action { protected get; private set; }

	// Token: 0x060032E3 RID: 13027
	public abstract void OnUpdate();

	// Token: 0x060032E4 RID: 13028
	public abstract void OnAbilityFired();

	// Token: 0x04003AEC RID: 15084
	protected AbilityHandlerContext _context;
}
