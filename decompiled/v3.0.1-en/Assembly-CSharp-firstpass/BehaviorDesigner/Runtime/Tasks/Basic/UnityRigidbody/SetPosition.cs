using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000162 RID: 354
	[TaskDescription("Sets the position of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetPosition : Action
	{
		// Token: 0x0600064E RID: 1614 RVA: 0x000143D4 File Offset: 0x000125D4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00014418 File Offset: 0x00012618
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.position = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001445C File Offset: 0x0001265C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x040004ED RID: 1261
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004EE RID: 1262
		[Tooltip("The position of the Rigidbody")]
		public SharedVector3 position;

		// Token: 0x040004EF RID: 1263
		private Rigidbody rigidbody;

		// Token: 0x040004F0 RID: 1264
		private GameObject prevGameObject;
	}
}
