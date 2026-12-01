using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000180 RID: 384
	[TaskDescription("Forces the Rigidbody2D to sleep at least one frame. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class Sleep : Conditional
	{
		// Token: 0x060006C6 RID: 1734 RVA: 0x00015788 File Offset: 0x00013988
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000157CC File Offset: 0x000139CC
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.Sleep();
			return TaskStatus.Success;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x000157F8 File Offset: 0x000139F8
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000561 RID: 1377
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000562 RID: 1378
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000563 RID: 1379
		private GameObject prevGameObject;
	}
}
