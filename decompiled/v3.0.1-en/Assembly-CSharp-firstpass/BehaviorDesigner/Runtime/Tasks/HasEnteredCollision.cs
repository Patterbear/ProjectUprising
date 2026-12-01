using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021B RID: 539
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskDescription("Returns success when a collision starts.")]
	[TaskCategory("Physics")]
	public class HasEnteredCollision : Conditional
	{
		// Token: 0x060009AB RID: 2475 RVA: 0x00020880 File Offset: 0x0001EA80
		public override TaskStatus OnUpdate()
		{
			return (!this.enteredCollision) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00020894 File Offset: 0x0001EA94
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x000208A0 File Offset: 0x0001EAA0
		public override void OnCollisionEnter(Collision collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(collision.gameObject.tag))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000208FC File Offset: 0x0001EAFC
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.collidedGameObject = null;
		}

		// Token: 0x04000766 RID: 1894
		[Tooltip("The tag of the GameObject to check for a collision against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000767 RID: 1895
		[Tooltip("The object that started the collision")]
		public SharedGameObject collidedGameObject;

		// Token: 0x04000768 RID: 1896
		private bool enteredCollision;
	}
}
