using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000782 RID: 1922
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutPasswordField : GUILayoutAction
	{
		// Token: 0x06003486 RID: 13446 RVA: 0x000E1868 File Offset: 0x000DFA68
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.mask = "*";
			this.changedEvent = null;
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x000E18A8 File Offset: 0x000DFAA8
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

		// Token: 0x040022BA RID: 8890
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x040022BB RID: 8891
		public FsmInt maxLength;

		// Token: 0x040022BC RID: 8892
		public FsmString style;

		// Token: 0x040022BD RID: 8893
		public FsmEvent changedEvent;

		// Token: 0x040022BE RID: 8894
		public FsmString mask;
	}
}
