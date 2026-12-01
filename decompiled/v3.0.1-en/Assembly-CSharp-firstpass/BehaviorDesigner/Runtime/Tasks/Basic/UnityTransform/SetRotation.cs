using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D5 RID: 469
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the rotation of the Transform. Returns Success.")]
	public class SetRotation : Action
	{
		// Token: 0x060007EB RID: 2027 RVA: 0x00018438 File Offset: 0x00016638
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x0001847C File Offset: 0x0001667C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.rotation = this.rotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x000184C0 File Offset: 0x000166C0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rotation = Quaternion.identity;
		}

		// Token: 0x0400065A RID: 1626
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400065B RID: 1627
		[Tooltip("The rotation of the Transform")]
		public SharedQuaternion rotation;

		// Token: 0x0400065C RID: 1628
		private Transform targetTransform;

		// Token: 0x0400065D RID: 1629
		private GameObject prevGameObject;
	}
}
