using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B6 RID: 182
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Sets the slope limit of the CharacterController. Returns Success.")]
	public class SetSlopeLimit : Action
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0000E570 File Offset: 0x0000C770
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.slopeLimit = this.slopeLimit.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.slopeLimit = 0f;
		}

		// Token: 0x040002A6 RID: 678
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002A7 RID: 679
		[Tooltip("The slope limit of the CharacterController")]
		public SharedFloat slopeLimit;

		// Token: 0x040002A8 RID: 680
		private CharacterController characterController;

		// Token: 0x040002A9 RID: 681
		private GameObject prevGameObject;
	}
}
