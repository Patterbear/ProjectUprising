using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CA RID: 458
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Applies a rotation. Returns Success.")]
	public class Rotate : Action
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x00017CA4 File Offset: 0x00015EA4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00017CE8 File Offset: 0x00015EE8
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.Rotate(this.eulerAngles.Value, this.relativeTo);
			return TaskStatus.Success;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00017D30 File Offset: 0x00015F30
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.eulerAngles = Vector3.zero;
			this.relativeTo = Space.Self;
		}

		// Token: 0x0400062B RID: 1579
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400062C RID: 1580
		[Tooltip("Amount to rotate")]
		public SharedVector3 eulerAngles;

		// Token: 0x0400062D RID: 1581
		[Tooltip("Specifies which axis the rotation is relative to")]
		public Space relativeTo = Space.Self;

		// Token: 0x0400062E RID: 1582
		private Transform targetTransform;

		// Token: 0x0400062F RID: 1583
		private GameObject prevGameObject;
	}
}
