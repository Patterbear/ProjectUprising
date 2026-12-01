using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000065 RID: 101
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Returns success if the specified AnimatorController layer in a transition.")]
	public class IsInTransition : Conditional
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x0000AEAC File Offset: 0x000090AC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000AEF0 File Offset: 0x000090F0
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			return (!this.animator.IsInTransition(this.index.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000AF3C File Offset: 0x0000913C
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.index = 0;
		}

		// Token: 0x0400015A RID: 346
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400015B RID: 347
		[Tooltip("The layer's index")]
		public SharedInt index;

		// Token: 0x0400015C RID: 348
		private Animator animator;

		// Token: 0x0400015D RID: 349
		private GameObject prevGameObject;
	}
}
