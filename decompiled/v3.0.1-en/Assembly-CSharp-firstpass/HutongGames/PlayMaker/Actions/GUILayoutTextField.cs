using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000785 RID: 1925
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Text Field. Optionally send an event if the text has been edited.")]
	public class GUILayoutTextField : GUILayoutAction
	{
		// Token: 0x0600348F RID: 13455 RVA: 0x000E1A88 File Offset: 0x000DFC88
		public override void Reset()
		{
			base.Reset();
			this.text = null;
			this.maxLength = 25;
			this.style = "TextField";
			this.changedEvent = null;
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000E1ABC File Offset: 0x000DFCBC
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.text.Value = GUILayout.TextField(this.text.Value, this.maxLength.Value, this.style.Value, base.LayoutOptions);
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

		// Token: 0x040022C6 RID: 8902
		[UIHint(UIHint.Variable)]
		public FsmString text;

		// Token: 0x040022C7 RID: 8903
		public FsmInt maxLength;

		// Token: 0x040022C8 RID: 8904
		public FsmString style;

		// Token: 0x040022C9 RID: 8905
		public FsmEvent changedEvent;
	}
}
