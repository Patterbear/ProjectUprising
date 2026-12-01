using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000220 RID: 544
	[TaskCategory("Physics")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskDescription("Returns success when a 2D collision ends.")]
	public class HasExitedCollision2D : Conditional
	{
		// Token: 0x060009C4 RID: 2500 RVA: 0x00020BE0 File Offset: 0x0001EDE0
		public override TaskStatus OnUpdate()
		{
			return (!this.exitedCollision) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00020BF4 File Offset: 0x0001EDF4
		public override void OnEnd()
		{
			this.exitedCollision = false;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00020C00 File Offset: 0x0001EE00
		public override void OnCollisionExit2D(Collision2D collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(collision.gameObject.tag))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.exitedCollision = true;
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00020C5C File Offset: 0x0001EE5C
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.collidedGameObject = null;
		}

		// Token: 0x04000775 RID: 1909
		[Tooltip("The tag of the GameObject to check for a collision against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000776 RID: 1910
		[Tooltip("The object that exited the collision")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04000777 RID: 1911
		private bool exitedCollision;
	}
}
