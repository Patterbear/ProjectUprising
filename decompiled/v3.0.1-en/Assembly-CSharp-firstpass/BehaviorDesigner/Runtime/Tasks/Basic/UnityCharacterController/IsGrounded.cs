using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B1 RID: 177
	[TaskDescription("Returns Success if the character is grounded, otherwise Failure.")]
	[TaskCategory("Basic/CharacterController")]
	public class IsGrounded : Conditional
	{
		// Token: 0x060003F4 RID: 1012 RVA: 0x0000E230 File Offset: 0x0000C430
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000E274 File Offset: 0x0000C474
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			return (!this.characterController.isGrounded) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		public override void OnReset()
		{
			this.targetGameObject = null;
		}

		// Token: 0x04000293 RID: 659
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000294 RID: 660
		private CharacterController characterController;

		// Token: 0x04000295 RID: 661
		private GameObject prevGameObject;
	}
}
