using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000163 RID: 355
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Stores the rotation of the Rigidbody. Returns Success.")]
	public class SetRotation : Action
	{
		// Token: 0x06000652 RID: 1618 RVA: 0x00014480 File Offset: 0x00012680
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000144C4 File Offset: 0x000126C4
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.rotation = this.rotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00014508 File Offset: 0x00012708
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x040004F1 RID: 1265
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004F2 RID: 1266
		[Tooltip("The rotation of the Rigidbody")]
		public SharedQuaternion rotation;

		// Token: 0x040004F3 RID: 1267
		private Rigidbody rigidbody;

		// Token: 0x040004F4 RID: 1268
		private GameObject prevGameObject;
	}
}
