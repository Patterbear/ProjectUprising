using System;
using System.Linq;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000189 RID: 393
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	public class CompareSharedObjectList : Conditional
	{
		// Token: 0x060006E3 RID: 1763 RVA: 0x00015C3C File Offset: 0x00013E3C
		public override TaskStatus OnUpdate()
		{
			if (this.variable.Value == null && this.compareTo.Value != null)
			{
				return TaskStatus.Failure;
			}
			if (this.variable.Value == null && this.compareTo.Value == null)
			{
				return TaskStatus.Success;
			}
			if (this.variable.Value.Count != this.compareTo.Value.Count)
			{
				return TaskStatus.Failure;
			}
			return (this.variable.Value.Except(this.compareTo.Value).Count<UnityEngine.Object>() <= 0) ? TaskStatus.Success : TaskStatus.Failure;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00015CE4 File Offset: 0x00013EE4
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x04000575 RID: 1397
		[Tooltip("The first variable to compare")]
		public SharedObjectList variable;

		// Token: 0x04000576 RID: 1398
		[Tooltip("The variable to compare to")]
		public SharedObjectList compareTo;
	}
}
