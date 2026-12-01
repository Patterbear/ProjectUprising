using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x0200013C RID: 316
	[TaskDescription("Stores a rotation which rotates from the first direction to the second.")]
	[TaskCategory("Basic/Quaternion")]
	public class FromToRotation : Action
	{
		// Token: 0x060005BD RID: 1469 RVA: 0x00012C00 File Offset: 0x00010E00
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.FromToRotation(this.fromDirection.Value, this.toDirection.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00012C2C File Offset: 0x00010E2C
		public override void OnReset()
		{
			this.fromDirection = (this.toDirection = Vector3.zero);
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x04000455 RID: 1109
		[Tooltip("The from rotation")]
		public SharedVector3 fromDirection;

		// Token: 0x04000456 RID: 1110
		[Tooltip("The to rotation")]
		public SharedVector3 toDirection;

		// Token: 0x04000457 RID: 1111
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedQuaternion storeResult;
	}
}
