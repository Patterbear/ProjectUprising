using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015E RID: 350
	[TaskDescription("Sets the drag of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetDrag : Action
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x0001412C File Offset: 0x0001232C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00014170 File Offset: 0x00012370
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.drag = this.drag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x000141B4 File Offset: 0x000123B4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.drag = 0f;
		}

		// Token: 0x040004DD RID: 1245
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004DE RID: 1246
		[Tooltip("The drag of the Rigidbody")]
		public SharedFloat drag;

		// Token: 0x040004DF RID: 1247
		private Rigidbody rigidbody;

		// Token: 0x040004E0 RID: 1248
		private GameObject prevGameObject;
	}
}
