using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x0200013A RID: 314
	[TaskDescription("Stores the dot product between two rotations.")]
	[TaskCategory("Basic/Quaternion")]
	public class Dot : Action
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x00012B3C File Offset: 0x00010D3C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Dot(this.leftRotation.Value, this.rightRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00012B68 File Offset: 0x00010D68
		public override void OnReset()
		{
			this.leftRotation = (this.rightRotation = Quaternion.identity);
			this.storeResult = 0f;
		}

		// Token: 0x04000450 RID: 1104
		[Tooltip("The first rotation")]
		public SharedQuaternion leftRotation;

		// Token: 0x04000451 RID: 1105
		[Tooltip("The second rotation")]
		public SharedQuaternion rightRotation;

		// Token: 0x04000452 RID: 1106
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedFloat storeResult;
	}
}
