using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001BB RID: 443
	[TaskDescription("Stores the transform child at the specified index. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class GetChild : Action
	{
		// Token: 0x06000783 RID: 1923 RVA: 0x0001727C File Offset: 0x0001547C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x000172C0 File Offset: 0x000154C0
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0001730C File Offset: 0x0001550C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
			this.storeValue = null;
		}

		// Token: 0x040005ED RID: 1517
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040005EE RID: 1518
		[Tooltip("The index of the child")]
		public SharedInt index;

		// Token: 0x040005EF RID: 1519
		[Tooltip("The child of the Transform")]
		[RequiredField]
		public SharedTransform storeValue;

		// Token: 0x040005F0 RID: 1520
		private Transform targetTransform;

		// Token: 0x040005F1 RID: 1521
		private GameObject prevGameObject;
	}
}
