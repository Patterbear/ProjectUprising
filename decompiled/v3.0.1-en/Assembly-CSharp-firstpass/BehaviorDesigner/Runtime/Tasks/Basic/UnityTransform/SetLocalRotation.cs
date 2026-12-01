using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityTransform
{
	// Token: 0x020001D0 RID: 464
	[TaskDescription("Sets the local rotation of the Transform. Returns Success.")]
	[TaskCategory("Basic/Transform")]
	public class SetLocalRotation : Action
	{
		// Token: 0x060007D7 RID: 2007 RVA: 0x000180E8 File Offset: 0x000162E8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.targetTransform = defaultGameObject.GetComponent<Transform>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001812C File Offset: 0x0001632C
		public override TaskStatus OnUpdate()
		{
			if (this.targetTransform == null)
			{
				Debug.LogWarning("Transform is null");
				return TaskStatus.Failure;
			}
			this.targetTransform.localRotation = this.localRotation.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00018170 File Offset: 0x00016370
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.localRotation = Quaternion.identity;
		}

		// Token: 0x04000646 RID: 1606
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000647 RID: 1607
		[Tooltip("The local rotation of the Transform")]
		public SharedQuaternion localRotation;

		// Token: 0x04000648 RID: 1608
		private Transform targetTransform;

		// Token: 0x04000649 RID: 1609
		private GameObject prevGameObject;
	}
}
