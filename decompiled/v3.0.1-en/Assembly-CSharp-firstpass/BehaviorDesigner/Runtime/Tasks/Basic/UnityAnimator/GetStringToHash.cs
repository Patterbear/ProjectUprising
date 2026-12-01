using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000063 RID: 99
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Converts the state name to its corresponding hash code. Returns Success.")]
	public class GetStringToHash : Action
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0000ADCC File Offset: 0x00008FCC
		public override TaskStatus OnUpdate()
		{
			this.storeValue.Value = Animator.StringToHash(this.stateName.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000ADEC File Offset: 0x00008FEC
		public override void OnReset()
		{
			this.stateName = string.Empty;
			this.storeValue = 0;
		}

		// Token: 0x04000154 RID: 340
		[Tooltip("The name of the state to convert to a hash code")]
		public SharedString stateName;

		// Token: 0x04000155 RID: 341
		[Tooltip("The hash value")]
		[RequiredField]
		public SharedInt storeValue;
	}
}
