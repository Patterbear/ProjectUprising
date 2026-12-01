using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001CB RID: 459
	[TaskDescription("Applies a rotation. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class RotateAround : Action
	{
		// Token: 0x060007C3 RID: 1987 RVA: 0x00017D58 File Offset: 0x00015F58
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00017D9C File Offset: 0x00015F9C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.RotateAround(this.point.Value, this.axis.Value, this.angle.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00017DF4 File Offset: 0x00015FF4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.point = Vector3.zero;
			this.axis = Vector3.zero;
			this.angle = 0f;
		}

		// Token: 0x04000630 RID: 1584
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000631 RID: 1585
		[Tooltip("Point to rotate around")]
		public SharedVector3 point;

		// Token: 0x04000632 RID: 1586
		[Tooltip("Axis to rotate around")]
		public SharedVector3 axis;

		// Token: 0x04000633 RID: 1587
		[Tooltip("Amount to rotate")]
		public SharedFloat angle;

		// Token: 0x04000634 RID: 1588
		private Transform targetTransform;

		// Token: 0x04000635 RID: 1589
		private GameObject prevGameObject;
	}
}
