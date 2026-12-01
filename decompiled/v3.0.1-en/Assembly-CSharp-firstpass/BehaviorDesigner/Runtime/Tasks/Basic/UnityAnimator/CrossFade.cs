using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000059 RID: 89
	[TaskDescription("Creates a dynamic transition between the current state and the destination state. Returns Success.")]
	[TaskCategory("Basic/Animator")]
	public class CrossFade : Action
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0000A68C File Offset: 0x0000888C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000A6D0 File Offset: 0x000088D0
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.CrossFade(this.stateName.Value, this.transitionDuration.Value, this.layer, this.normalizedTime);
			return TaskStatus.Success;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000A728 File Offset: 0x00008928
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.stateName = string.Empty;
			this.transitionDuration = 0f;
			this.layer = -1;
			this.normalizedTime = float.NegativeInfinity;
		}

		// Token: 0x04000125 RID: 293
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000126 RID: 294
		[Tooltip("The name of the state")]
		public SharedString stateName;

		// Token: 0x04000127 RID: 295
		[Tooltip("The duration of the transition. Value is in source state normalized time")]
		public SharedFloat transitionDuration;

		// Token: 0x04000128 RID: 296
		[Tooltip("The layer where the state is")]
		public int layer = -1;

		// Token: 0x04000129 RID: 297
		[Tooltip("The normalized time at which the state will play")]
		public float normalizedTime = float.NegativeInfinity;

		// Token: 0x0400012A RID: 298
		private Animator animator;

		// Token: 0x0400012B RID: 299
		private GameObject prevGameObject;
	}
}
