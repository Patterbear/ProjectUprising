using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018B RID: 395
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	public class CompareSharedRect : Conditional
	{
		// Token: 0x060006E9 RID: 1769 RVA: 0x00015D70 File Offset: 0x00013F70
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00015DAC File Offset: 0x00013FAC
		public override void OnReset()
		{
			this.variable = default(Rect);
			this.compareTo = default(Rect);
		}

		// Token: 0x04000579 RID: 1401
		[Tooltip("The first variable to compare")]
		public SharedRect variable;

		// Token: 0x0400057A RID: 1402
		[Tooltip("The variable to compare to")]
		public SharedRect compareTo;
	}
}
