using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001E9 RID: 489
	[TaskCategory("Basic/Vector3")]
	[TaskDescription("Returns the angle between two Vector3s.")]
	public class Angle : Action
	{
		// Token: 0x06000827 RID: 2087 RVA: 0x00018D64 File Offset: 0x00016F64
		public override TaskStatus OnUpdate()
		{
			this.storeResult.Value = Vector3.Angle(this.firstVector3.Value, this.secondVector3.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00018D90 File Offset: 0x00016F90
		public override void OnReset()
		{
			this.firstVector3 = (this.secondVector3 = Vector3.zero);
			this.storeResult = 0f;
		}

		// Token: 0x04000695 RID: 1685
		[Tooltip("The first Vector3")]
		public SharedVector3 firstVector3;

		// Token: 0x04000696 RID: 1686
		[Tooltip("The second Vector3")]
		public SharedVector3 secondVector3;

		// Token: 0x04000697 RID: 1687
		[RequiredField]
		[Tooltip("The angle")]
		public SharedFloat storeResult;
	}
}
