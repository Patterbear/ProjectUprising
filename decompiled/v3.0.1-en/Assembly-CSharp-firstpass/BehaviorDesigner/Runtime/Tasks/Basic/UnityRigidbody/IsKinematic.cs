using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000156 RID: 342
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Returns Success if the Rigidbody is kinematic, otherwise Failure.")]
	public class IsKinematic : Conditional
	{
		// Token: 0x0600061E RID: 1566 RVA: 0x00013C08 File Offset: 0x00011E08
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00013C4C File Offset: 0x00011E4C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			return (!this.rigidbody.isKinematic) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00013C90 File Offset: 0x00011E90
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040004BF RID: 1215
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004C0 RID: 1216
		private Rigidbody rigidbody;

		// Token: 0x040004C1 RID: 1217
		private GameObject prevGameObject;
	}
}
