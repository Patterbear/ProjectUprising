using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000221 RID: 545
	[TaskDescription("Returns success when an object exits the trigger.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskCategory("Physics")]
	public class HasExitedTrigger : Conditional
	{
		// Token: 0x060009C9 RID: 2505 RVA: 0x00020C90 File Offset: 0x0001EE90
		public override TaskStatus OnUpdate()
		{
			return (!this.exitedTrigger) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00020CA4 File Offset: 0x0001EEA4
		public override void OnEnd()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00020CB0 File Offset: 0x0001EEB0
		public override void OnTriggerExit(Collider other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(other.gameObject.tag))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00020D0C File Offset: 0x0001EF0C
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.otherGameObject = null;
		}

		// Token: 0x04000778 RID: 1912
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		public SharedString tag = string.Empty;

		// Token: 0x04000779 RID: 1913
		[Tooltip("The object that exited the trigger")]
		public SharedGameObject otherGameObject;

		// Token: 0x0400077A RID: 1914
		private bool exitedTrigger;
	}
}
