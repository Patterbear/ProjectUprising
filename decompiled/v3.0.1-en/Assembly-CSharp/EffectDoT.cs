using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F5 RID: 1269
public class EffectDoT : Effect
{
	// Token: 0x170005EE RID: 1518
	// (get) Token: 0x060029E2 RID: 10722 RVA: 0x000F6AB4 File Offset: 0x000F4CB4
	public int Stacks
	{
		get
		{
			return this._stacks;
		}
	}

	// Token: 0x170005EF RID: 1519
	// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000F6ABC File Offset: 0x000F4CBC
	public EffectDoT.eType Type
	{
		get
		{
			return this._dotType;
		}
	}

	// Token: 0x170005F0 RID: 1520
	// (get) Token: 0x060029E4 RID: 10724 RVA: 0x000F6AC4 File Offset: 0x000F4CC4
	// (set) Token: 0x060029E5 RID: 10725 RVA: 0x000F6ACC File Offset: 0x000F4CCC
	public bool IsDoTActive { get; private set; }

	// Token: 0x060029E6 RID: 10726 RVA: 0x000F6AD8 File Offset: 0x000F4CD8
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectDoTModel effectDoTModel = model as EffectDoTModel;
		this._stacksLinkedValue = effectDoTModel.stacksFormula.CreateValue(owner, context, this);
		this._dotType = effectDoTModel.dotType;
		this._dotData = GlobalBuffData.Instance.GetDoTData(this._dotType);
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x000F6B2C File Offset: 0x000F4D2C
	protected override void Reset()
	{
		base.Reset();
		this._dotType = EffectDoT.eType.Burn;
		this._stacksLinkedValue = null;
		this._stacks = 0;
		this._underlyingResourceEffect = null;
		this._dotData = null;
		this.IsDoTActive = false;
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x000F6B6C File Offset: 0x000F4D6C
	public override void Start()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		List<EffectDoT.eType> doTImmunities = conditionComponent.GetDoTImmunities();
		if (doTImmunities != null)
		{
			for (int i = 0; i < doTImmunities.Count; i++)
			{
				EffectDoT.eType eType = doTImmunities[i];
				if (eType == this.Type)
				{
					conditionComponent.ShowImmunityText(new EffectDoT.eType?(eType));
					this.Remove();
					return;
				}
			}
		}
		this._stacks = Math.Min((int)this._stacksLinkedValue.Value, GlobalBuffData.Instance.maxDoTStacks);
		EffectDoT effectDoT = this.GetConditionComponent().FindDot(base.Owner, this._dotType, this);
		if (effectDoT != null)
		{
			effectDoT.AddStacks(this);
			return;
		}
		EffectResourceChangeModel effectResourceChangeModel = ScriptableObject.CreateInstance<EffectResourceChangeModel>();
		effectResourceChangeModel.targetType = base.Model.targetType;
		effectResourceChangeModel.resourceType = eResourceType.Health;
		effectResourceChangeModel.duration = -1f;
		effectResourceChangeModel.interval = this._dotData.interval;
		effectResourceChangeModel.amount = this._dotData.hpAmount;
		effectResourceChangeModel.elementalType = this._dotData.elementalType;
		base.Context["DoTStacks"] = new float?((float)this._stacks);
		this._underlyingResourceEffect = (EffectResourceChange)effectResourceChangeModel.CreateAndCast(base.Owner, base.Context.Target, base.Context);
		this._underlyingResourceEffect.Label = this._dotType + " Damage";
		if (this.GetConditionComponent().IsSuppressed(this._dotType))
		{
			this.SuppressDoT();
		}
		this.IsDoTActive = true;
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.DoTApplied, conditionComponent.gameObject, conditionComponent.gameObject, (float)this._dotData.type);
		}
		if (base.Model == null)
		{
			return;
		}
		this.UpdateConditionComponent();
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x000F6D5C File Offset: 0x000F4F5C
	protected override void Stop()
	{
		if (this._underlyingResourceEffect != null)
		{
			this._underlyingResourceEffect.Remove();
		}
		this.IsDoTActive = false;
		this.UpdateConditionComponent();
		ConditionComponent conditionComponent = this.GetConditionComponent();
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.DoTRemoved, conditionComponent.gameObject, conditionComponent.gameObject, (float)this._dotData.type);
		}
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x000F6DD0 File Offset: 0x000F4FD0
	public void SuppressDoT()
	{
		if (this._underlyingResourceEffect != null)
		{
			this._underlyingResourceEffect.SuppressEffect();
		}
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x000F6DE8 File Offset: 0x000F4FE8
	public void StopDoTSuppression()
	{
		if (this._underlyingResourceEffect != null)
		{
			this._underlyingResourceEffect.StopSuppression();
		}
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x000F6E00 File Offset: 0x000F5000
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		editorInfo.Add("DoT Type", this._dotType.ToString());
		editorInfo.Add("Stacks", this._stacks.ToString());
		return editorInfo;
	}

	// Token: 0x060029ED RID: 10733 RVA: 0x000F6E48 File Offset: 0x000F5048
	private StatsComponent GetStatsComponent()
	{
		return base.Context.Target.GetComponent<StatsComponent>();
	}

	// Token: 0x060029EE RID: 10734 RVA: 0x000F6E5C File Offset: 0x000F505C
	private ConditionComponent GetConditionComponent()
	{
		return base.GetReceiverComponent() as ConditionComponent;
	}

	// Token: 0x060029EF RID: 10735 RVA: 0x000F6E6C File Offset: 0x000F506C
	private void AddStacks(EffectDoT other)
	{
		this._stacks += other.Stacks;
		this._stacks = Math.Min(this._stacks, GlobalBuffData.Instance.maxDoTStacks);
		base.Context["DoTStacks"] = new float?((float)this._stacks);
		base.Duration = Mathf.Max(other.Duration, base.Duration);
		base.ResetTime();
		other.Remove();
	}

	// Token: 0x060029F0 RID: 10736 RVA: 0x000F6EE8 File Offset: 0x000F50E8
	private void UpdateConditionComponent()
	{
		this.GetConditionComponent().UpdateDoTStacks(this._dotType);
	}

	// Token: 0x04003366 RID: 13158
	private EffectDoT.eType _dotType;

	// Token: 0x04003367 RID: 13159
	private IReferencedValue<float> _stacksLinkedValue;

	// Token: 0x04003368 RID: 13160
	private int _stacks;

	// Token: 0x04003369 RID: 13161
	private EffectResourceChange _underlyingResourceEffect;

	// Token: 0x0400336A RID: 13162
	private GlobalDoTDataElement _dotData;

	// Token: 0x020004F6 RID: 1270
	public enum eType
	{
		// Token: 0x0400336D RID: 13165
		Burn,
		// Token: 0x0400336E RID: 13166
		Bleed,
		// Token: 0x0400336F RID: 13167
		Poison
	}
}
