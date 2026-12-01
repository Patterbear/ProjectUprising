using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001BF RID: 447
	[TaskDescription("Stores the local euler angles of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetLocalEulerAngles : Action
	{
		// Token: 0x06000793 RID: 1939 RVA: 0x00017530 File Offset: 0x00015730
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00017574 File Offset: 0x00015774
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localEulerAngles;
			return TaskStatus.Success;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x000175B8 File Offset: 0x000157B8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040005FE RID: 1534
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005FF RID: 1535
		[RequiredField]
		[Tooltip("The local euler angles of the Transform")]
		public SharedVector3 storeValue;

		// Token: 0x04000600 RID: 1536
		private Transform targetTransform;

		// Token: 0x04000601 RID: 1537
		private GameObject prevGameObject;
	}
}
