using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000AF RID: 175
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Stores the velocity of the CharacterController. Returns Success.")]
	public class GetVelocity : Action
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		public override void OnStart()
		{
			GameObject defaultGameObject = base.GetDefaultGameObject(this.targetGameObject.Value);
			if (defaultGameObject != this.prevGameObject)
			{
				this.characterController = defaultGameObject.GetComponent<CharacterController>();
				this.prevGameObject = defaultGameObject;
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000E114 File Offset: 0x0000C314
		public override TaskStatus OnUpdate()
		{
			if (this.characterController == null)
			{
				Debug.LogWarning("CharacterController is null");
				return TaskStatus.Failure;
			}
			this.storeValue.Value = this.characterController.velocity;
			return TaskStatus.Success;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000E158 File Offset: 0x0000C358
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.storeValue = Vector3.zero;
		}

		// Token: 0x0400028B RID: 651
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x0400028C RID: 652
		[RequiredField]
		[Tooltip("The velocity of the CharacterController")]
		public SharedVector3 storeValue;

		// Token: 0x0400028D RID: 653
		private CharacterController characterController;

		// Token: 0x0400028E RID: 654
		private GameObject prevGameObject;
	}
}
