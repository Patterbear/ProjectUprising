using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x0200017E RID: 382
	[TaskDescription("Sets the mass of the Rigidbody2D. Returns Success.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class SetMass : Action
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x00015630 File Offset: 0x00013830
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00015674 File Offset: 0x00013874
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.mass = this.mass.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x000156B8 File Offset: 0x000138B8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.mass = 0f;
		}

		// Token: 0x04000559 RID: 1369
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400055A RID: 1370
		[Tooltip("The mass of the Rigidbody2D")]
		public SharedFloat mass;

		// Token: 0x0400055B RID: 1371
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400055C RID: 1372
		private GameObject prevGameObject;
	}
}
