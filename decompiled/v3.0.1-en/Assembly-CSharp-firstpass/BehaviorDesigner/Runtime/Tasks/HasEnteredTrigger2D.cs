using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021E RID: 542
	[TaskDescription("Returns success when an object enters the 2D trigger.")]
	[TaskCategory("Physics")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	public class HasEnteredTrigger2D : Conditional
	{
		// Token: 0x060009BA RID: 2490 RVA: 0x00020A90 File Offset: 0x0001EC90
		public override TaskStatus OnUpdate()
		{
			return (!this.enteredTrigger) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00020AA4 File Offset: 0x0001ECA4
		public override void OnEnd()
		{
			this.enteredTrigger = false;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00020AB0 File Offset: 0x0001ECB0
		public override void OnTriggerEnter2D(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(other.gameObject.tag))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00020B0C File Offset: 0x0001ED0C
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.otherGameObject = null;
		}

		// Token: 0x0400076F RID: 1903
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000770 RID: 1904
		[Tooltip("The object that entered the trigger")]
		public SharedGameObject otherGameObject;

		// Token: 0x04000771 RID: 1905
		private bool enteredTrigger;
	}
}
