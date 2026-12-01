using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000181 RID: 385
	[TaskCategory("Basic/Rigidbody2D")]
	[TaskDescription("Forces the Rigidbody2D to wake up. Returns Success.")]
	public class WakeUp : Conditional
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x0001580C File Offset: 0x00013A0C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00015850 File Offset: 0x00013A50
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			this.rigidbody2D.WakeUp();
			return TaskStatus.Success;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001587C File Offset: 0x00013A7C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000564 RID: 1380
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000565 RID: 1381
		private Rigidbody2D rigidbody2D;

		// Token: 0x04000566 RID: 1382
		private GameObject prevGameObject;
	}
}
