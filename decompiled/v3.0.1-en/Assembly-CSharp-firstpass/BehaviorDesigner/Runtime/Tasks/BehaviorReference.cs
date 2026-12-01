using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x0200003E RID: 62
	[TaskIcon("BehaviorTreeReferenceIcon.png")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=53")]
	[TaskDescription("Behavior Reference allows you to run another behavior tree within the current behavior tree.")]
	public abstract class BehaviorReference : Action
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00008FE0 File Offset: 0x000071E0
		public virtual ExternalBehavior[] GetExternalBehaviors()
		{
			return this.externalBehaviors;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00008FE8 File Offset: 0x000071E8
		public override void OnReset()
		{
			this.externalBehaviors = null;
		}

		// Token: 0x040000B4 RID: 180
		[Tooltip("External behavior array that this task should reference")]
		[RequiredField]
		public ExternalBehavior[] externalBehaviors;

		// Token: 0x040000B5 RID: 181
		[HideInInspector]
		public bool collapsed;
	}
}
