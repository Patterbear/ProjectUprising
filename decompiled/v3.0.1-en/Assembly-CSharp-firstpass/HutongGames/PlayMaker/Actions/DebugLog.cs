using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000736 RID: 1846
	[Tooltip("Sends a log message to the PlayMaker Log Window.")]
	[ActionCategory(ActionCategory.Debug)]
	public class DebugLog : FsmStateAction
	{
		// Token: 0x06003374 RID: 13172 RVA: 0x000DDEA0 File Offset: 0x000DC0A0
		public override void Reset()
		{
			this.logLevel = LogLevel.Info;
			this.text = string.Empty;
		}

		// Token: 0x06003375 RID: 13173 RVA: 0x000DDEBC File Offset: 0x000DC0BC
		public override void OnEnter()
		{
			if (!string.IsNullOrEmpty(this.text.Value))
			{
				ActionHelpers.DebugLog(base.Fsm, this.logLevel, this.text.Value);
			}
			base.Finish();
		}

		// Token: 0x0400219C RID: 8604
		[Tooltip("Info, Warning, or Error.")]
		public LogLevel logLevel;

		// Token: 0x0400219D RID: 8605
		[Tooltip("Text to print to the PlayMaker log window.")]
		public FsmString text;
	}
}
