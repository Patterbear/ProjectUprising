using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime
{
	// Token: 0x02000236 RID: 566
	public interface IBehavior
	{
		// Token: 0x06000A43 RID: 2627
		string GetOwnerName();

		// Token: 0x06000A44 RID: 2628
		int GetInstanceID();

		// Token: 0x06000A45 RID: 2629
		BehaviorSource GetBehaviorSource();

		// Token: 0x06000A46 RID: 2630
		void SetBehaviorSource(BehaviorSource behaviorSource);

		// Token: 0x06000A47 RID: 2631
		UnityEngine.Object GetObject();

		// Token: 0x06000A48 RID: 2632
		SharedVariable GetVariable(string name);

		// Token: 0x06000A49 RID: 2633
		void SetVariable(string name, SharedVariable item);

		// Token: 0x06000A4A RID: 2634
		void SetVariableValue(string name, object value);
	}
}
