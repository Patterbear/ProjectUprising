using System;
using UnityEngine;

// Token: 0x02000641 RID: 1601
public abstract class AbilityTargetHandler : AbilityHandler<FUSION_HandleAbility>
{
	// Token: 0x060032F3 RID: 13043 RVA: 0x001226C0 File Offset: 0x001208C0
	public AbilityTargetHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x060032F4 RID: 13044
	public abstract GameObject GetTargetGameObject();

	// Token: 0x060032F5 RID: 13045
	public abstract Vector3 GetTargetPosition();
}
