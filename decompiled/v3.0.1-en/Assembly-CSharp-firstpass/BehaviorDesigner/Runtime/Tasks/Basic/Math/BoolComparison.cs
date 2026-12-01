using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000ED RID: 237
	[TaskCategory("Basic/Math")]
	[TaskDescription("Performs a comparison between two bools.")]
	public class BoolComparison : Conditional
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0000FF24 File Offset: 0x0000E124
		public override TaskStatus OnUpdate()
		{
			return (this.bool1.Value != this.bool2.Value) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000FF54 File Offset: 0x0000E154
		public override void OnReset()
		{
			this.bool1.Value = false;
			this.bool2.Value = false;
		}

		// Token: 0x0400033E RID: 830
		[Tooltip("The first bool")]
		public SharedBool bool1;

		// Token: 0x0400033F RID: 831
		[Tooltip("The second bool")]
		public SharedBool bool2;
	}
}
