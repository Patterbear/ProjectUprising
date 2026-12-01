using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070E RID: 1806
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Flips the value of a Bool Variable.")]
	public class BoolFlip : FsmStateAction
	{
		// Token: 0x060032CB RID: 13003 RVA: 0x000DBB3C File Offset: 0x000D9D3C
		public override void Reset()
		{
			this.boolVariable = null;
		}

		// Token: 0x060032CC RID: 13004 RVA: 0x000DBB48 File Offset: 0x000D9D48
		public override void OnEnter()
		{
			this.boolVariable.Value = !this.boolVariable.Value;
			base.Finish();
		}

		// Token: 0x040020EE RID: 8430
		[Tooltip("Bool variable to flip.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmBool boolVariable;
	}
}
