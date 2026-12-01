using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001EA RID: 490
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Clamps the magnitude of the Vector3.")]
	public class ClampMagnitude : Action
	{
		// Token: 0x0600082A RID: 2090 RVA: 0x00018DD0 File Offset: 0x00016FD0
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
			return TaskStatus.Success;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x00018DFC File Offset: 0x00016FFC
		public override void OnReset()
		{
			this.vector3Variable = (this.storeResult = Vector3.zero);
			this.maxLength = 0f;
		}

		// Token: 0x04000698 RID: 1688
		[Tooltip("The Vector3 to clamp the magnitude of")]
		public SharedVector3 vector3Variable;

		// Token: 0x04000699 RID: 1689
		[Tooltip("The max length of the magnitude")]
		public SharedFloat maxLength;

		// Token: 0x0400069A RID: 1690
		[RequiredField]
		[Tooltip("The clamp magnitude resut")]
		public SharedVector3 storeResult;
	}
}
