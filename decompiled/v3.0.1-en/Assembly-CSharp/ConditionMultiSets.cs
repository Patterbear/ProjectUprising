using System;
using System.Collections.Generic;

// Token: 0x02000387 RID: 903
[Serializable]
public class ConditionMultiSets
{
	// Token: 0x06001FAC RID: 8108 RVA: 0x000CBC30 File Offset: 0x000C9E30
	public bool RegisterForEvents(Action onConditionsSatisfied)
	{
		if (this.ContainsEventBasedConditions())
		{
			if (this._eventHandler == null)
			{
				this._eventHandler = new ConditionEventHandler();
			}
			this._eventHandler.RegisterForEvents(this);
			if (onConditionsSatisfied != null)
			{
				this._onConditionsSatisfied = (Action)Delegate.Remove(this._onConditionsSatisfied, onConditionsSatisfied);
				this._onConditionsSatisfied = (Action)Delegate.Combine(this._onConditionsSatisfied, onConditionsSatisfied);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x000CBCA4 File Offset: 0x000C9EA4
	public void UnregisterForEvents(Action onConditionsSatisfied)
	{
		if (onConditionsSatisfied != null)
		{
			this._onConditionsSatisfied = (Action)Delegate.Remove(this._onConditionsSatisfied, onConditionsSatisfied);
		}
		if (this._eventHandler != null)
		{
			this._eventHandler.UnregisterForEvents();
		}
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x000CBCDC File Offset: 0x000C9EDC
	public bool EvaluateConditions()
	{
		if (this.conditionSets == null)
		{
			return true;
		}
		for (int i = 0; i < this.conditionSets.Count; i++)
		{
			if (this.conditionSets[i].EvaluateConditions())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001FAF RID: 8111 RVA: 0x000CBD2C File Offset: 0x000C9F2C
	public void OnEventBasedConditionSatisfied()
	{
		if (this._onConditionsSatisfied != null && this.EvaluateConditions())
		{
			this._onConditionsSatisfied();
		}
	}

	// Token: 0x06001FB0 RID: 8112 RVA: 0x000CBD50 File Offset: 0x000C9F50
	public bool ContainsEventBasedConditions()
	{
		for (int i = 0; i < this.conditionSets.Count; i++)
		{
			ConditionSets conditionSets = this.conditionSets[i];
			for (int j = 0; j < conditionSets.conditions.Count; j++)
			{
				Condition condition = conditionSets.conditions[j];
				if (condition.conditionType == eLoadingCondition.EventOccurence)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04001867 RID: 6247
	public List<ConditionSets> conditionSets;

	// Token: 0x04001868 RID: 6248
	private ConditionEventHandler _eventHandler;

	// Token: 0x04001869 RID: 6249
	private Action _onConditionsSatisfied;
}
