using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C9 RID: 457
	[TaskDescription("Rotates the transform so the forward vector points at worldPosition. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class LookAt : Action
	{
		// Token: 0x060007BB RID: 1979 RVA: 0x00017BD8 File Offset: 0x00015DD8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x00017C1C File Offset: 0x00015E1C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.LookAt(this.worldPosition.Value, this.worldUp);
			return TaskStatus.Success;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x00017C64 File Offset: 0x00015E64
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.worldPosition = Vector3.up;
			this.worldUp = Vector3.up;
		}

		// Token: 0x04000626 RID: 1574
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000627 RID: 1575
		[Tooltip("Point to look at")]
		public SharedVector3 worldPosition;

		// Token: 0x04000628 RID: 1576
		[Tooltip("Vector specifying the upward direction")]
		public Vector3 worldUp;

		// Token: 0x04000629 RID: 1577
		private Transform targetTransform;

		// Token: 0x0400062A RID: 1578
		private GameObject prevGameObject;
	}
}
