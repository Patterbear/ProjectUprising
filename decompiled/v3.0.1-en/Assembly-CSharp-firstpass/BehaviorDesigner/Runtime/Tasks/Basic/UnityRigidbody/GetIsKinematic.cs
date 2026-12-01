using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000150 RID: 336
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Stores the is kinematic value of the Rigidbody. Returns Success.")]
	public class GetIsKinematic : Action
	{
		// Token: 0x06000606 RID: 1542 RVA: 0x00013808 File Offset: 0x00011A08
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001384C File Offset: 0x00011A4C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.rigidbody.isKinematic;
			return TaskStatus.Success;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00013890 File Offset: 0x00011A90
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = false;
		}

		// Token: 0x040004A7 RID: 1191
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004A8 RID: 1192
		[Tooltip("The is kinematic value of the Rigidbody")]
		[RequiredField]
		public SharedBool storeValue;

		// Token: 0x040004A9 RID: 1193
		private Rigidbody rigidbody;

		// Token: 0x040004AA RID: 1194
		private GameObject prevGameObject;
	}
}
