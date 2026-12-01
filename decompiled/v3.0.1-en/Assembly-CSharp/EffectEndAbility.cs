using System;
using UnityEngine;

// Token: 0x020004F8 RID: 1272
public class EffectEndAbility : Effect
{
	// Token: 0x060029F8 RID: 10744 RVA: 0x000F718C File Offset: 0x000F538C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x000F7198 File Offset: 0x000F5398
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x060029FA RID: 10746 RVA: 0x000F71A0 File Offset: 0x000F53A0
	protected override void ApplyToTarget(GameObject target)
	{
		this.Apply();
	}

	// Token: 0x060029FB RID: 10747 RVA: 0x000F71A8 File Offset: 0x000F53A8
	protected override void ApplyAtPosition(Vector3 position)
	{
		this.Apply();
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x000F71B0 File Offset: 0x000F53B0
	private void Apply()
	{
		if (base.Context.Ability != null)
		{
			base.Context.Ability.EndFinish();
		}
	}
}
