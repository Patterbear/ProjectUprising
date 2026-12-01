using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x02000139 RID: 313
	[TaskCategory("Basic/Quaternion")]
	[TaskDescription("Stores the rotation which rotates the specified degrees around the specified axis.")]
	public class AngleAxis : Action
	{
		// Token: 0x060005B4 RID: 1460 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.AngleAxis(this.degrees.Value, this.axis.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00012AF4 File Offset: 0x00010CF4
		public override void OnReset()
		{
			this.degrees = 0f;
			this.axis = Vector3.zero;
			this.storeResult = Quaternion.identity;
		}

		// Token: 0x0400044D RID: 1101
		[Tooltip("The number of degrees")]
		public SharedFloat degrees;

		// Token: 0x0400044E RID: 1102
		[Tooltip("The axis direction")]
		public SharedVector3 axis;

		// Token: 0x0400044F RID: 1103
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedQuaternion storeResult;
	}
}
