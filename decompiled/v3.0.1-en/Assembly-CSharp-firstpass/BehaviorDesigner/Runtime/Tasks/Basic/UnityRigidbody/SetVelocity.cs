using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000165 RID: 357
	[TaskDescription("Sets the velocity of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetVelocity : Action
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x000145D4 File Offset: 0x000127D4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00014618 File Offset: 0x00012818
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.velocity = this.velocity.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001465C File Offset: 0x0001285C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.velocity = Vector3.zero;
		}

		// Token: 0x040004F9 RID: 1273
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004FA RID: 1274
		[Tooltip("The velocity of the Rigidbody")]
		public SharedVector3 velocity;

		// Token: 0x040004FB RID: 1275
		private Rigidbody rigidbody;

		// Token: 0x040004FC RID: 1276
		private GameObject prevGameObject;
	}
}
