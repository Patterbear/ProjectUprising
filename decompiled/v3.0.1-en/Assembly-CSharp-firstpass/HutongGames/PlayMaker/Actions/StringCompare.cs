using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C6 RID: 2246
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Compares 2 Strings and sends Events based on the result.")]
	public class StringCompare : FsmStateAction
	{
		// Token: 0x060039E4 RID: 14820 RVA: 0x000F36B0 File Offset: 0x000F18B0
		public override void Reset()
		{
			this.stringVariable = null;
			this.compareTo = string.Empty;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x000F36E8 File Offset: 0x000F18E8
		public override void OnEnter()
		{
			this.DoStringCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x000F3704 File Offset: 0x000F1904
		public override void OnUpdate()
		{
			this.DoStringCompare();
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x000F370C File Offset: 0x000F190C
		private void DoStringCompare()
		{
			if (this.stringVariable == null || this.compareTo == null)
			{
				return;
			}
			bool flag = this.stringVariable.Value == this.compareTo.Value;
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			if (flag && this.equalEvent != null)
			{
				base.Fsm.Event(this.equalEvent);
				return;
			}
			if (!flag && this.notEqualEvent != null)
			{
				base.Fsm.Event(this.notEqualEvent);
			}
		}

		// Token: 0x0400285D RID: 10333
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString stringVariable;

		// Token: 0x0400285E RID: 10334
		public FsmString compareTo;

		// Token: 0x0400285F RID: 10335
		public FsmEvent equalEvent;

		// Token: 0x04002860 RID: 10336
		public FsmEvent notEqualEvent;

		// Token: 0x04002861 RID: 10337
		[Tooltip("Store the true/false result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002862 RID: 10338
		[Tooltip("Repeat every frame. Useful if any of the strings are changing over time.")]
		public bool everyFrame;
	}
}
