using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000732 RID: 1842
	[Tooltip("Logs the value of a Float Variable in the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugFloat : FsmStateAction
	{
		// Token: 0x06003368 RID: 13160 RVA: 0x000DDCF0 File Offset: 0x000DBEF0
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.floatVariable = null;
		}

		// Token: 0x06003369 RID: 13161 RVA: 0x000DDD00 File Offset: 0x000DBF00
		public override void OnEnter()
		{
			string text = "None";
			if (!this.floatVariable.IsNone)
			{
				text = this.floatVariable.Name + ": " + this.floatVariable.Value;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x04002194 RID: 8596
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002195 RID: 8597
		[Tooltip("Prints the value of a Float variable in the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;
	}
}
