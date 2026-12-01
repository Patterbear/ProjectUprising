using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004FE RID: 1278
public class EffectGroup : Effect
{
	// Token: 0x06002A1A RID: 10778 RVA: 0x000F7740 File Offset: 0x000F5940
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002A1B RID: 10779 RVA: 0x000F774C File Offset: 0x000F594C
	protected override void Reset()
	{
		base.Reset();
		if (this._createdEffects != null)
		{
			this._createdEffects.Clear();
		}
	}

	// Token: 0x06002A1C RID: 10780 RVA: 0x000F776C File Offset: 0x000F596C
	public override void Start()
	{
		if (this._createdEffects == null)
		{
			this._createdEffects = new List<Effect>();
		}
		GameObject target = base.Target;
		if (target != null)
		{
			this.ApplyToTarget(target);
		}
		else
		{
			this.ApplyAtPosition(base.Context.TargetPosition);
		}
	}

	// Token: 0x06002A1D RID: 10781 RVA: 0x000F77C0 File Offset: 0x000F59C0
	protected override void Stop()
	{
		if (this._createdEffects == null)
		{
			return;
		}
		foreach (Effect effect in this._createdEffects)
		{
			if (effect != null)
			{
				effect.Remove();
			}
		}
	}

	// Token: 0x06002A1E RID: 10782 RVA: 0x000F7838 File Offset: 0x000F5A38
	protected override void ApplyToTarget(GameObject target)
	{
		for (int i = 0; i < (base.Model as EffectGroupModel).effects.Count; i++)
		{
			if (null == (base.Model as EffectGroupModel).effects[i])
			{
				string text = "There is a null effect in effect group " + base.Model.name;
				text += ((base.Context.Ability == null) ? string.Empty : (" in " + base.Context.Ability.Model.abilityName));
				Debug.LogWarning(text);
			}
			else
			{
				Effect effect = (base.Model as EffectGroupModel).effects[i].CreateAndCast(base.Owner, target, base.Context);
				if (this._createdEffects != null && effect != null)
				{
					this._createdEffects.Add(effect);
				}
			}
		}
	}

	// Token: 0x06002A1F RID: 10783 RVA: 0x000F7934 File Offset: 0x000F5B34
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		foreach (EffectModel effectModel in (base.Model as EffectGroupModel).effects)
		{
			if (null == effectModel)
			{
				string text = "There is a null effect in effect group " + base.Model.name;
				text += ((base.Context.Ability == null) ? string.Empty : (" in " + base.Context.Ability.Model.abilityName));
				Debug.LogWarning(text);
			}
			else
			{
				Effect effect = effectModel.CreateAndCast(base.Owner, targetPosition, base.Context);
				if (this._createdEffects != null && effect != null)
				{
					this._createdEffects.Add(effect);
				}
			}
		}
	}

	// Token: 0x04003378 RID: 13176
	private List<Effect> _createdEffects = new List<Effect>();
}
