using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x02000193 RID: 403
	[TaskCategory("Basic/SharedVariable")]
	[TaskDescription("Sets the SharedColor variable to the specified object. Returns Success.")]
	public class SetSharedColor : Action
	{
		// Token: 0x06000701 RID: 1793 RVA: 0x00016154 File Offset: 0x00014354
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00016170 File Offset: 0x00014370
		public override void OnReset()
		{
			this.targetValue = Color.black;
			this.targetVariable = Color.black;
		}

		// Token: 0x04000589 RID: 1417
		[Tooltip("The value to set the SharedColor to")]
		public SharedColor targetValue;

		// Token: 0x0400058A RID: 1418
		[RequiredField]
		[Tooltip("The SharedColor to set")]
		public SharedColor targetVariable;
	}
}
