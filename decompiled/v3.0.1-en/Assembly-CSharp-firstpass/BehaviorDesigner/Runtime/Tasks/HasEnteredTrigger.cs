using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200021D RID: 541
	[TaskDescription("Returns success when an object enters the trigger.")]
	[TaskCategory("Physics")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	public class HasEnteredTrigger : Conditional
	{
		// Token: 0x060009B5 RID: 2485 RVA: 0x000209E0 File Offset: 0x0001EBE0
		public override TaskStatus OnUpdate()
		{
			return (!this.enteredTrigger) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x000209F4 File Offset: 0x0001EBF4
		public override void OnEnd()
		{
			this.enteredTrigger = false;
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00020A00 File Offset: 0x0001EC00
		public override void OnTriggerEnter(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(other.gameObject.tag))
			{
				this.otherGameObject.Value = other.gameObject;
				this.enteredTrigger = true;
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00020A5C File Offset: 0x0001EC5C
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.otherGameObject = null;
		}

		// Token: 0x0400076C RID: 1900
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		public SharedString tag = string.Empty;

		// Token: 0x0400076D RID: 1901
		[Tooltip("The object that entered the trigger")]
		public SharedGameObject otherGameObject;

		// Token: 0x0400076E RID: 1902
		private bool enteredTrigger;
	}
}
