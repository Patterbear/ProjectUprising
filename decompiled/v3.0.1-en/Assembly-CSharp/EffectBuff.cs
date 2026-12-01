using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004ED RID: 1261
public class EffectBuff : Effect
{
	// Token: 0x170005E7 RID: 1511
	// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000F53F4 File Offset: 0x000F35F4
	public BuffCondition.eBuffType BuffType
	{
		get
		{
			return this._buffType;
		}
	}

	// Token: 0x170005E8 RID: 1512
	// (get) Token: 0x060029A6 RID: 10662 RVA: 0x000F53FC File Offset: 0x000F35FC
	public int Stacks
	{
		get
		{
			return this._stacks;
		}
	}

	// Token: 0x170005E9 RID: 1513
	// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000F5404 File Offset: 0x000F3604
	public EffectBuff.eEditorBuffType editorBuffType
	{
		get
		{
			return this._editorBuffType;
		}
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x000F540C File Offset: 0x000F360C
	public static EffectBuff.eEditorBuffType ToEditorBuffType(BuffCondition.eBuffType type, int value)
	{
		EffectBuff.eEditorBuffType result;
		switch (type)
		{
		case BuffCondition.eBuffType.Damage:
			result = ((value <= 0) ? EffectBuff.eEditorBuffType.Weaken : EffectBuff.eEditorBuffType.Strengthen);
			break;
		case BuffCondition.eBuffType.Speed:
			result = ((value <= 0) ? EffectBuff.eEditorBuffType.Slow : EffectBuff.eEditorBuffType.Haste);
			break;
		case BuffCondition.eBuffType.Armor:
			result = ((value <= 0) ? EffectBuff.eEditorBuffType.Imperil : EffectBuff.eEditorBuffType.Armor);
			break;
		case BuffCondition.eBuffType.Chilled:
			result = EffectBuff.eEditorBuffType.Chilled;
			break;
		case BuffCondition.eBuffType.Dodge:
			result = ((value <= 0) ? EffectBuff.eEditorBuffType.Marked : EffectBuff.eEditorBuffType.Obscured);
			break;
		case BuffCondition.eBuffType.Accuracy:
			result = ((value <= 0) ? EffectBuff.eEditorBuffType.Inaccurate : EffectBuff.eEditorBuffType.Accuracy);
			break;
		default:
			result = EffectBuff.eEditorBuffType.Strengthen;
			Debug.LogWarning("EffectBuff::ToEditorBuffType - We don't support the conversion of: " + type + " to an editor type.");
			break;
		}
		return result;
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x000F54D0 File Offset: 0x000F36D0
	public static BuffCondition.eBuffType ToConditionBuffType(EffectBuff.eEditorBuffType type, ref int stacks)
	{
		BuffCondition.eBuffType result;
		switch (type)
		{
		case EffectBuff.eEditorBuffType.Strengthen:
			result = BuffCondition.eBuffType.Damage;
			break;
		case EffectBuff.eEditorBuffType.Weaken:
			result = BuffCondition.eBuffType.Damage;
			stacks *= -1;
			break;
		case EffectBuff.eEditorBuffType.Haste:
			result = BuffCondition.eBuffType.Speed;
			break;
		case EffectBuff.eEditorBuffType.Slow:
			result = BuffCondition.eBuffType.Speed;
			stacks *= -1;
			break;
		case EffectBuff.eEditorBuffType.Armor:
			result = BuffCondition.eBuffType.Armor;
			break;
		case EffectBuff.eEditorBuffType.Imperil:
			result = BuffCondition.eBuffType.Armor;
			stacks *= -1;
			break;
		case EffectBuff.eEditorBuffType.Chilled:
			result = BuffCondition.eBuffType.Chilled;
			stacks *= -1;
			break;
		case EffectBuff.eEditorBuffType.Obscured:
			result = BuffCondition.eBuffType.Dodge;
			break;
		case EffectBuff.eEditorBuffType.Marked:
			result = BuffCondition.eBuffType.Dodge;
			stacks *= -1;
			break;
		case EffectBuff.eEditorBuffType.Accuracy:
			result = BuffCondition.eBuffType.Accuracy;
			break;
		case EffectBuff.eEditorBuffType.Inaccurate:
			result = BuffCondition.eBuffType.Accuracy;
			stacks *= -1;
			break;
		default:
			result = BuffCondition.eBuffType.Damage;
			Debug.LogWarning("EffectBuff::ToConditionBuffType - We don't support the conversion of: " + type + " to an condition type.");
			break;
		}
		return result;
	}

	// Token: 0x060029AA RID: 10666 RVA: 0x000F55AC File Offset: 0x000F37AC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
		EffectBuffModel effectBuffModel = model as EffectBuffModel;
		this._stacksLinkedValue = effectBuffModel.stacksFormula.CreateValue(owner, context, this);
		this._stacks = Math.Min((int)this._stacksLinkedValue.Value, GlobalBuffData.Instance.maxBuffStacks);
		this._editorBuffType = effectBuffModel.buffType;
		this._buffType = EffectBuff.ToConditionBuffType(this._editorBuffType, ref this._stacks);
	}

	// Token: 0x060029AB RID: 10667 RVA: 0x000F5624 File Offset: 0x000F3824
	protected override void Reset()
	{
		base.Reset();
		this._buffType = BuffCondition.eBuffType.Damage;
		this._editorBuffType = EffectBuff.eEditorBuffType.Strengthen;
		this._stacksLinkedValue = null;
		this._stacks = 0;
	}

	// Token: 0x060029AC RID: 10668 RVA: 0x000F5654 File Offset: 0x000F3854
	public override void Start()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		List<EffectBuff.eEditorBuffType> buffImmunities = conditionComponent.GetBuffImmunities();
		if (buffImmunities != null)
		{
			for (int i = 0; i < buffImmunities.Count; i++)
			{
				if (buffImmunities[i] == this._editorBuffType)
				{
					conditionComponent.ShowImmunityText(this._editorBuffType);
					this.Remove();
					return;
				}
			}
		}
		this._applied = true;
		conditionComponent.StartBuff(this);
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.BuffApplied, conditionComponent.gameObject, conditionComponent.gameObject, (float)this._editorBuffType);
		}
		if (base.Model == null)
		{
			return;
		}
		EventManager.instance.Raise(new BuffEffectEvent(base.Context.Source, base.Context.Target, this._editorBuffType));
	}

	// Token: 0x060029AD RID: 10669 RVA: 0x000F5734 File Offset: 0x000F3934
	protected override void Stop()
	{
		ConditionComponent conditionComponent = this.GetConditionComponent();
		if (conditionComponent == null)
		{
			DebugSystem.LogError("ERROR: Condition component is null at the end of an effect buff -- was the context destroyed?");
			return;
		}
		StatsComponent component = conditionComponent.gameObject.GetComponent<StatsComponent>();
		if (component != null)
		{
			component.ProcManager.FireEvent(ProcEvent.eType.BuffRemoved, conditionComponent.gameObject, conditionComponent.gameObject, (float)this._editorBuffType);
		}
		if (this._applied)
		{
			conditionComponent.StopBuff(this);
			this._applied = false;
		}
	}

	// Token: 0x060029AE RID: 10670 RVA: 0x000F57B0 File Offset: 0x000F39B0
	public override Dictionary<string, string> GetEditorInfo()
	{
		Dictionary<string, string> editorInfo = base.GetEditorInfo();
		editorInfo.Add("Buff Type", this._editorBuffType.ToString());
		editorInfo.Add("Stacks", Mathf.Abs(this._stacks).ToString());
		return editorInfo;
	}

	// Token: 0x060029AF RID: 10671 RVA: 0x000F5800 File Offset: 0x000F3A00
	private ConditionComponent GetConditionComponent()
	{
		return base.GetReceiverComponent() as ConditionComponent;
	}

	// Token: 0x04003332 RID: 13106
	private BuffCondition.eBuffType _buffType;

	// Token: 0x04003333 RID: 13107
	private EffectBuff.eEditorBuffType _editorBuffType;

	// Token: 0x04003334 RID: 13108
	private IReferencedValue<float> _stacksLinkedValue;

	// Token: 0x04003335 RID: 13109
	private int _stacks;

	// Token: 0x04003336 RID: 13110
	private bool _applied;

	// Token: 0x020004EE RID: 1262
	public enum eEditorBuffType
	{
		// Token: 0x04003338 RID: 13112
		Strengthen,
		// Token: 0x04003339 RID: 13113
		Weaken,
		// Token: 0x0400333A RID: 13114
		Haste,
		// Token: 0x0400333B RID: 13115
		Slow,
		// Token: 0x0400333C RID: 13116
		Armor,
		// Token: 0x0400333D RID: 13117
		Imperil,
		// Token: 0x0400333E RID: 13118
		Chilled,
		// Token: 0x0400333F RID: 13119
		Obscured,
		// Token: 0x04003340 RID: 13120
		Marked,
		// Token: 0x04003341 RID: 13121
		Accuracy,
		// Token: 0x04003342 RID: 13122
		Inaccurate
	}
}
