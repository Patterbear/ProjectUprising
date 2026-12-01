using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPhysics2D
{
	// Token: 0x0200012C RID: 300
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=118")]
	[TaskCategory("Basic/Physics2D")]
	[TaskDescription("Returns success if there is any collider intersecting the line between start and end")]
	public class Linecast : Action
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x00012544 File Offset: 0x00010744
		public override TaskStatus OnUpdate()
		{
			return (!Physics2D.Linecast(this.startPosition.Value, this.endPosition.Value, this.layerMask)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00012588 File Offset: 0x00010788
		public override void OnReset()
		{
			this.startPosition = Vector2.zero;
			this.endPosition = Vector2.zero;
			this.layerMask = -1;
		}

		// Token: 0x0400042C RID: 1068
		[Tooltip("The starting position of the linecast.")]
		private SharedVector2 startPosition;

		// Token: 0x0400042D RID: 1069
		[Tooltip("The ending position of the linecast.")]
		private SharedVector2 endPosition;

		// Token: 0x0400042E RID: 1070
		[Tooltip("Selectively ignore colliders.")]
		public LayerMask layerMask = -1;
	}
}
