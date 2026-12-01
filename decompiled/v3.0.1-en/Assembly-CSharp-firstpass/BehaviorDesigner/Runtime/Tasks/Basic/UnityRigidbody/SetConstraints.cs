using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x0200015D RID: 349
	[TaskCategory("Basic/Rigidbody")]
	[TaskDescription("Sets the constraints of the Rigidbody. Returns Success.")]
	public class SetConstraints : Action
	{
		// Token: 0x0600063A RID: 1594 RVA: 0x0001409C File Offset: 0x0001229C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x000140E0 File Offset: 0x000122E0
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.constraints = this.constraints;
			return TaskStatus.Success;
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00014114 File Offset: 0x00012314
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.constraints = RigidbodyConstraints.None;
		}

		// Token: 0x040004D9 RID: 1241
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004DA RID: 1242
		[Tooltip("The constraints of the Rigidbody")]
		public RigidbodyConstraints constraints;

		// Token: 0x040004DB RID: 1243
		private Rigidbody rigidbody;

		// Token: 0x040004DC RID: 1244
		private GameObject prevGameObject;
	}
}
