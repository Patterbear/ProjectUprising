using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C4 RID: 452
	[TaskDescription("Stores the position of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetPosition : Action
	{
		// Token: 0x060007A7 RID: 1959 RVA: 0x00017880 File Offset: 0x00015A80
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000178C4 File Offset: 0x00015AC4
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.position;
			return TaskStatus.Success;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00017908 File Offset: 0x00015B08
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000612 RID: 1554
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000613 RID: 1555
		[Tooltip("The position of the Transform")]
		[RequiredField]
		public SharedVector3 storeValue;

		// Token: 0x04000614 RID: 1556
		private Transform targetTransform;

		// Token: 0x04000615 RID: 1557
		private GameObject prevGameObject;
	}
}
