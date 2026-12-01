using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075E RID: 1886
	[Tooltip("Replaces each format item in a specified string with the text equivalent of variable's value. Stores the result in a string variable.")]
	[ActionCategory(ActionCategory.String)]
	public class FormatString : FsmStateAction
	{
		// Token: 0x06003414 RID: 13332 RVA: 0x000DFC6C File Offset: 0x000DDE6C
		public override void Reset()
		{
			this.format = null;
			this.variables = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x000DFC8C File Offset: 0x000DDE8C
		public override void OnEnter()
		{
			this.objectArray = new object[this.variables.Length];
			this.DoFormatString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x000DFCC4 File Offset: 0x000DDEC4
		public override void OnUpdate()
		{
			this.DoFormatString();
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x000DFCCC File Offset: 0x000DDECC
		private void DoFormatString()
		{
			for (int i = 0; i < this.variables.Length; i++)
			{
				this.objectArray[i] = this.variables[i];
			}
			try
			{
				this.storeResult.Value = string.Format(this.format.Value, this.objectArray);
			}
			catch (FormatException ex)
			{
				this.LogError(ex.Message);
				base.Finish();
			}
		}

		// Token: 0x04002232 RID: 8754
		[RequiredField]
		[Tooltip("E.g. Hello {0} and {1}\nWith 2 variables that replace {0} and {1}\nSee C# string.Format docs.")]
		public FsmString format;

		// Token: 0x04002233 RID: 8755
		[Tooltip("Variables to use for each formatting item.")]
		public FsmVar[] variables;

		// Token: 0x04002234 RID: 8756
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the formatted result in a string variable.")]
		public FsmString storeResult;

		// Token: 0x04002235 RID: 8757
		public bool everyFrame;

		// Token: 0x04002236 RID: 8758
		private object[] objectArray;
	}
}
