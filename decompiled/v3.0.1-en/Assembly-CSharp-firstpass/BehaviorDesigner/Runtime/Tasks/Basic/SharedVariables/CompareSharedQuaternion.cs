using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018A RID: 394
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	public class CompareSharedQuaternion : Conditional
	{
		// Token: 0x060006E6 RID: 1766 RVA: 0x00015CFC File Offset: 0x00013EFC
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00015D38 File Offset: 0x00013F38
		public override void OnReset()
		{
			this.variable = Quaternion.identity;
			this.compareTo = Quaternion.identity;
		}

		// Token: 0x04000577 RID: 1399
		[Tooltip("The first variable to compare")]
		public SharedQuaternion variable;

		// Token: 0x04000578 RID: 1400
		[Tooltip("The variable to compare to")]
		public SharedQuaternion compareTo;
	}
}
