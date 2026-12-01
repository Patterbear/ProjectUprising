using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000167 RID: 359
	[TaskDescription("Returns Success if the Rigidbody is using gravity, otherwise Failure.")]
	[TaskCategory("Basic/Rigidbody")]
	public class UseGravity : Conditional
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x00014704 File Offset: 0x00012904
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x00014748 File Offset: 0x00012948
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			return (!this.rigidbody.useGravity) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001478C File Offset: 0x0001298C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000500 RID: 1280
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000501 RID: 1281
		private Rigidbody rigidbody;

		// Token: 0x04000502 RID: 1282
		private GameObject prevGameObject;
	}
}
