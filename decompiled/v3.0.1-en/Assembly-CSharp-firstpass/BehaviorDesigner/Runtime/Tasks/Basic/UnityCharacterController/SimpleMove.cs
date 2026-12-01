using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B8 RID: 184
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Moves the character with speed. Returns Success.")]
	public class SimpleMove : Action
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000E70C File Offset: 0x0000C90C
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.SimpleMove(this.speed.Value);
			return TaskStatus.Success;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000E744 File Offset: 0x0000C944
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.speed = Vector3.zero;
		}

		// Token: 0x040002AE RID: 686
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x040002AF RID: 687
		[Tooltip("The speed of the movement")]
		public SharedVector3 speed;

		// Token: 0x040002B0 RID: 688
		private CharacterController characterController;

		// Token: 0x040002B1 RID: 689
		private GameObject prevGameObject;
	}
}
