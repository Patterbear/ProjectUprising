using System;
using System.Linq;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000186 RID: 390
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Returns success if the variable value is equal to the compareTo value.")]
	public class CompareSharedGameObjectList : Conditional
	{
		// Token: 0x060006DA RID: 1754 RVA: 0x00015A78 File Offset: 0x00013C78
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
			return (this.variable.Value.Except(this.compareTo.Value).Count<GameObject>() <= 0) ? TaskStatus.Success : TaskStatus.Failure;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00015B20 File Offset: 0x00013D20
		public override void OnReset()
		{
			this.variable = null;
			this.compareTo = null;
		}

		// Token: 0x0400056F RID: 1391
		[Tooltip("The first variable to compare")]
		public SharedGameObjectList variable;

		// Token: 0x04000570 RID: 1392
		[Tooltip("The variable to compare to")]
		public SharedGameObjectList compareTo;
	}
}
