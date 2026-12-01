using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityDebug
{
	// Token: 0x020000BD RID: 189
	[TaskDescription("Log a variable value.")]
	[TaskCategory("Basic/Debug")]
	public class LogValue : Action
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		public override TaskStatus OnUpdate()
		{
			Debug.Log(this.variable.Value.value.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000E9F8 File Offset: 0x0000CBF8
		public override void OnReset()
		{
			this.variable = null;
		}

		// Token: 0x040002C0 RID: 704
		[Tooltip("The variable to output")]
		public SharedGenericVariable variable;
	}
}
