using System;
using UnityEngine;

// Token: 0x02000648 RID: 1608
[AbilityTargetHandler(eAbilityTargetHandlers.Ranged)]
public class RangedAbilityTargetHandler : AbilityTargetHandler
{
	// Token: 0x06003314 RID: 13076 RVA: 0x00122BAC File Offset: 0x00120DAC
	public RangedAbilityTargetHandler(AbilityHandlerContext context) : base(context)
	{
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x00122BB8 File Offset: 0x00120DB8
	public override Vector3 GetTargetPosition()
	{
		Vector3 zero = Vector3.zero;
		if (this._context.controller is EnemyController)
		{
			((EnemyController)this._context.controller).GetBestRangedPosition(this._context.target.transform.position, out zero);
		}
		return zero;
	}

	// Token: 0x06003316 RID: 13078 RVA: 0x00122C10 File Offset: 0x00120E10
	public override GameObject GetTargetGameObject()
	{
		return null;
	}

	// Token: 0x06003317 RID: 13079 RVA: 0x00122C14 File Offset: 0x00120E14
	public override void OnUpdate()
	{
	}

	// Token: 0x06003318 RID: 13080 RVA: 0x00122C18 File Offset: 0x00120E18
	public override void OnAbilityFired()
	{
	}
}
