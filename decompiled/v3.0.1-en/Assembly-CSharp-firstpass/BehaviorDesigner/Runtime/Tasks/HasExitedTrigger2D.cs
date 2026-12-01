using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000222 RID: 546
	[TaskDescription("Returns success when an object exits the 2D trigger.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=110")]
	[TaskCategory("Physics")]
	public class HasExitedTrigger2D : Conditional
	{
		// Token: 0x060009CE RID: 2510 RVA: 0x00020D40 File Offset: 0x0001EF40
		public override TaskStatus OnUpdate()
		{
			return (!this.exitedTrigger) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00020D54 File Offset: 0x0001EF54
		public override void OnEnd()
		{
			this.exitedTrigger = false;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00020D60 File Offset: 0x0001EF60
		public override void OnTriggerExit2D(Collider2D other)
		{
			if (string.IsNullOrEmpty(this.tag.Value) || this.tag.Value.Equals(other.gameObject.tag))
			{
				this.otherGameObject.Value = other.gameObject;
				this.exitedTrigger = true;
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00020DBC File Offset: 0x0001EFBC
		public override void OnReset()
		{
			this.tag = string.Empty;
			this.otherGameObject = null;
		}

		// Token: 0x0400077B RID: 1915
		[Tooltip("The tag of the GameObject to check for a trigger against")]
		public SharedString tag = string.Empty;

		// Token: 0x0400077C RID: 1916
		[Tooltip("The object that exited the trigger")]
		public SharedGameObject otherGameObject;

		// Token: 0x0400077D RID: 1917
		private bool exitedTrigger;
	}
}
