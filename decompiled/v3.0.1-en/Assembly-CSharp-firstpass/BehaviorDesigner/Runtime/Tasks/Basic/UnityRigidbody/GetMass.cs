using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000151 RID: 337
	[TaskDescription("Stores the mass of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class GetMass : Action
	{
		// Token: 0x0600060A RID: 1546 RVA: 0x000138B0 File Offset: 0x00011AB0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000138F4 File Offset: 0x00011AF4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.mass;
			return TaskStatus.Success;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00013938 File Offset: 0x00011B38
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040004AB RID: 1195
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004AC RID: 1196
		[Tooltip("The mass of the Rigidbody")]
		[RequiredField]
		public SharedFloat storeValue;

		// Token: 0x040004AD RID: 1197
		private Rigidbody rigidbody;

		// Token: 0x040004AE RID: 1198
		private GameObject prevGameObject;
	}
}
