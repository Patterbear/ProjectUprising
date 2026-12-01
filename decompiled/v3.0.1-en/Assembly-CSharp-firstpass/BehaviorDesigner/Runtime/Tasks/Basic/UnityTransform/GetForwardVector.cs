using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001BE RID: 446
	[TaskDescription("Stores the forward vector of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetForwardVector : Action
	{
		// Token: 0x0600078F RID: 1935 RVA: 0x00017484 File Offset: 0x00015684
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x000174C8 File Offset: 0x000156C8
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.forward;
			return TaskStatus.Success;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x0001750C File Offset: 0x0001570C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x040005FA RID: 1530
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005FB RID: 1531
		[Tooltip("The position of the Transform")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x040005FC RID: 1532
		private Transform targetTransform;

		// Token: 0x040005FD RID: 1533
		private GameObject prevGameObject;
	}
}
