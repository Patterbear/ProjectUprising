using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D6 RID: 470
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Sets the up vector of the Transform. Returns Success.")]
	public class SetUpVector : Action
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x000184E4 File Offset: 0x000166E4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00018528 File Offset: 0x00016728
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.up = this.position.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0001856C File Offset: 0x0001676C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.position = Vector3.zero;
		}

		// Token: 0x0400065E RID: 1630
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400065F RID: 1631
		[Tooltip("The position of the Transform")]
		public SharedVector3 position;

		// Token: 0x04000660 RID: 1632
		private Transform targetTransform;

		// Token: 0x04000661 RID: 1633
		private GameObject prevGameObject;
	}
}
