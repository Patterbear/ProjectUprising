using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000710 RID: 1808
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Performs boolean operations on 2 Bool Variables.")]
	public class BoolOperator : FsmStateAction
	{
		// Token: 0x060032D3 RID: 13011 RVA: 0x000DBC34 File Offset: 0x000D9E34
		public override void Reset()
		{
			this.bool1 = false;
			this.bool2 = false;
			this.operation = BoolOperator.Operation.AND;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060032D4 RID: 13012 RVA: 0x000DBC64 File Offset: 0x000D9E64
		public override void OnEnter()
		{
			this.DoBoolOperator();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032D5 RID: 13013 RVA: 0x000DBC80 File Offset: 0x000D9E80
		public override void OnUpdate()
		{
			this.DoBoolOperator();
		}

		// Token: 0x060032D6 RID: 13014 RVA: 0x000DBC88 File Offset: 0x000D9E88
		private void DoBoolOperator()
		{
			bool value = this.bool1.Value;
			bool value2 = this.bool2.Value;
			switch (this.operation)
			{
			case BoolOperator.Operation.AND:
				this.storeResult.Value = (value && value2);
				break;
			case BoolOperator.Operation.NAND:
				this.storeResult.Value = (!value || !value2);
				break;
			case BoolOperator.Operation.OR:
				this.storeResult.Value = (value || value2);
				break;
			case BoolOperator.Operation.XOR:
				this.storeResult.Value = (value ^ value2);
				break;
			}
		}

		// Token: 0x040020F3 RID: 8435
		[Tooltip("The first Bool variable.")]
		[RequiredField]
		public FsmBool bool1;

		// Token: 0x040020F4 RID: 8436
		[Tooltip("The second Bool variable.")]
		[RequiredField]
		public FsmBool bool2;

		// Token: 0x040020F5 RID: 8437
		[Tooltip("Boolean Operation.")]
		public BoolOperator.Operation operation;

		// Token: 0x040020F6 RID: 8438
		[RequiredField]
		[Tooltip("Store the result in a Bool Variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040020F7 RID: 8439
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x02000711 RID: 1809
		public enum Operation
		{
			// Token: 0x040020F9 RID: 8441
			AND,
			// Token: 0x040020FA RID: 8442
			NAND,
			// Token: 0x040020FB RID: 8443
			OR,
			// Token: 0x040020FC RID: 8444
			XOR
		}
	}
}
