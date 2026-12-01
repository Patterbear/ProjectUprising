using System;
using UnityEngine;

// Token: 0x02000509 RID: 1289
public class EffectRefreshCooldown : Effect
{
	// Token: 0x06002A6E RID: 10862 RVA: 0x000FACF0 File Offset: 0x000F8EF0
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A6F RID: 10863 RVA: 0x000FACFC File Offset: 0x000F8EFC
	protected override void ApplyToTarget(GameObject target)
	{
		base.ApplyToTarget(target);
		if (base.Context != null && base.Context.Ability != null)
		{
			base.Context.Ability.RefreshCooldown();
		}
	}
}
