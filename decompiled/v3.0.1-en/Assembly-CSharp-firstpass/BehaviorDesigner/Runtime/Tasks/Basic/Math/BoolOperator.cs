using System;

namespace BehaviorDesigner.Runtime.Tasks.Basic.Math
{
	// Token: 0x020000EF RID: 239
	[TaskDescription("Performs a math operation on two bools: AND, OR, NAND, or XOR.")]
	[TaskCategory("Basic/Math")]
	public class BoolOperator : Action
	{
		// Token: 0x060004CA RID: 1226 RVA: 0x0000FFAC File Offset: 0x0000E1AC
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case BoolOperator.Operation.AND:
				this.storeResult.Value = (this.bool1.Value && this.bool2.Value);
				break;
			case BoolOperator.Operation.OR:
				this.storeResult.Value = (this.bool1.Value || this.bool2.Value);
				break;
			case BoolOperator.Operation.NAND:
				this.storeResult.Value = (!this.bool1.Value || !this.bool2.Value);
				break;
			case BoolOperator.Operation.XOR:
				this.storeResult.Value = (this.bool1.Value ^ this.bool2.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00010090 File Offset: 0x0000E290
		public override void OnReset()
		{
			this.operation = BoolOperator.Operation.AND;
			this.bool1.Value = false;
			this.bool2.Value = false;
			this.storeResult.Value = false;
		}

		// Token: 0x04000341 RID: 833
		[Tooltip("The operation to perform")]
		public BoolOperator.Operation operation;

		// Token: 0x04000342 RID: 834
		[Tooltip("The first bool")]
		public SharedBool bool1;

		// Token: 0x04000343 RID: 835
		[Tooltip("The second bool")]
		public SharedBool bool2;

		// Token: 0x04000344 RID: 836
		[Tooltip("The variable to store the result")]
		public SharedBool storeResult;

		// Token: 0x020000F0 RID: 240
		public enum Operation
		{
			// Token: 0x04000346 RID: 838
			AND,
			// Token: 0x04000347 RID: 839
			OR,
			// Token: 0x04000348 RID: 840
			NAND,
			// Token: 0x04000349 RID: 841
			XOR
		}
	}
}
