using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000774 RID: 1908
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	public class GUILayoutConfirmPasswordField : GUILayoutAction
	{
		// Token: 0x0600345D RID: 13405 RVA: 0x000E10D0 File Offset: 0x000DF2D0
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.mask = "*";
			this.changedEvent = null;
			this.confirm = false;
			this.password = null;
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x000E112C File Offset: 0x000DF32C
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.PasswordField(this.text.Value, this.mask.Value[0], this.style.Value, base.LayoutOptions);
			if (GUI.changed)
			{
				base.Fsm.Event(this.changedEvent);
				GUIUtility.ExitGUI();
			}
			else
			{
				GUI.changed = changed;
			}
		}

		// Token: 0x0400229A RID: 8858
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x0400229B RID: 8859
		public FsmInt maxLength;

		// Token: 0x0400229C RID: 8860
		public FsmString style;

		// Token: 0x0400229D RID: 8861
		public FsmEvent changedEvent;

		// Token: 0x0400229E RID: 8862
		public FsmString mask;

		// Token: 0x0400229F RID: 8863
		public FsmBool confirm;

		// Token: 0x040022A0 RID: 8864
		public FsmString password;
	}
}
