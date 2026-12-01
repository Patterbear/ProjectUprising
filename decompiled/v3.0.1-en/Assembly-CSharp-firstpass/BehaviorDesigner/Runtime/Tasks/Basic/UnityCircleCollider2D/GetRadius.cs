using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCircleCollider2D
{
	// Token: 0x020000B9 RID: 185
	[TaskCategory("Basic/CircleCollider2D")]
	[TaskDescription("Stores the radius of the CircleCollider2D. Returns Success.")]
	public class GetRadius : Action
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x0000E768 File Offset: 0x0000C968
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		public override TaskStatus OnUpdate()
		{
			if (this.circleCollider2D == null)
			{
				Debug.LogWarning("CircleCollider2D is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.circleCollider2D.radius;
			return TaskStatus.Success;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = 0f;
		}

		// Token: 0x040002B2 RID: 690
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002B3 RID: 691
		[RequiredField]
		[Tooltip("The radius of the CircleCollider2D")]
		public SharedFloat storeValue;

		// Token: 0x040002B4 RID: 692
		private CircleCollider2D circleCollider2D;

		// Token: 0x040002B5 RID: 693
		private GameObject prevGameObject;
	}
}
