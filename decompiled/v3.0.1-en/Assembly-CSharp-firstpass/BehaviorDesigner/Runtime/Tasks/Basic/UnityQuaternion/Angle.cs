using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityQuaternion
{
	// Token: 0x02000138 RID: 312
	[TaskCategory("Basic/Quaternion")]
	[TaskDescription("Stores the angle in degrees between two rotations.")]
	public class Angle : Action
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x00012A5C File Offset: 0x00010C5C
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Quaternion.Angle(this.firstRotation.Value, this.secondRotation.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00012A88 File Offset: 0x00010C88
		public override void OnReset()
		{
			this.firstRotation = (this.secondRotation = Quaternion.identity);
			this.storeResult = 0f;
		}

		// Token: 0x0400044A RID: 1098
		[Tooltip("The first rotation")]
		public SharedQuaternion firstRotation;

		// Token: 0x0400044B RID: 1099
		[Tooltip("The second rotation")]
		public SharedQuaternion secondRotation;

		// Token: 0x0400044C RID: 1100
		[Tooltip("The stored result")]
		[RequiredField]
		public SharedFloat storeResult;
	}
}
