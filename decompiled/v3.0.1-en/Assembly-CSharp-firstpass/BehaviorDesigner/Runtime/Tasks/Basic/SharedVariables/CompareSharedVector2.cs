using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200018F RID: 399
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	[TaskCategory("Basic/SharedVariable")]
	public class CompareSharedVector2 : Conditional
	{
		// Token: 0x060006F5 RID: 1781 RVA: 0x00015FB8 File Offset: 0x000141B8
		public override TaskStatus OnUpdate()
		{
			return (!this.variable.Value.Equals(this.compareTo.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00015FF4 File Offset: 0x000141F4
		public override void OnReset()
		{
			this.variable = Vector2.zero;
			this.compareTo = Vector2.zero;
		}

		// Token: 0x04000581 RID: 1409
		[Tooltip("The first variable to compare")]
		public SharedVector2 variable;

		// Token: 0x04000582 RID: 1410
		[Tooltip("The variable to compare to")]
		public SharedVector2 compareTo;
	}
}
