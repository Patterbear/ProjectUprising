using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000068 RID: 104
	[TaskDescription("Plays an animator state. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class Play : Action
	{
		// Token: 0x060002CF RID: 719 RVA: 0x0000B154 File Offset: 0x00009354
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000B198 File Offset: 0x00009398
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.Play(this.stateName.Value, this.layer, this.normalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000B1E8 File Offset: 0x000093E8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stateName = string.Empty;
			this.layer = -1;
			this.normalizedTime = float.NegativeInfinity;
		}

		// Token: 0x0400016C RID: 364
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400016D RID: 365
		[Tooltip("The name of the state")]
		public SharedString stateName;

		// Token: 0x0400016E RID: 366
		[Tooltip("The layer where the state is")]
		public int layer = -1;

		// Token: 0x0400016F RID: 367
		[Tooltip("The normalized time at which the state will play")]
		public float normalizedTime = float.NegativeInfinity;

		// Token: 0x04000170 RID: 368
		private Animator animator;

		// Token: 0x04000171 RID: 369
		private GameObject prevGameObject;
	}
}
