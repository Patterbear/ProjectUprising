using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200071B RID: 1819
	[ActionCategory(ActionCategory.Debug)]
	[Tooltip("Adds a text area to the action list. NOTE: Doesn't do anything, just for notes...")]
	public class Comment : FsmStateAction
	{
		// Token: 0x0600330B RID: 13067 RVA: 0x000DCB94 File Offset: 0x000DAD94
		public override void Reset()
		{
			this.comment = string.Empty;
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000DCBA4 File Offset: 0x000DADA4
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x0400212D RID: 8493
		[UIHint(UIHint.Comment)]
		public string comment;
	}
}
