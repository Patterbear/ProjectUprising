using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072F RID: 1839
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Logs the value of a Bool Variable in the PlayMaker Log Window.")]
	public class DebugBool : FsmStateAction
	{
		// Token: 0x06003362 RID: 13154 RVA: 0x000DDB3C File Offset: 0x000DBD3C
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.boolVariable = null;
		}

		// Token: 0x06003363 RID: 13155 RVA: 0x000DDB4C File Offset: 0x000DBD4C
		public override void OnEnter()
		{
			string text = "None";
			if (!this.boolVariable.IsNone)
			{
				text = this.boolVariable.Name + ": " + this.boolVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x04002188 RID: 8584
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002189 RID: 8585
		[Tooltip("Prints the value of a Bool variable in the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		public FsmBool boolVariable;
	}
}
