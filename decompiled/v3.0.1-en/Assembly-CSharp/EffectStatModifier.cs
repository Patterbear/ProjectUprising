using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000511 RID: 1297
public class EffectStatModifier : Effect
{
	// Token: 0x06002AAD RID: 10925 RVA: 0x000FBF40 File Offset: 0x000FA140
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectStatModifierModel effectStatModifierModel = (EffectStatModifierModel)model;
		if (effectStatModifierModel.statModifierModel != null)
		{
			this._affectedStat = effectStatModifierModel.statModifierModel.affectedStat;
			this._combinationType = effectStatModifierModel.statModifierModel.combinationType;
			this._modifier = effectStatModifierModel.statModifierModel.amountFormula.CreateLinkedEffectValue(owner, context, this);
			this._parameter = effectStatModifierModel.statModifierModel.parameter;
		}
	}

	// Token: 0x06002AAE RID: 10926 RVA: 0x000FBFB4 File Offset: 0x000FA1B4
	protected override void Reset()
	{
		base.Reset();
		this._modifier = null;
		this._affectedStat = eStatType.MaxHitPoints;
		this._combinationType = StatModifier.eCombinationType.Add;
		this._statModifier = null;
	}

	// Token: 0x06002AAF RID: 10927 RVA: 0x000FBFE4 File Offset: 0x000FA1E4
	public override void Start()
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent != null && this._modifier != null)
		{
			this._statModifier = new StatModifier("Stat Modifier Effect", this._affectedStat, this._modifier.Value, this._combinationType);
			this._statModifier.MetaStatParameter = this._parameter;
			statsComponent.AddModifier(this._statModifier);
		}
	}

	// Token: 0x06002AB0 RID: 10928 RVA: 0x000FC058 File Offset: 0x000FA258
	protected override void Stop()
	{
		StatsComponent statsComponent = this.GetStatsComponent();
		if (statsComponent != null)
		{
			statsComponent.RemoveModifier(this._statModifier);
			this._statModifier = null;
		}
	}

	// Token: 0x06002AB1 RID: 10929 RVA: 0x000FC08C File Offset: 0x000FA28C
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		editorInfo.Add("Modifier", this._statModifier.Value * 100f + "%");
		return editorInfo;
	}

	// Token: 0x06002AB2 RID: 10930 RVA: 0x000FC0CC File Offset: 0x000FA2CC
	private StatsComponent GetStatsComponent()
	{
		return base.GetReceiverComponent() as StatsComponent;
	}

	// Token: 0x040033E3 RID: 13283
	protected IReferencedValue<float> _modifier;

	// Token: 0x040033E4 RID: 13284
	protected eStatType _affectedStat;

	// Token: 0x040033E5 RID: 13285
	protected StatModifier.eCombinationType _combinationType;

	// Token: 0x040033E6 RID: 13286
	protected StatModifier _statModifier;

	// Token: 0x040033E7 RID: 13287
	protected int _parameter;
}
