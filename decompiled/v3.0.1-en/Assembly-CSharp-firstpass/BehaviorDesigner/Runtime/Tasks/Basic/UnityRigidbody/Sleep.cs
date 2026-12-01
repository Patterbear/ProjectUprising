using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000166 RID: 358
	[TaskDescription("Forces the Rigidbody to sleep at least one frame. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class Sleep : Conditional
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x00014680 File Offset: 0x00012880
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000146C4 File Offset: 0x000128C4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x000146F0 File Offset: 0x000128F0
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040004FD RID: 1277
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004FE RID: 1278
		private Rigidbody rigidbody;

		// Token: 0x040004FF RID: 1279
		private GameObject prevGameObject;
	}
}
