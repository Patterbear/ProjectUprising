using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F2 RID: 2034
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Performs math operation on 2 Integers: Add, Subtract, Multiply, Divide, Min, Max.")]
	public class IntOperator : FsmStateAction
	{
		// Token: 0x0600365D RID: 13917 RVA: 0x000E7400 File Offset: 0x000E5600
		public override void Reset()
		{
			this.integer1 = null;
			this.integer2 = null;
			this.operation = IntOperator.Operation.Add;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x000E7428 File Offset: 0x000E5628
		public override void OnEnter()
		{
			this.DoIntOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000E7444 File Offset: 0x000E5644
		public override void OnUpdate()
		{
			this.DoIntOperator();
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000E744C File Offset: 0x000E564C
		private void DoIntOperator()
		{
			int value = this.integer1.Value;
			int value2 = this.integer2.Value;
			switch (this.operation)
			{
			case IntOperator.Operation.Add:
				this.storeResult.Value = value + value2;
				break;
			case IntOperator.Operation.Subtract:
				this.storeResult.Value = value - value2;
				break;
			case IntOperator.Operation.Multiply:
				this.storeResult.Value = value * value2;
				break;
			case IntOperator.Operation.Divide:
				this.storeResult.Value = value / value2;
				break;
			case IntOperator.Operation.Min:
				this.storeResult.Value = Mathf.Min(value, value2);
				break;
			case IntOperator.Operation.Max:
				this.storeResult.Value = Mathf.Max(value, value2);
				break;
			}
		}

		// Token: 0x040024B9 RID: 9401
		[RequiredField]
		public FsmInt integer1;

		// Token: 0x040024BA RID: 9402
		[RequiredField]
		public FsmInt integer2;

		// Token: 0x040024BB RID: 9403
		public IntOperator.Operation operation;

		// Token: 0x040024BC RID: 9404
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmInt storeResult;

		// Token: 0x040024BD RID: 9405
		public bool everyFrame;

		// Token: 0x020007F3 RID: 2035
		public enum Operation
		{
			// Token: 0x040024BF RID: 9407
			Add,
			// Token: 0x040024C0 RID: 9408
			Subtract,
			// Token: 0x040024C1 RID: 9409
			Multiply,
			// Token: 0x040024C2 RID: 9410
			Divide,
			// Token: 0x040024C3 RID: 9411
			Min,
			// Token: 0x040024C4 RID: 9412
			Max
		}
	}
}
