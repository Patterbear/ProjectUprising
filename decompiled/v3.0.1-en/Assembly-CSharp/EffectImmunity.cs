using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004FF RID: 1279
public class EffectImmunity : Effect
{
	// Token: 0x06002A21 RID: 10785 RVA: 0x000F7A68 File Offset: 0x000F5C68
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectImmunityModel effectImmunityModel = model as EffectImmunityModel;
		this._conditionImmunities = effectImmunityModel.conditionImmunities;
		this._dotImmunities = effectImmunityModel.dotImmunities;
		this._buffImmunities = effectImmunityModel.buffImmunities;
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x000F7AAC File Offset: 0x000F5CAC
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x000F7AB4 File Offset: 0x000F5CB4
	public override void Start()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		for (int i = 0; i < this._conditionImmunities.Count; i++)
		{
			conditionComponent.AddTempConditionImmunity(this._conditionImmunities[i]);
		}
		for (int j = 0; j < this._dotImmunities.Count; j++)
		{
			conditionComponent.AddTempDoTImmunity(this._dotImmunities[j]);
		}
		for (int k = 0; k < this._buffImmunities.Count; k++)
		{
			conditionComponent.AddTempBuffImmunity(this._buffImmunities[k]);
		}
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x000F7B54 File Offset: 0x000F5D54
	protected override void Stop()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		for (int i = 0; i < this._conditionImmunities.Count; i++)
		{
			conditionComponent.RemoveTempConditionImmunity(this._conditionImmunities[i]);
		}
		for (int j = 0; j < this._dotImmunities.Count; j++)
		{
			conditionComponent.RemoveTempDoTImmunity(this._dotImmunities[j]);
		}
		for (int k = 0; k < this._buffImmunities.Count; k++)
		{
			conditionComponent.RemoveTempBuffImmunity(this._buffImmunities[k]);
		}
	}

	// Token: 0x06002A25 RID: 10789 RVA: 0x000F7BF4 File Offset: 0x000F5DF4
	private ConditionComponent GetConditionComponent()
	{
		return base.GetReceiverComponent() as ConditionComponent;
	}

	// Token: 0x04003379 RID: 13177
	private List<ConditionComponent.eCondition> _conditionImmunities = new List<ConditionComponent.eCondition>();

	// Token: 0x0400337A RID: 13178
	private List<EffectDoT.eType> _dotImmunities = new List<EffectDoT.eType>();

	// Token: 0x0400337B RID: 13179
	private List<EffectBuff.eEditorBuffType> _buffImmunities = new List<EffectBuff.eEditorBuffType>();
}
