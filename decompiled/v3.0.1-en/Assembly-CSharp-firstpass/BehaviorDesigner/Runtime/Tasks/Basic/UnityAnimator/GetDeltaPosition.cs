using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x0200005C RID: 92
	[TaskDescription("Gets the avatar delta position for the last evaluated frame. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class GetDeltaPosition : Action
	{
		// Token: 0x060002A0 RID: 672 RVA: 0x0000A8D4 File Offset: 0x00008AD4
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000A918 File Offset: 0x00008B18
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.animator.deltaPosition;
			return TaskStatus.Success;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000A95C File Offset: 0x00008B5C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x04000135 RID: 309
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000136 RID: 310
		[RequiredField]
		[Tooltip("The avatar delta position")]
		public SharedVector3 storeValue;

		// Token: 0x04000137 RID: 311
		private Animator animator;

		// Token: 0x04000138 RID: 312
		private GameObject prevGameObject;
	}
}
