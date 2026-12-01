using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000787 RID: 1927
	[Tooltip("Makes an on/off Toggle Button and stores the button state in a Bool Variable.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutToggle : GUILayoutAction
	{
		// Token: 0x06003495 RID: 13461 RVA: 0x000E1BF0 File Offset: 0x000DFDF0
		public override void Reset()
		{
			base.Reset();
			this.storeButtonState = null;
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = "Toggle";
			this.changedEvent = null;
		}

		// Token: 0x06003496 RID: 13462 RVA: 0x000E1C48 File Offset: 0x000DFE48
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.storeButtonState.Value = GUILayout.Toggle(this.storeButtonState.Value, new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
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

		// Token: 0x040022CC RID: 8908
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool storeButtonState;

		// Token: 0x040022CD RID: 8909
		public FsmTexture image;

		// Token: 0x040022CE RID: 8910
		public FsmString text;

		// Token: 0x040022CF RID: 8911
		public FsmString tooltip;

		// Token: 0x040022D0 RID: 8912
		public FsmString style;

		// Token: 0x040022D1 RID: 8913
		public FsmEvent changedEvent;
	}
}
