using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityCharacterController
{
	// Token: 0x020000B0 RID: 176
	[TaskCategory("Basic/CharacterController")]
	[TaskDescription("Returns Success if the collider hit another object, otherwise Failure.")]
	public class HasColliderHit : Conditional
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0000E18C File Offset: 0x0000C38C
		public override TaskStatus OnUpdate()
		{
			return (!this.enteredCollision) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000E1AC File Offset: 0x0000C3AC
		public override void OnControllerColliderHit(ControllerColliderHit hit)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(hit.gameObject.tag))
			{
				this.collidedGameObject.Value = hit.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000E208 File Offset: 0x0000C408
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.tag = string.Empty;
			this.collidedGameObject = null;
		}

		// Token: 0x0400028F RID: 655
		[Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000290 RID: 656
		[Tooltip("The tag of the GameObject to check for a collision against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000291 RID: 657
		[Tooltip("The object that started the collision")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04000292 RID: 658
		private bool enteredCollision;
	}
}
