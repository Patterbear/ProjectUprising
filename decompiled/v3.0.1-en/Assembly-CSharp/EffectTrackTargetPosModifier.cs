using System;
using UnityEngine;

// Token: 0x02000514 RID: 1300
public class EffectTrackTargetPosModifier : Effect
{
	// Token: 0x06002AC1 RID: 10945 RVA: 0x000FC538 File Offset: 0x000FA738
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002AC2 RID: 10946 RVA: 0x000FC544 File Offset: 0x000FA744
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x000FC54C File Offset: 0x000FA74C
	public override void Start()
	{
		this.UpdateEffect();
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x000FC554 File Offset: 0x000FA754
	protected override void Stop()
	{
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x000FC558 File Offset: 0x000FA758
	protected override void UpdateEffect()
	{
		if (base.Context.Ability != null && base.Context.Target != null)
		{
			if (base.Context.Ability.GetPreparingTarget() != Vector3.zero)
			{
				base.Context.Target.transform.position = base.Context.Ability.GetPreparingTarget();
			}
			else
			{
				base.Context.Target.transform.position = new Vector3(0f, 1000000f, 0f);
			}
		}
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x000FC600 File Offset: 0x000FA800
	public void Revert()
	{
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x000FC604 File Offset: 0x000FA804
	private void Apply()
	{
	}
}
