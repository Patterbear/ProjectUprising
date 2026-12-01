using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000775 RID: 1909
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Password Field. Optionally send an event if the text has been edited.")]
	public class GUILayoutEmailField : GUILayoutAction
	{
		// Token: 0x06003460 RID: 13408 RVA: 0x000E11BC File Offset: 0x000DF3BC
		public override void Reset()
		{
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.valid = true;
			this.changedEvent = null;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000E11F8 File Offset: 0x000DF3F8
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.TextField(this.text.Value, this.style.Value, base.LayoutOptions);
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

		// Token: 0x040022A1 RID: 8865
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x040022A2 RID: 8866
		public FsmInt maxLength;

		// Token: 0x040022A3 RID: 8867
		public FsmString style;

		// Token: 0x040022A4 RID: 8868
		public FsmEvent changedEvent;

		// Token: 0x040022A5 RID: 8869
		public FsmBool valid;
	}
}
