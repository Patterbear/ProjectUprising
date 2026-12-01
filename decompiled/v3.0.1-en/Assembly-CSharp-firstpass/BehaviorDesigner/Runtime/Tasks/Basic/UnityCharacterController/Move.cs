using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B2 RID: 178
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("A more complex move function taking absolute movement deltas. Returns Success.")]
	public class Move : Action
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000E2CC File Offset: 0x0000C4CC
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000E310 File Offset: 0x0000C510
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.characterController.Move(this.motion.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000E348 File Offset: 0x0000C548
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.motion = Vector3.zero;
		}

		// Token: 0x04000296 RID: 662
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000297 RID: 663
		[Tooltip("The amount to move")]
		public SharedVector3 motion;

		// Token: 0x04000298 RID: 664
		private CharacterController characterController;

		// Token: 0x04000299 RID: 665
		private GameObject prevGameObject;
	}
}
