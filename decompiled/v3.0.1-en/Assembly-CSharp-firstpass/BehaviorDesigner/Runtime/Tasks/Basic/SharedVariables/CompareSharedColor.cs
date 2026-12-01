using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000183 RID: 387
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedColor : Conditional
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x000158EC File Offset: 0x00013AEC
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00015928 File Offset: 0x00013B28
		public override void OnReset()
		{
			this.variable = Color.black;
			this.compareTo = Color.black;
		}

		// Token: 0x04000569 RID: 1385
		[Tooltip("The first variable to compare")]
		public SharedColor variable;

		// Token: 0x0400056A RID: 1386
		[Tooltip("The variable to compare to")]
		public SharedColor compareTo;
	}
}
