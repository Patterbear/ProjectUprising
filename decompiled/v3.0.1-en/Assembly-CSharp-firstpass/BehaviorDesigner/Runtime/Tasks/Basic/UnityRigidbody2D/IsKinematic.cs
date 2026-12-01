using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000175 RID: 373
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Returns Success if the Rigidbody2D is kinematic, otherwise Failure.")]
	public class IsKinematic : Conditional
	{
		// Token: 0x0600069A RID: 1690 RVA: 0x00015048 File Offset: 0x00013248
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001508C File Offset: 0x0001328C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			return (!this.rigidbody2D.isKinematic) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x000150D0 File Offset: 0x000132D0
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000537 RID: 1335
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000538 RID: 1336
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000539 RID: 1337
		private GameObject prevGameObject;
	}
}
