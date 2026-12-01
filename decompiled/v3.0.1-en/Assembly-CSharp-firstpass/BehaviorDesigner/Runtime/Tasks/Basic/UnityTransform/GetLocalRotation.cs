using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C1 RID: 449
	[TaskDescription("Stores the local rotation of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetLocalRotation : Action
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x00017688 File Offset: 0x00015888
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x000176CC File Offset: 0x000158CC
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.localRotation;
			return TaskStatus.Success;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00017710 File Offset: 0x00015910
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Quaternion.identity;
		}

		// Token: 0x04000606 RID: 1542
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000607 RID: 1543
		[RequiredField]
		[Tooltip("The local rotation of the Transform")]
		public SharedQuaternion storeValue;

		// Token: 0x04000608 RID: 1544
		private Transform targetTransform;

		// Token: 0x04000609 RID: 1545
		private GameObject prevGameObject;
	}
}
