using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021C RID: 540
	[TaskCategory("Physics")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskDescription("Returns success when a 2D collision starts.")]
	public class HasEnteredCollision2D : Conditional
	{
		// Token: 0x060009B0 RID: 2480 RVA: 0x00020930 File Offset: 0x0001EB30
		public override TaskStatus OnUpdate()
		{
			return (!this.enteredCollision) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00020944 File Offset: 0x0001EB44
		public override void OnEnd()
		{
			this.enteredCollision = false;
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00020950 File Offset: 0x0001EB50
		public override void OnCollisionEnter2D(Collision2D collision)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(collision.gameObject.tag))
			{
				this.collidedGameObject.Value = collision.gameObject;
				this.enteredCollision = true;
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000209AC File Offset: 0x0001EBAC
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.collidedGameObject = null;
		}

		// Token: 0x04000769 RID: 1897
		[Tooltip("The tag of the GameObject to check for a collision against")]
		public SharedString tag = string.Empty;

		// Token: 0x0400076A RID: 1898
		[Tooltip("The object that started the collision")]
		public SharedGameObject collidedGameObject;

		// Token: 0x0400076B RID: 1899
		private bool enteredCollision;
	}
}
