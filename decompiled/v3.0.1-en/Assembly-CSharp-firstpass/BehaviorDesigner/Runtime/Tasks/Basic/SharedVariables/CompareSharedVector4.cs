using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000191 RID: 401
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedVector4 : Conditional
	{
		// Token: 0x060006FB RID: 1787 RVA: 0x000160A0 File Offset: 0x000142A0
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000160DC File Offset: 0x000142DC
		public override void OnReset()
		{
			this.variable = Vector4.zero;
			this.compareTo = Vector4.zero;
		}

		// Token: 0x04000585 RID: 1413
		[Tooltip("The first variable to compare")]
		public SharedVector4 variable;

		// Token: 0x04000586 RID: 1414
		[Tooltip("The variable to compare to")]
		public SharedVector4 compareTo;
	}
}
