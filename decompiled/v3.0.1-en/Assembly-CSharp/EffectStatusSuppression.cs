using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000512 RID: 1298
public class EffectStatusSuppression : Effect
{
	// Token: 0x06002AB4 RID: 10932 RVA: 0x000FC108 File Offset: 0x000FA308
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectStatusSuppressionModel effectStatusSuppressionModel = model as EffectStatusSuppressionModel;
		this._conditionSuppression = effectStatusSuppressionModel.conditionSuppressions;
		this._buffSuppression = effectStatusSuppressionModel.buffSuppressions;
		this._dotSuppression = effectStatusSuppressionModel.dotSuppressions;
	}

	// Token: 0x06002AB5 RID: 10933 RVA: 0x000FC14C File Offset: 0x000FA34C
	protected override void Reset()
	{
		base.Reset();
	}

	// Token: 0x06002AB6 RID: 10934 RVA: 0x000FC154 File Offset: 0x000FA354
	public override void Start()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		for (int i = 0; i < this._conditionSuppression.Count; i++)
		{
			conditionComponent.AddTempConditionSuppression(this._conditionSuppression[i]);
		}
		for (int j = 0; j < this._buffSuppression.Count; j++)
		{
			conditionComponent.AddTempBuffSuppression(this._buffSuppression[j]);
		}
		for (int k = 0; k < this._dotSuppression.Count; k++)
		{
			conditionComponent.AddTempDoTSuppression(this._dotSuppression[k]);
		}
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x000FC1F4 File Offset: 0x000FA3F4
	protected override void Stop()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		for (int i = 0; i < this._conditionSuppression.Count; i++)
		{
			conditionComponent.RemoveTempConditionSuppression(this._conditionSuppression[i]);
		}
		for (int j = 0; j < this._buffSuppression.Count; j++)
		{
			conditionComponent.RemoveTempBuffSuppression(this._buffSuppression[j]);
		}
		for (int k = 0; k < this._dotSuppression.Count; k++)
		{
			conditionComponent.RemoveTempDoTSuppression(this._dotSuppression[k]);
		}
	}

	// Token: 0x06002AB8 RID: 10936 RVA: 0x000FC294 File Offset: 0x000FA494
	private ConditionComponent GetConditionComponent()
	{
		return base.GetReceiverComponent() as ConditionComponent;
	}

	// Token: 0x040033E8 RID: 13288
	private List<ConditionComponent.eCondition> _conditionSuppression = new List<ConditionComponent.eCondition>();

	// Token: 0x040033E9 RID: 13289
	private List<EffectBuff.eEditorBuffType> _buffSuppression = new List<EffectBuff.eEditorBuffType>();

	// Token: 0x040033EA RID: 13290
	private List<EffectDoT.eType> _dotSuppression = new List<EffectDoT.eType>();
}
