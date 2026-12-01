using System;
using UnityEngine;

// Token: 0x020004FA RID: 1274
public class EffectFaceTarget : Effect
{
	// Token: 0x06002A05 RID: 10757 RVA: 0x000F74E4 File Offset: 0x000F56E4
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x000F74F0 File Offset: 0x000F56F0
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002A07 RID: 10759 RVA: 0x000F74F8 File Offset: 0x000F56F8
	public override void Start()
	{
		this.UpdateEffect();
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x000F7500 File Offset: 0x000F5700
	protected override void Stop()
	{
	}

	// Token: 0x06002A09 RID: 10761 RVA: 0x000F7504 File Offset: 0x000F5704
	protected override void UpdateEffect()
	{
		if (base.Context.Ability != null)
		{
			Vector3 vector = (!(base.Context.Target != null)) ? base.Context.TargetPosition : base.Context.Target.transform.position;
			if (vector != Vector3.zero)
			{
				vector.y = base.Context.Source.transform.position.y;
				base.Owner.transform.LookAt(vector, Vector3.up);
			}
		}
	}

	// Token: 0x06002A0A RID: 10762 RVA: 0x000F75A8 File Offset: 0x000F57A8
	public void Revert()
	{
	}

	// Token: 0x06002A0B RID: 10763 RVA: 0x000F75AC File Offset: 0x000F57AC
	private void Apply()
	{
	}
}
