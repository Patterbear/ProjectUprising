using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000158 RID: 344
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Moves the Rigidbody to the specified position. Returns Success.")]
	public class MovePosition : Action
	{
		// Token: 0x06000626 RID: 1574 RVA: 0x00013D40 File Offset: 0x00011F40
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00013D84 File Offset: 0x00011F84
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.MovePosition(this.position.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00013DC8 File Offset: 0x00011FC8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x040004C5 RID: 1221
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004C6 RID: 1222
		[Tooltip("The new position of the Rigidbody")]
		public SharedVector3 position;

		// Token: 0x040004C7 RID: 1223
		private Rigidbody rigidbody;

		// Token: 0x040004C8 RID: 1224
		private GameObject prevGameObject;
	}
}
