using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000069 RID: 105
	[TaskDescription("Sets if root motion is applied. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class SetApplyRootMotion : Action
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000B21C File Offset: 0x0000941C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000B260 File Offset: 0x00009460
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.applyRootMotion = this.rootMotion.Value;
			return TaskStatus.Success;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000B2A4 File Offset: 0x000094A4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.rootMotion = false;
		}

		// Token: 0x04000172 RID: 370
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000173 RID: 371
		[Tooltip("Is root motion applied?")]
		public SharedBool rootMotion;

		// Token: 0x04000174 RID: 372
		private Animator animator;

		// Token: 0x04000175 RID: 373
		private GameObject prevGameObject;
	}
}
