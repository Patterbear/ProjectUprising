using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000F7 RID: 247
	[TaskDescription("Stores the absolute value of the int.")]
	[TaskCategory("Basic/Math")]
	public class IntAbs : Action
	{
		// Token: 0x060004D9 RID: 1241 RVA: 0x0001042C File Offset: 0x0000E62C
		public override TaskStatus OnUpdate()
		{
			this.intVariable.Value = Mathf.Abs(this.intVariable.Value);
			return TaskStatus.Success;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001044C File Offset: 0x0000E64C
		public override void OnReset()
		{
			this.intVariable = 0;
		}

		// Token: 0x04000363 RID: 867
		[Tooltip("The int to return the absolute value of")]
		public SharedInt intVariable;
	}
}
