using System;
using System.Collections.Generic;

// Token: 0x02000388 RID: 904
[Serializable]
public class ConditionSets
{
	// Token: 0x06001FB2 RID: 8114 RVA: 0x000CBDD4 File Offset: 0x000C9FD4
	public bool EvaluateConditions()
	{
		if (this.conditions != null)
		{
			for (int i = 0; i < this.conditions.Count; i++)
			{
				if (!this.conditions[i].EvaluateCondition())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0400186A RID: 6250
	public List<Condition> conditions = new List<Condition>();
}
