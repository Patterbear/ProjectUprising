using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077E RID: 1918
	[Tooltip("A Horizontal Slider linked to a Float Variable.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutHorizontalSlider : GUILayoutAction
	{
		// Token: 0x0600347A RID: 13434 RVA: 0x000E14D8 File Offset: 0x000DF6D8
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.leftValue = 0f;
			this.rightValue = 100f;
			this.changedEvent = null;
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000E151C File Offset: 0x000DF71C
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			if (this.floatVariable != null)
			{
				this.floatVariable.Value = GUILayout.HorizontalSlider(this.floatVariable.Value, this.leftValue.Value, this.rightValue.Value, base.LayoutOptions);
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

		// Token: 0x040022AC RID: 8876
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040022AD RID: 8877
		[RequiredField]
		public FsmFloat leftValue;

		// Token: 0x040022AE RID: 8878
		[RequiredField]
		public FsmFloat rightValue;

		// Token: 0x040022AF RID: 8879
		public FsmEvent changedEvent;
	}
}
