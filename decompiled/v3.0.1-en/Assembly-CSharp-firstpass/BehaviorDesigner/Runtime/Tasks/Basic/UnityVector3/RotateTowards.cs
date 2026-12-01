using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001FA RID: 506
	[TaskDescription("Rotate the current rotation to the target rotation.")]
	[TaskCategory("Basic/Vector3")]
	public class RotateTowards : Action
	{
		// Token: 0x06000857 RID: 2135 RVA: 0x00019438 File Offset: 0x00017638
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.RotateTowards(this.currentRotation.Value, this.targetRotation.Value, this.maxDegreesDelta.Value * 0.017453292f * Time.deltaTime, this.maxMagnitudeDelta.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00019490 File Offset: 0x00017690
		public override void OnReset()
		{
			this.currentRotation = (this.targetRotation = (this.storeResult = Vector3.zero));
			this.maxDegreesDelta = (this.maxMagnitudeDelta = 0f);
		}

		// Token: 0x040006C3 RID: 1731
		[Tooltip("The current rotation in euler angles")]
		public SharedVector3 currentRotation;

		// Token: 0x040006C4 RID: 1732
		[Tooltip("The target rotation in euler angles")]
		public SharedVector3 targetRotation;

		// Token: 0x040006C5 RID: 1733
		[Tooltip("The maximum delta of the degrees")]
		public SharedFloat maxDegreesDelta;

		// Token: 0x040006C6 RID: 1734
		[Tooltip("The maximum delta of the magnitude")]
		public SharedFloat maxMagnitudeDelta;

		// Token: 0x040006C7 RID: 1735
		[Tooltip("The rotation resut")]
		[RequiredField]
		public SharedVector3 storeResult;
	}
}
