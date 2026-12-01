using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000157 RID: 343
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Returns Success if the Rigidbody is sleeping, otherwise Failure.")]
	public class IsSleeping : Conditional
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x00013CA4 File Offset: 0x00011EA4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00013CE8 File Offset: 0x00011EE8
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			return (!this.rigidbody.IsSleeping()) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00013D2C File Offset: 0x00011F2C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040004C2 RID: 1218
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004C3 RID: 1219
		private Rigidbody rigidbody;

		// Token: 0x040004C4 RID: 1220
		private GameObject prevGameObject;
	}
}
