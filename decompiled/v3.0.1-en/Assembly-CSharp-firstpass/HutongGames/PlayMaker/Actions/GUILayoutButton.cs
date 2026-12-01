using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000773 RID: 1907
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Button. Sends an Event when pressed. Optionally stores the button state in a Bool Variable.")]
	public class GUILayoutButton : GUILayoutAction
	{
		// Token: 0x0600345A RID: 13402 RVA: 0x000E0FA4 File Offset: 0x000DF1A4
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

		// Token: 0x0600345B RID: 13403 RVA: 0x000E0FFC File Offset: 0x000DF1FC
		public override void OnGUI()
		{
			bool flag;
			if (string.IsNullOrEmpty(this.style.Value))
			{
				flag = GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				flag = GUILayout.Button(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			if (this.storeButtonState != null)
			{
				this.storeButtonState.Value = flag;
			}
		}

		// Token: 0x04002294 RID: 8852
		public FsmEvent sendEvent;

		// Token: 0x04002295 RID: 8853
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;

		// Token: 0x04002296 RID: 8854
		public FsmTexture image;

		// Token: 0x04002297 RID: 8855
		public FsmString text;

		// Token: 0x04002298 RID: 8856
		public FsmString tooltip;

		// Token: 0x04002299 RID: 8857
		public FsmString style;
	}
}
