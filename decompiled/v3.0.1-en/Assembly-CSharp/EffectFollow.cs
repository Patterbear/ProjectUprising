using System;
using UnityEngine;

// Token: 0x020004FC RID: 1276
public class EffectFollow : Effect
{
	// Token: 0x06002A10 RID: 10768 RVA: 0x000F7610 File Offset: 0x000F5810
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		if (owner != null)
		{
			this._locomotion = owner.GetComponent<LocomotionComponentAPP>();
		}
	}

	// Token: 0x06002A11 RID: 10769 RVA: 0x000F7634 File Offset: 0x000F5834
	public override void Start()
	{
		base.Start();
		if (!base.Context.Ability.Model.canMoveWhileCasting)
		{
			this.Remove();
		}
	}

	// Token: 0x06002A12 RID: 10770 RVA: 0x000F7668 File Offset: 0x000F5868
	protected override void UpdateEffect()
	{
		base.UpdateEffect();
		this._locomotion.Destination = ((!base.Context.Target) ? base.Context.TargetPosition : base.Context.Target.transform.position);
	}

	// Token: 0x06002A13 RID: 10771 RVA: 0x000F76C0 File Offset: 0x000F58C0
	protected override void Stop()
	{
		base.Stop();
		this._locomotion.Stop();
	}

	// Token: 0x04003377 RID: 13175
	private ILocomotionComponent _locomotion;
}
