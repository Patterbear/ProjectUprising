using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001FB RID: 507
	[TaskDescription("Sets the value of the Vector3.")]
	[TaskCategory("Basic/Vector3")]
	public class SetValue : Action
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x000194E0 File Offset: 0x000176E0
		public override TaskStatus OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x000194FC File Offset: 0x000176FC
		public override void OnReset()
		{
			this.vector3Value = (this.vector3Variable = Vector3.zero);
		}

		// Token: 0x040006C8 RID: 1736
		[Tooltip("The Vector3 to get the values of")]
		public SharedVector3 vector3Value;

		// Token: 0x040006C9 RID: 1737
		[Tooltip("The Vector3 to set the values of")]
		public SharedVector3 vector3Variable;
	}
}
