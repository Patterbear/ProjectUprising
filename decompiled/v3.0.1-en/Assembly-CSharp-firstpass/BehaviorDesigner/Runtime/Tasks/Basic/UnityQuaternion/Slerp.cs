using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x02000142 RID: 322
	[TaskDescription("Spherically lerp between two quaternions.")]
	[TaskCategory("Basic/Quaternion")]
	public class Slerp : Action
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x00012E54 File Offset: 0x00011054
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Slerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00012E94 File Offset: 0x00011094
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 0f;
		}

		// Token: 0x04000466 RID: 1126
		[Tooltip("The from rotation")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x04000467 RID: 1127
		[Tooltip("The to rotation")]
		public SharedQuaternion toQuaternion;

		// Token: 0x04000468 RID: 1128
		[Tooltip("The amount to lerp")]
		public SharedFloat amount;

		// Token: 0x04000469 RID: 1129
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedQuaternion storeResult;
	}
}
