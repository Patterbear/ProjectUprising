using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000066 RID: 102
	[TaskDescription("Returns success if the specified parameter is controlled by an additional curve on an animation.")]
	[TaskCategory("Basic/Animator")]
	public class IsParameterControlledByCurve : Conditional
	{
		// Token: 0x060002C7 RID: 711 RVA: 0x0000AF5C File Offset: 0x0000915C
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000AFA0 File Offset: 0x000091A0
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			return (!this.animator.IsParameterControlledByCurve(this.paramaterName.Value)) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000AFEC File Offset: 0x000091EC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.paramaterName = string.Empty;
		}

		// Token: 0x0400015E RID: 350
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400015F RID: 351
		[Tooltip("The name of the parameter")]
		public SharedString paramaterName;

		// Token: 0x04000160 RID: 352
		private Animator animator;

		// Token: 0x04000161 RID: 353
		private GameObject prevGameObject;
	}
}
