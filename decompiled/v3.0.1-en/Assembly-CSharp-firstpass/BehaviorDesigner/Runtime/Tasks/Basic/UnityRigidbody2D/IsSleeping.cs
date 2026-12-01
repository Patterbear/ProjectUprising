using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityRigidbody2D
{
	// Token: 0x02000176 RID: 374
	[TaskDescription("Returns Success if the Rigidbody2D is sleeping, otherwise Failure.")]
	[TaskCategory("Basic/Rigidbody2D")]
	public class IsSleeping : Conditional
	{
		// Token: 0x0600069E RID: 1694 RVA: 0x000150E4 File Offset: 0x000132E4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00015128 File Offset: 0x00013328
		public override TaskStatus OnUpdate()
		{
			if (this.rigidbody2D == null)
			{
				Debug.LogWarning("Rigidbody2D is null");
				return TaskStatus.Failure;
			}
			return (!this.rigidbody2D.IsSleeping()) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001516C File Offset: 0x0001336C
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x0400053A RID: 1338
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400053B RID: 1339
		private Rigidbody2D rigidbody2D;

		// Token: 0x0400053C RID: 1340
		private GameObject prevGameObject;
	}
}
