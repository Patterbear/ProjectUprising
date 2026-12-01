using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C4 RID: 1988
	[Tooltip("Sends an Event when the specified Mouse Button is pressed. Optionally store the button state in a bool variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseButtonDown : FsmStateAction
	{
		// Token: 0x06003597 RID: 13719 RVA: 0x000E5474 File Offset: 0x000E3674
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.sendEvent = null;
			this.storeResult = null;
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x000E548C File Offset: 0x000E368C
		public override void OnUpdate()
		{
			bool mouseButtonDown = Input.GetMouseButtonDown((int)this.button);
			if (mouseButtonDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = mouseButtonDown;
		}

		// Token: 0x0400240C RID: 9228
		[RequiredField]
		public MouseButton button;

		// Token: 0x0400240D RID: 9229
		public FsmEvent sendEvent;

		// Token: 0x0400240E RID: 9230
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
