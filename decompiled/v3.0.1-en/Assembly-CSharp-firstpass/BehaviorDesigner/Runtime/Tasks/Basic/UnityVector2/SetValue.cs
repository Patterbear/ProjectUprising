using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector2
{
	// Token: 0x020001E7 RID: 487
	[TaskCategory("Basic/Vector2")]
	[TaskDescription("Sets the value of the Vector2.")]
	public class SetValue : Action
	{
		// Token: 0x06000821 RID: 2081 RVA: 0x00018C6C File Offset: 0x00016E6C
		public override TaskStatus OnUpdate()
		{
			this.vector2Variable.Value = this.vector2Value.Value;
			return TaskStatus.Success;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00018C88 File Offset: 0x00016E88
		public override void OnReset()
		{
			this.vector2Value = (this.vector2Variable = Vector2.zero);
		}

		// Token: 0x04000690 RID: 1680
		[Tooltip("The Vector2 to get the values of")]
		public SharedVector2 vector2Value;

		// Token: 0x04000691 RID: 1681
		[Tooltip("The Vector2 to set the values of")]
		public SharedVector2 vector2Variable;
	}
}
