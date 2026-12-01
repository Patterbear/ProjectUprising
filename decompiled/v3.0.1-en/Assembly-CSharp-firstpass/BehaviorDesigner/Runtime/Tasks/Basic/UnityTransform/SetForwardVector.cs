using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CD RID: 461
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the forward vector of the Transform. Returns Success.")]
	public class SetForwardVector : Action
	{
		// Token: 0x060007CB RID: 1995 RVA: 0x00017EE4 File Offset: 0x000160E4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x00017F28 File Offset: 0x00016128
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.forward = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x00017F6C File Offset: 0x0001616C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x0400063A RID: 1594
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400063B RID: 1595
		[Tooltip("The position of the Transform")]
		public SharedVector3 position;

		// Token: 0x0400063C RID: 1596
		private Transform targetTransform;

		// Token: 0x0400063D RID: 1597
		private GameObject prevGameObject;
	}
}
