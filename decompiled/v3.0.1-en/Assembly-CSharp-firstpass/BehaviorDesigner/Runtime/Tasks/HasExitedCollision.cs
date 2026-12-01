using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021F RID: 543
	[TaskDescription("Returns success when a collision ends.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskCategory("Physics")]
	public class HasExitedCollision : Conditional
	{
		// Token: 0x060009BF RID: 2495 RVA: 0x00020B40 File Offset: 0x0001ED40
		public override TaskStatus OnUpdate()
		{
			return (!this.exitedCollision) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00020B54 File Offset: 0x0001ED54
		public override void OnEnd()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00020B60 File Offset: 0x0001ED60
		public override void OnCollisionExit(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(collision.gameObject.tag))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00020BBC File Offset: 0x0001EDBC
		public override void OnReset()
		{
			this.collidedGameObject = null;
		}

		// Token: 0x04000772 RID: 1906
		[Tooltip("The tag of the GameObject to check for a collision against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000773 RID: 1907
		[Tooltip("The object that exited the collision")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04000774 RID: 1908
		private bool exitedCollision;
	}
}
