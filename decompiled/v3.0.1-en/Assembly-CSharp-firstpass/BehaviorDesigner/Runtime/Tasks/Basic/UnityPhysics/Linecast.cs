using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPhysics
{
	// Token: 0x02000128 RID: 296
	[TaskCategory("Basic/Physics")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=117")]
	[TaskDescription("Returns success if there is any collider intersecting the line between start and end")]
	public class Linecast : Action
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00011F90 File Offset: 0x00010190
		public override TaskStatus OnUpdate()
		{
			return (!Physics.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00011FD0 File Offset: 0x000101D0
		public override void OnReset()
		{
			this.startPosition = Vector3.zero;
			this.endPosition = Vector3.zero;
			this.layerMask = -1;
		}

		// Token: 0x04000409 RID: 1033
		[Tooltip("The starting position of the linecast")]
		private SharedVector3 startPosition;

		// Token: 0x0400040A RID: 1034
		[Tooltip("The ending position of the linecast")]
		private SharedVector3 endPosition;

		// Token: 0x0400040B RID: 1035
		[Tooltip("Selectively ignore colliders.")]
		public LayerMask layerMask = -1;
	}
}
