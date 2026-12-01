using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCircleCollider2D
{
	// Token: 0x020000BA RID: 186
	[TaskCategory("Basic/CircleCollider2D")]
	[TaskDescription("Sets the radius of the CircleCollider2D. Returns Success.")]
	public class SetRadius : Action
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x0000E814 File Offset: 0x0000CA14
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000E858 File Offset: 0x0000CA58
		public override TaskStatus OnUpdate()
		{
			if (this.circleCollider2D == null)
			{
				Debug.LogWarning("CircleCollider2D is null");
				return TaskStatus.Failure;
			}
			this.circleCollider2D.radius = this.radius.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000E89C File Offset: 0x0000CA9C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.radius = 0f;
		}

		// Token: 0x040002B6 RID: 694
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002B7 RID: 695
		[Tooltip("The radius of the CircleCollider2D")]
		public SharedFloat radius;

		// Token: 0x040002B8 RID: 696
		private CircleCollider2D circleCollider2D;

		// Token: 0x040002B9 RID: 697
		private GameObject prevGameObject;
	}
}
