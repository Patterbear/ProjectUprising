using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityBoxCollider
{
	// Token: 0x0200009E RID: 158
	[TaskCategory("Basic/BoxCollider")]
	[TaskDescription("Sets the center of the BoxCollider. Returns Success.")]
	public class SetCenter : Action
	{
		// Token: 0x060003A7 RID: 935 RVA: 0x0000D56C File Offset: 0x0000B76C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.boxCollider = defaultGameObject.GetComponent<BoxCollider>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		public override TaskStatus OnUpdate()
		{
			if (this.boxCollider == null)
			{
				Debug.LogWarning("BoxCollider is null");
				return TaskStatus.Failure;
			}
			this.boxCollider.center = this.center.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000D5F4 File Offset: 0x0000B7F4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.center = Vector3.zero;
		}

		// Token: 0x04000247 RID: 583
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000248 RID: 584
		[Tooltip("The center of the BoxCollider")]
		public SharedVector3 center;

		// Token: 0x04000249 RID: 585
		private BoxCollider boxCollider;

		// Token: 0x0400024A RID: 586
		private GameObject prevGameObject;
	}
}
