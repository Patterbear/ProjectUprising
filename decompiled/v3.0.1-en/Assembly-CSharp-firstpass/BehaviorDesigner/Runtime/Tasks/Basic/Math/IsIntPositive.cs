using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000FE RID: 254
	[TaskDescription("Is the int a positive value?")]
	[TaskCategory("Basic/Math")]
	public class IsIntPositive : Conditional
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x000107B0 File Offset: 0x0000E9B0
		public override TaskStatus OnUpdate()
		{
			return (this.intVariable.Value <= 0) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000107CC File Offset: 0x0000E9CC
		public override void OnReset()
		{
			this.intVariable = 0;
		}

		// Token: 0x0400037D RID: 893
		[Tooltip("The int to check if positive")]
		public SharedInt intVariable;
	}
}
