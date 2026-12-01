using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000164 RID: 356
	[TaskDescription("Sets the use gravity value of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetUseGravity : Action
	{
		// Token: 0x06000656 RID: 1622 RVA: 0x0001452C File Offset: 0x0001272C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00014570 File Offset: 0x00012770
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.useGravity = this.isKinematic.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x000145B4 File Offset: 0x000127B4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x040004F5 RID: 1269
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004F6 RID: 1270
		[Tooltip("The use gravity value of the Rigidbody")]
		public SharedBool isKinematic;

		// Token: 0x040004F7 RID: 1271
		private Rigidbody rigidbody;

		// Token: 0x040004F8 RID: 1272
		private GameObject prevGameObject;
	}
}
