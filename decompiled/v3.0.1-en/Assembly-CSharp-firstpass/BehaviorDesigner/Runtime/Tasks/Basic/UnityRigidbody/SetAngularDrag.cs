using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015A RID: 346
	[TaskDescription("Sets the angular drag of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetAngularDrag : Action
	{
		// Token: 0x0600062E RID: 1582 RVA: 0x00013E98 File Offset: 0x00012098
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00013EDC File Offset: 0x000120DC
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.angularDrag = this.angularDrag.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00013F20 File Offset: 0x00012120
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.angularDrag = 0f;
		}

		// Token: 0x040004CD RID: 1229
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004CE RID: 1230
		[Tooltip("The angular drag of the Rigidbody")]
		public SharedFloat angularDrag;

		// Token: 0x040004CF RID: 1231
		private Rigidbody rigidbody;

		// Token: 0x040004D0 RID: 1232
		private GameObject prevGameObject;
	}
}
