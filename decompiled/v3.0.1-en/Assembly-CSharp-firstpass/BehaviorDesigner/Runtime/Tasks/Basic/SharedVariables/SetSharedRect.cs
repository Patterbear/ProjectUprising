using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.SharedVariables
{
	// Token: 0x0200019B RID: 411
	[TaskDescription("Sets the SharedRect variable to the specified object. Returns Success.")]
	[TaskCategory("Basic/SharedVariable")]
	public class SetSharedRect : Action
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x0001638C File Offset: 0x0001458C
		public override TaskStatus OnUpdate()
		{
			this.targetVariable.Value = this.targetValue.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x000163A8 File Offset: 0x000145A8
		public override void OnReset()
		{
			this.targetValue = default(Rect);
			this.targetVariable = default(Rect);
		}

		// Token: 0x04000599 RID: 1433
		[Tooltip("The value to set the SharedRect to")]
		public SharedRect targetValue;

		// Token: 0x0400059A RID: 1434
		[RequiredField]
		[Tooltip("The SharedRect to set")]
		public SharedRect targetVariable;
	}
}
