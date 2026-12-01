using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F3 RID: 499
	[TaskDescription("Stores the X, Y, and Z values of the Vector3.")]
	[TaskCategory("Basic/Vector3")]
	public class GetXYZ : Action
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x000190C4 File Offset: 0x000172C4
		public override TaskStatus OnUpdate()
		{
			this.storeX.Value = this.vector3Variable.Value.x;
			this.storeY.Value = this.vector3Variable.Value.y;
			this.storeZ.Value = this.vector3Variable.Value.z;
			return TaskStatus.Success;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0001912C File Offset: 0x0001732C
		public override void OnReset()
		{
			this.vector3Variable = Vector3.zero;
			this.storeX = (this.storeY = (this.storeZ = 0f));
		}

		// Token: 0x040006AA RID: 1706
		[Tooltip("The Vector3 to get the values of")]
		public SharedVector3 vector3Variable;

		// Token: 0x040006AB RID: 1707
		[Tooltip("The X value")]
		[RequiredField]
		public SharedFloat storeX;

		// Token: 0x040006AC RID: 1708
		[RequiredField]
		[Tooltip("The Y value")]
		public SharedFloat storeY;

		// Token: 0x040006AD RID: 1709
		[Tooltip("The Z value")]
		[RequiredField]
		public SharedFloat storeZ;
	}
}
