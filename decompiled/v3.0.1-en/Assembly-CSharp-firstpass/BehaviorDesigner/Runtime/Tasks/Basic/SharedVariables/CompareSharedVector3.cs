using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000190 RID: 400
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedVector3 : Conditional
	{
		// Token: 0x060006F8 RID: 1784 RVA: 0x0001602C File Offset: 0x0001422C
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00016068 File Offset: 0x00014268
		public override void OnReset()
		{
			this.variable = Vector3.zero;
			this.compareTo = Vector3.zero;
		}

		// Token: 0x04000583 RID: 1411
		[Tooltip("The first variable to compare")]
		public SharedVector3 variable;

		// Token: 0x04000584 RID: 1412
		[Tooltip("The variable to compare to")]
		public SharedVector3 compareTo;
	}
}
