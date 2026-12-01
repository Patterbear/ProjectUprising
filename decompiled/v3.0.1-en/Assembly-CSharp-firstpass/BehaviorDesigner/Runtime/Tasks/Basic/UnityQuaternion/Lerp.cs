using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x0200013F RID: 319
	[TaskCategory("Basic/Quaternion")]
	[TaskDescription("Lerps between two quaternions.")]
	public class Lerp : Action
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x00012CEC File Offset: 0x00010EEC
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Lerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00012D2C File Offset: 0x00010F2C
		public override void OnReset()
		{
			this.fromQuaternion = (this.toQuaternion = (this.storeResult = Quaternion.identity));
			this.amount = 0f;
		}

		// Token: 0x0400045B RID: 1115
		[Tooltip("The from rotation")]
		public SharedQuaternion fromQuaternion;

		// Token: 0x0400045C RID: 1116
		[Tooltip("The to rotation")]
		public SharedQuaternion toQuaternion;

		// Token: 0x0400045D RID: 1117
		[Tooltip("The amount to lerp")]
		public SharedFloat amount;

		// Token: 0x0400045E RID: 1118
		[RequiredField]
		[Tooltip("The stored result")]
		public SharedQuaternion storeResult;
	}
}
