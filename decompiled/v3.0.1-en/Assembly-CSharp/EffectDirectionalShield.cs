using System;
using UnityEngine;

// Token: 0x020004F3 RID: 1267
public class EffectDirectionalShield : Effect
{
	// Token: 0x060029D6 RID: 10710 RVA: 0x000F676C File Offset: 0x000F496C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectDirectionalShieldModel effectDirectionalShieldModel = (EffectDirectionalShieldModel)model;
		this.facing = effectDirectionalShieldModel.facing;
		this.coneAngle = effectDirectionalShieldModel.coneAngle;
		this.reduction = effectDirectionalShieldModel.reductionAmount;
	}

	// Token: 0x060029D7 RID: 10711 RVA: 0x000F67B0 File Offset: 0x000F49B0
	protected override void Reset()
	{
		base.Reset();
		this.facing = 0f;
		this.coneAngle = 0f;
		this.reduction = 0f;
	}

	// Token: 0x04003359 RID: 13145
	public float facing;

	// Token: 0x0400335A RID: 13146
	public float coneAngle;

	// Token: 0x0400335B RID: 13147
	public float reduction;
}
