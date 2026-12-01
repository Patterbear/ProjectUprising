using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A7 RID: 2215
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Controls the appearance of Mouse Cursor.")]
	public class SetMouseCursor : FsmStateAction
	{
		// Token: 0x06003959 RID: 14681 RVA: 0x000F1320 File Offset: 0x000EF520
		public override void Reset()
		{
			this.cursorTexture = null;
			this.hideCursor = false;
			this.lockCursor = false;
		}

		// Token: 0x0600395A RID: 14682 RVA: 0x000F1344 File Offset: 0x000EF544
		public override void OnEnter()
		{
			PlayMakerGUI.LockCursor = this.lockCursor.Value;
			PlayMakerGUI.HideCursor = this.hideCursor.Value;
			PlayMakerGUI.MouseCursor = this.cursorTexture.Value;
			base.Finish();
		}

		// Token: 0x040027CA RID: 10186
		public FsmTexture cursorTexture;

		// Token: 0x040027CB RID: 10187
		public FsmBool hideCursor;

		// Token: 0x040027CC RID: 10188
		public FsmBool lockCursor;
	}
}
