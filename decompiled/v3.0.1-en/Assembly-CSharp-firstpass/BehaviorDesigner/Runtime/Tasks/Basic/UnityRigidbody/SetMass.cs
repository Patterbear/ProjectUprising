using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody
{
	// Token: 0x02000161 RID: 353
	[TaskDescription("Sets the mass of the Rigidbody. Returns Success.")]
	[TaskCategory("Basic/Rigidbody")]
	public class SetMass : Action
	{
		// Token: 0x0600064A RID: 1610 RVA: 0x00014328 File Offset: 0x00012528
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001436C File Offset: 0x0001256C
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody == null)
			{
				Debug.LogWarning("Rigidbody is null");
				return TaskStatus.Failure;
			}
			this.rigidbody.mass = this.mass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x000143B0 File Offset: 0x000125B0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mass = 0f;
		}

		// Token: 0x040004E9 RID: 1257
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040004EA RID: 1258
		[Tooltip("The mass of the Rigidbody")]
		public SharedFloat mass;

		// Token: 0x040004EB RID: 1259
		private Rigidbody rigidbody;

		// Token: 0x040004EC RID: 1260
		private GameObject prevGameObject;
	}
}
