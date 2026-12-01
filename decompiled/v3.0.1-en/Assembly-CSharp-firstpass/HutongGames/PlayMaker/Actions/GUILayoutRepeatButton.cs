using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000783 RID: 1923
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Repeat Button. Sends an Event while pressed. Optionally store the button state in a Bool Variable.")]
	public class GUILayoutRepeatButton : GUILayoutAction
	{
		// Token: 0x06003489 RID: 13449 RVA: 0x000E1938 File Offset: 0x000DFB38
		public override void Reset()
		{
			base.Reset();
			this.sendEvent = null;
			this.storeButtonState = null;
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x000E1990 File Offset: 0x000DFB90
		public override void OnGUI()
		{
			bool flag;
			if (string.IsNullOrEmpty(this.style.Value))
			{
				flag = GUILayout.RepeatButton(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				flag = GUILayout.RepeatButton(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeButtonState.Value = flag;
		}

		// Token: 0x040022BF RID: 8895
		public FsmEvent sendEvent;

		// Token: 0x040022C0 RID: 8896
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;

		// Token: 0x040022C1 RID: 8897
		public FsmTexture image;

		// Token: 0x040022C2 RID: 8898
		public FsmString text;

		// Token: 0x040022C3 RID: 8899
		public FsmString tooltip;

		// Token: 0x040022C4 RID: 8900
		public FsmString style;
	}
}
