using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityAnimator
{
	// Token: 0x02000072 RID: 114
	[TaskCategory("Basic/Animator")]
	[TaskDescription("Sets the animator in playback mode.")]
	public class StartPlayback : Action
	{
		// Token: 0x060002FA RID: 762 RVA: 0x0000BA14 File Offset: 0x00009C14
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.animator = defaultGameObject.GetComponent<Animator>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000BA58 File Offset: 0x00009C58
		public override TaskStatus OnUpdate()
		{
			if (this.animator == null)
			{
				Debug.LogWarning("Animator is null");
				return TaskStatus.Failure;
			}
			this.animator.StartPlayback();
			return TaskStatus.Success;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000BA84 File Offset: 0x00009C84
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x040001A4 RID: 420
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040001A5 RID: 421
		private Animator animator;

		// Token: 0x040001A6 RID: 422
		private GameObject prevGameObject;
	}
}
