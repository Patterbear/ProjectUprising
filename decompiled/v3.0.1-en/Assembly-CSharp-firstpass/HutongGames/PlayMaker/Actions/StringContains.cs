using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008C7 RID: 2247
	[Tooltip("Tests if a String contains another String.")]
	[ActionCategory(ActionCategory.Logic)]
	public class StringContains : FsmStateAction
	{
		// Token: 0x060039E9 RID: 14825 RVA: 0x000F37B0 File Offset: 0x000F19B0
		public override void Reset()
		{
			this.stringVariable = null;
			this.containsString = string.Empty;
			this.trueEvent = null;
			this.falseEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x000F37E8 File Offset: 0x000F19E8
		public override void OnEnter()
		{
			this.DoStringContains();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x000F3804 File Offset: 0x000F1A04
		public override void OnUpdate()
		{
			this.DoStringContains();
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x000F380C File Offset: 0x000F1A0C
		private void DoStringContains()
		{
			if (this.stringVariable.IsNone || this.containsString.IsNone)
			{
				return;
			}
			bool flag = this.stringVariable.Value.Contains(this.containsString.Value);
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			if (flag && this.trueEvent != null)
			{
				base.Fsm.Event(this.trueEvent);
				return;
			}
			if (!flag && this.falseEvent != null)
			{
				base.Fsm.Event(this.falseEvent);
			}
		}

		// Token: 0x04002863 RID: 10339
		[Tooltip("The String variable to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString stringVariable;

		// Token: 0x04002864 RID: 10340
		[Tooltip("Test if the String variable contains this string.")]
		[RequiredField]
		public FsmString containsString;

		// Token: 0x04002865 RID: 10341
		[Tooltip("Event to send if true.")]
		public FsmEvent trueEvent;

		// Token: 0x04002866 RID: 10342
		[Tooltip("Event to send if false.")]
		public FsmEvent falseEvent;

		// Token: 0x04002867 RID: 10343
		[Tooltip("Store the true/false result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002868 RID: 10344
		[Tooltip("Repeat every frame. Useful if any of the strings are changing over time.")]
		public bool everyFrame;
	}
}
