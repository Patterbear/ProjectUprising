using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CE RID: 462
	[TaskDescription("Sets the local euler angles of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class SetLocalEulerAngles : Action
	{
		// Token: 0x060007CF RID: 1999 RVA: 0x00017F90 File Offset: 0x00016190
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00017FD4 File Offset: 0x000161D4
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.localEulerAngles = this.localEulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00018018 File Offset: 0x00016218
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.localEulerAngles = Vector3.zero;
		}

		// Token: 0x0400063E RID: 1598
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400063F RID: 1599
		[Tooltip("The local euler angles of the Transform")]
		public SharedVector3 localEulerAngles;

		// Token: 0x04000640 RID: 1600
		private Transform targetTransform;

		// Token: 0x04000641 RID: 1601
		private GameObject prevGameObject;
	}
}
