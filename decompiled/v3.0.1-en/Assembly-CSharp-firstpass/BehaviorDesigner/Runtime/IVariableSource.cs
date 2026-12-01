using System;
using System.Collections.Generic;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000237 RID: 567
	public interface IVariableSource
	{
		// Token: 0x06000A4B RID: 2635
		SharedVariable GetVariable(string name);

		// Token: 0x06000A4C RID: 2636
		List<SharedVariable> GetAllVariables();

		// Token: 0x06000A4D RID: 2637
		void SetVariable(string name, SharedVariable sharedVariable);

		// Token: 0x06000A4E RID: 2638
		void UpdateVariableName(SharedVariable sharedVariable, string name);

		// Token: 0x06000A4F RID: 2639
		void SetAllVariables(List<SharedVariable> variables);
	}
}
