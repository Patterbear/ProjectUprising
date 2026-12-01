using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200050C RID: 1292
public class EffectSequence : Effect
{
	// Token: 0x06002A8B RID: 10891 RVA: 0x000FB49C File Offset: 0x000F969C
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		this._activeEffectIndex = 0;
	}

	// Token: 0x06002A8C RID: 10892 RVA: 0x000FB4B0 File Offset: 0x000F96B0
	protected override void Reset()
	{
		base.Reset();
		this._activeEffectIndex = 0;
		this._activeEffect = null;
	}

	// Token: 0x06002A8D RID: 10893 RVA: 0x000FB4C8 File Offset: 0x000F96C8
	public override void Start()
	{
		this.CastNext();
	}

	// Token: 0x06002A8E RID: 10894 RVA: 0x000FB4D0 File Offset: 0x000F96D0
	protected override void Stop()
	{
		if (this._activeEffect != null)
		{
			this._activeEffect.Remove();
		}
	}

	// Token: 0x06002A8F RID: 10895 RVA: 0x000FB4E8 File Offset: 0x000F96E8
	protected override void UpdateEffect()
	{
		if (this._activeEffect != null)
		{
			if (this._activeEffect.IsFinished || this._activeEffect.IsInstant)
			{
				this.CastNext();
			}
		}
		else
		{
			this.Remove();
		}
	}

	// Token: 0x06002A90 RID: 10896 RVA: 0x000FB534 File Offset: 0x000F9734
	private void CastNext()
	{
		GameObject target = base.Context.Target;
		List<EffectModel> effects = (base.Model as EffectSequenceModel).effects;
		if (this._activeEffectIndex >= effects.Count)
		{
			this._activeEffect = null;
			return;
		}
		if (target != null)
		{
			this._activeEffect = effects[this._activeEffectIndex].CreateAndCast(base.Owner, target, base.Context);
		}
		else
		{
			this._activeEffect = effects[this._activeEffectIndex].CreateAndCast(base.Owner, base.Context.TargetPosition, base.Context);
		}
		this._activeEffectIndex++;
	}

	// Token: 0x040033D1 RID: 13265
	private int _activeEffectIndex;

	// Token: 0x040033D2 RID: 13266
	private Effect _activeEffect;
}
