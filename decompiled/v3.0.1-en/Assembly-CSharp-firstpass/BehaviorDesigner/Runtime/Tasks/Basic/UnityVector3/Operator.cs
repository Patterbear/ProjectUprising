using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityVector3
{
	// Token: 0x020001F8 RID: 504
	[TaskDescription("Performs a math operation on two Vector3s: Add, Subtract, Multiply, Divide, Min, or Max.")]
	[TaskCategory("Basic/Vector3")]
	public class Operator : Action
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x00019348 File Offset: 0x00017548
		public override TaskStatus OnUpdate()
		{
			switch (this.operation)
			{
			case Operator.Operation.Add:
				this.storeResult.Value = this.firstVector3.Value + this.secondVector3.Value;
				break;
			case Operator.Operation.Subtract:
				this.storeResult.Value = this.firstVector3.Value - this.secondVector3.Value;
				break;
			case Operator.Operation.Scale:
				this.storeResult.Value = Vector3.Scale(this.firstVector3.Value, this.secondVector3.Value);
				break;
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x000193F8 File Offset: 0x000175F8
		public override void OnReset()
		{
			this.operation = Operator.Operation.Add;
			this.firstVector3 = (this.secondVector3 = (this.storeResult = Vector3.zero));
		}

		// Token: 0x040006BB RID: 1723
		[Tooltip("The operation to perform")]
		public Operator.Operation operation;

		// Token: 0x040006BC RID: 1724
		[Tooltip("The first Vector3")]
		public SharedVector3 firstVector3;

		// Token: 0x040006BD RID: 1725
		[Tooltip("The second Vector3")]
		public SharedVector3 secondVector3;

		// Token: 0x040006BE RID: 1726
		[Tooltip("The variable to store the result")]
		public SharedVector3 storeResult;

		// Token: 0x020001F9 RID: 505
		public enum Operation
		{
			// Token: 0x040006C0 RID: 1728
			Add,
			// Token: 0x040006C1 RID: 1729
			Subtract,
			// Token: 0x040006C2 RID: 1730
			Scale
		}
	}
}
