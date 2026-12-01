using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000789 RID: 1929
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("A Vertical Slider linked to a Float Variable.")]
	public class GUILayoutVerticalSlider : GUILayoutAction
	{
		// Token: 0x0600349E RID: 13470 RVA: 0x000E1FC0 File Offset: 0x000E01C0
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.topValue = 100f;
			this.bottomValue = 0f;
			this.changedEvent = null;
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000E2004 File Offset: 0x000E0204
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUILayout.VerticalSlider(this.floatVariable.Value, this.topValue.Value, this.bottomValue.Value, base.LayoutOptions);
			}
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

		// Token: 0x040022DA RID: 8922
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x040022DB RID: 8923
		[RequiredField]
		public FsmFloat topValue;

		// Token: 0x040022DC RID: 8924
		[RequiredField]
		public FsmFloat bottomValue;

		// Token: 0x040022DD RID: 8925
		public FsmEvent changedEvent;
	}
}
