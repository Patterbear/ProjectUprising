using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x02000141 RID: 321
	[TaskDescription("Stores the quaternion after a rotation.")]
	[TaskCategory("Basic/Quaternion")]
	public class RotateTowards : Action
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x00012DCC File Offset: 0x00010FCC
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.RotateTowards(this.fromQuaternion.Value, this.toQuaternion.Value, this.maxDeltaDegrees.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00012E0C File Offset: 0x0001100C
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.maxDeltaDegrees = 0f;
		}

		// Token: 0x04000462 RID: 1122
		[Tooltip("The from rotation")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x04000463 RID: 1123
		[Tooltip("The to rotation")]
		public SharedQuaternion toQuaternion;

		// Token: 0x04000464 RID: 1124
		[Tooltip("The maximum degrees delta")]
		public SharedFloat maxDeltaDegrees;

		// Token: 0x04000465 RID: 1125
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedQuaternion storeResult;
	}
}
