using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CC RID: 460
	[TaskDescription("Sets the euler angles of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class SetEulerAngles : Action
	{
		// Token: 0x060007C7 RID: 1991 RVA: 0x00017E38 File Offset: 0x00016038
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x00017E7C File Offset: 0x0001607C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.eulerAngles = this.eulerAngles.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00017EC0 File Offset: 0x000160C0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
		}

		// Token: 0x04000636 RID: 1590
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000637 RID: 1591
		[Tooltip("The euler angles of the Transform")]
		public SharedVector3 eulerAngles;

		// Token: 0x04000638 RID: 1592
		private Transform targetTransform;

		// Token: 0x04000639 RID: 1593
		private GameObject prevGameObject;
	}
}
