using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001C8 RID: 456
	[TaskCategory("Basic/Transform")]
	[TaskDescription("Returns Success if the transform is a child of the specified GameObject.")]
	public class IsChildOf : Conditional
	{
		// Token: 0x060007B7 RID: 1975 RVA: 0x00017B30 File Offset: 0x00015D30
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00017B74 File Offset: 0x00015D74
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			return (!this.targetTransform.IsChildOf(this.transformName.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00017BC0 File Offset: 0x00015DC0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.transformName = null;
		}

		// Token: 0x04000622 RID: 1570
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000623 RID: 1571
		[Tooltip("The interested transform")]
		public SharedTransform transformName;

		// Token: 0x04000624 RID: 1572
		private Transform targetTransform;

		// Token: 0x04000625 RID: 1573
		private GameObject prevGameObject;
	}
}
