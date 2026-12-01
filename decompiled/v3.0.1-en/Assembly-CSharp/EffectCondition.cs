using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F1 RID: 1265
public class EffectCondition : Effect
{
	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x060029C0 RID: 10688 RVA: 0x000F5E60 File Offset: 0x000F4060
	// (set) Token: 0x060029C1 RID: 10689 RVA: 0x000F5E68 File Offset: 0x000F4068
	public ConditionComponent.eCondition Condition { get; private set; }

	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x060029C2 RID: 10690 RVA: 0x000F5E74 File Offset: 0x000F4074
	// (set) Token: 0x060029C3 RID: 10691 RVA: 0x000F5E7C File Offset: 0x000F407C
	private bool IsSuppressed { get; set; }

	// Token: 0x060029C4 RID: 10692 RVA: 0x000F5E88 File Offset: 0x000F4088
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectConditionModel effectConditionModel = (EffectConditionModel)model;
		this.Condition = effectConditionModel.condition;
	}

	// Token: 0x060029C5 RID: 10693 RVA: 0x000F5EB4 File Offset: 0x000F40B4
	protected override void Reset()
	{
		base.Reset();
		this.IsSuppressed = false;
		this.Condition = ConditionComponent.eCondition.Stun;
	}

	// Token: 0x060029C6 RID: 10694 RVA: 0x000F5ECC File Offset: 0x000F40CC
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		editorInfo.Add("Condition", Enum.GetName(typeof(ConditionComponent.eCondition), this.Condition));
		return editorInfo;
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x000F5F08 File Offset: 0x000F4108
	public override void Start()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		EffectConditionModel effectConditionModel = base.Model as EffectConditionModel;
		float num4;
		float num3;
		float num2;
		float num = num2 = (num3 = (num4 = 0f));
		if (base.Context.Source != null)
		{
			StatsComponent sourceStatsComponent = base.Context.SourceStatsComponent;
			if (sourceStatsComponent != null)
			{
				num2 = sourceStatsComponent.Control.Value;
				num = sourceStatsComponent.ControlRating.GetRatingValue(sourceStatsComponent.Level);
			}
		}
		Component receiverComponent = base.GetReceiverComponent();
		if (receiverComponent != null)
		{
			if (!base.IsTargetOnNavmesh())
			{
				this.Remove();
				return;
			}
			StatsComponent component = receiverComponent.gameObject.GetComponent<StatsComponent>();
			if (component != null)
			{
				num3 = component.Resistance.Value;
				num4 = component.ResistanceRating.GetRatingValue(component.Level);
			}
		}
		float num5 = Mathf.Max(0f, 1f + (num2 + num - num3 - num4));
		if (num5 != 1f)
		{
			Debug.Log("ECondition Duration Modifier: " + num5);
		}
		base.Duration *= num5;
		if (!effectConditionModel.ignoreCCImmunity)
		{
			List<ConditionComponent.eCondition> conditionImmunities = conditionComponent.GetConditionImmunities();
			if (conditionImmunities != null)
			{
				for (int i = 0; i < conditionImmunities.Count; i++)
				{
					ConditionComponent.eCondition eCondition = conditionImmunities[i];
					if (eCondition == this.Condition)
					{
						if (!effectConditionModel.halfDurationIfImmune)
						{
							conditionComponent.ShowImmunityText(new ConditionComponent.eCondition?(this.Condition));
							this.Remove();
							return;
						}
						if (!base.IsPermanent)
						{
							base.Duration /= 2f;
						}
					}
				}
			}
		}
		if (!conditionComponent.IsSuppressed(this.Condition))
		{
			this.ApplyCondition();
		}
		else
		{
			this.IsSuppressed = true;
		}
	}

	// Token: 0x060029C8 RID: 10696 RVA: 0x000F60F0 File Offset: 0x000F42F0
	protected override void UpdateEffect()
	{
		base.UpdateEffect();
		if (this.IsSuppressed)
		{
			ConditionComponent conditionComponent = this.GetConditionComponent();
			if (!conditionComponent.IsSuppressed(this.Condition))
			{
				this.IsSuppressed = false;
				this.ApplyCondition();
			}
		}
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x000F6134 File Offset: 0x000F4334
	private void ApplyCondition()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.ConditionApplied, conditionComponent.gameObject, conditionComponent.gameObject, (float)this.Condition);
		}
		conditionComponent.ApplyCondition(this);
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x000F6188 File Offset: 0x000F4388
	protected override void Stop()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		if (!conditionComponent.IsSuppressed(this.Condition))
		{
			conditionComponent.RemoveCondition(this);
		}
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.ConditionRemoved, conditionComponent.gameObject, conditionComponent.gameObject, (float)this.Condition);
		}
	}

	// Token: 0x060029CB RID: 10699 RVA: 0x000F61EC File Offset: 0x000F43EC
	private ConditionComponent GetConditionComponent()
	{
		return base.GetReceiverComponent() as ConditionComponent;
	}
}
