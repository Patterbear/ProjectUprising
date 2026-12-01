using System;
using UnityEngine;

// Token: 0x020004F7 RID: 1271
public class EffectDrop : Effect
{
	// Token: 0x060029F2 RID: 10738 RVA: 0x000F6F04 File Offset: 0x000F5104
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		this._effectModel = (model as EffectDropModel).effect;
		this._relativeOffset = (model as EffectDropModel).relativeOffset;
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x000F6F34 File Offset: 0x000F5134
	protected override void Reset()
	{
		base.Reset();
		this._relativeOffset = Vector3.zero;
		this._effectModel = null;
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x000F6F50 File Offset: 0x000F5150
	protected override void ApplyToTarget(GameObject target)
	{
		if (this._effectModel != null && target != null)
		{
			EffectContext effectContext = this.CreateContext((!(base.Model as EffectDropModel).dropAtTarget) ? base.Owner.transform.position : ((!(base.Target == null)) ? base.Target.transform.position : base.Context.TargetPosition));
			if (effectContext != null)
			{
				this._effectModel.CreateAndCast(base.Owner, effectContext.TargetPosition, effectContext);
			}
		}
	}

	// Token: 0x060029F5 RID: 10741 RVA: 0x000F6FFC File Offset: 0x000F51FC
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		if (this._effectModel != null)
		{
			EffectContext effectContext = this.CreateContext((!(base.Model as EffectDropModel).dropAtTarget) ? base.Owner.transform.position : ((!(base.Target == null)) ? base.Target.transform.position : base.Context.TargetPosition));
			if (effectContext != null)
			{
				this._effectModel.CreateAndCast(base.Owner, effectContext.TargetPosition, effectContext);
			}
		}
	}

	// Token: 0x060029F6 RID: 10742 RVA: 0x000F709C File Offset: 0x000F529C
	private EffectContext CreateContext(Vector3 targetPosition)
	{
		if (base.Context.Source == null)
		{
			DebugSystem.LogError("Trying to drop effect with a bad Context.Source");
			DebugSystem.LogError("Context.Target is " + base.Context.Target);
			DebugSystem.LogError("Context Reference is Alive? " + base.Context.IsRefAlive);
		}
		else
		{
			EffectContext effectContext = EffectContext.Create();
			if (!(base.Context.Source == null))
			{
				Vector3 normalized = (targetPosition - base.Context.SourcePosition).normalized;
				targetPosition += GameUtils.CalculateOffsetVectorWRTForward(normalized, this._relativeOffset);
				effectContext.Initialize(base.Context.Source, targetPosition, null);
				effectContext.LinkContextValues(base.Context);
				return effectContext;
			}
			DebugSystem.LogError("Context source is null on this projectile after creating a new context!");
		}
		return null;
	}

	// Token: 0x04003370 RID: 13168
	private EffectModel _effectModel;

	// Token: 0x04003371 RID: 13169
	private Vector3 _relativeOffset;
}
