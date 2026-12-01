using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000168 RID: 360
	[TaskDescription("Forces the Rigidbody to wake up. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class WakeUp : Conditional
	{
		// Token: 0x06000666 RID: 1638 RVA: 0x000147A0 File Offset: 0x000129A0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x000147E4 File Offset: 0x000129E4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00014810 File Offset: 0x00012A10
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000503 RID: 1283
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000504 RID: 1284
		private Rigidbody rigidbody;

		// Token: 0x04000505 RID: 1285
		private GameObject prevGameObject;
	}
}
