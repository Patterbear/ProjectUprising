using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000FB RID: 251
	[TaskCategory("Basic/Math")]
	[TaskDescription("Performs a math operation on two integers: Add, Subtract, Multiply, Divide, Min, or Max.")]
	public class IntOperator : Action
	{
		// Token: 0x060004E2 RID: 1250 RVA: 0x00010610 File Offset: 0x0000E810
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case IntOperator.Operation.Add:
				this.storeResult.Value = this.integer1.Value + this.integer2.Value;
				break;
			case IntOperator.Operation.Subtract:
				this.storeResult.Value = this.integer1.Value - this.integer2.Value;
				break;
			case IntOperator.Operation.Multiply:
				this.storeResult.Value = this.integer1.Value * this.integer2.Value;
				break;
			case IntOperator.Operation.Divide:
				this.storeResult.Value = this.integer1.Value / this.integer2.Value;
				break;
			case IntOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(this.integer1.Value, this.integer2.Value);
				break;
			case IntOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(this.integer1.Value, this.integer2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001073C File Offset: 0x0000E93C
		public override void OnReset()
		{
			this.operation = IntOperator.Operation.Add;
			this.integer1.Value = 0;
			this.integer2.Value = 0;
			this.storeResult.Value = 0;
		}

		// Token: 0x04000371 RID: 881
		[Tooltip("The operation to perform")]
		public IntOperator.Operation operation;

		// Token: 0x04000372 RID: 882
		[Tooltip("The first integer")]
		public SharedInt integer1;

		// Token: 0x04000373 RID: 883
		[Tooltip("The second integer")]
		public SharedInt integer2;

		// Token: 0x04000374 RID: 884
		[Tooltip("The variable to store the result")]
		[RequiredField]
		public SharedInt storeResult;

		// Token: 0x020000FC RID: 252
		public enum Operation
		{
			// Token: 0x04000376 RID: 886
			Add,
			// Token: 0x04000377 RID: 887
			Subtract,
			// Token: 0x04000378 RID: 888
			Multiply,
			// Token: 0x04000379 RID: 889
			Divide,
			// Token: 0x0400037A RID: 890
			Min,
			// Token: 0x0400037B RID: 891
			Max
		}
	}
}
