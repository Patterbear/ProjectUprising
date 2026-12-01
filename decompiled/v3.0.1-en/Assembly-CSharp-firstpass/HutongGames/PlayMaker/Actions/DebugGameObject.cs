using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000734 RID: 1844
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Logs the value of a Game Object Variable in the PlayMaker Log Window.")]
	public class DebugGameObject : FsmStateAction
	{
		// Token: 0x0600336E RID: 13166 RVA: 0x000DDDB4 File Offset: 0x000DBFB4
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.gameObject = null;
		}

		// Token: 0x0600336F RID: 13167 RVA: 0x000DDDC4 File Offset: 0x000DBFC4
		public override void OnEnter()
		{
			string text = "None";
			if (!this.gameObject.IsNone)
			{
				text = this.gameObject.Name + ": " + this.gameObject;
			}
			ActionHelpers.DebugLog(base.Fsm, this.logLevel, text);
			base.Finish();
		}

		// Token: 0x04002198 RID: 8600
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x04002199 RID: 8601
		[Tooltip("Prints the value of a GameObject variable in the PlayMaker log window.")]
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObject;
	}
}
