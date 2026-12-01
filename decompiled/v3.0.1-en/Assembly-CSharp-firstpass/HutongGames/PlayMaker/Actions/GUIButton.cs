using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000766 RID: 1894
	[Tooltip("GUI button. Sends an Event when pressed. Optionally store the button state in a Bool Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIButton : GUIContentAction
	{
		// Token: 0x06003431 RID: 13361 RVA: 0x000E0328 File Offset: 0x000DE528
		public override void Reset()
		{
			base.Reset();
			this.sendEvent = null;
			this.storeButtonState = null;
			this.style = "Button";
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x000E035C File Offset: 0x000DE55C
		public override void OnGUI()
		{
			base.OnGUI();
			bool value = false;
			if (GUI.Button(this.rect, this.content, this.style.Value))
			{
				base.Fsm.Event(this.sendEvent);
				value = true;
			}
			if (this.storeButtonState != null)
			{
				this.storeButtonState.Value = value;
			}
		}

		// Token: 0x04002259 RID: 8793
		public FsmEvent sendEvent;

		// Token: 0x0400225A RID: 8794
		[UIHint(UIHint.Variable)]
		public FsmBool storeButtonState;
	}
}
