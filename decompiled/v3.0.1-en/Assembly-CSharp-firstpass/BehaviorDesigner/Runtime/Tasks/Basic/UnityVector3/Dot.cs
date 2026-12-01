using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001EC RID: 492
	[TaskDescription("Stores the dot product of two Vector3 values.")]
	[TaskCategory("Basic/Vector3")]
	public class Dot : Action
	{
		// Token: 0x06000830 RID: 2096 RVA: 0x00018EA8 File Offset: 0x000170A8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00018ED4 File Offset: 0x000170D4
		public override void OnReset()
		{
			this.leftHandSide = (this.rightHandSide = Vector3.zero);
			this.storeResult = 0f;
		}

		// Token: 0x0400069E RID: 1694
		[Tooltip("The left hand side of the dot product")]
		public SharedVector3 leftHandSide;

		// Token: 0x0400069F RID: 1695
		[Tooltip("The right hand side of the dot product")]
		public SharedVector3 rightHandSide;

		// Token: 0x040006A0 RID: 1696
		[RequiredField]
		[Tooltip("The dot product result")]
		public SharedFloat storeResult;
	}
}
