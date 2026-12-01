using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C5 RID: 1989
	[Tooltip("Sends an Event when the specified Mouse Button is released. Optionally store the button state in a bool variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseButtonUp : FsmStateAction
	{
		// Token: 0x0600359A RID: 13722 RVA: 0x000E54D0 File Offset: 0x000E36D0
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.sendEvent = null;
			this.storeResult = null;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x000E54E8 File Offset: 0x000E36E8
		public override void OnUpdate()
		{
			bool mouseButtonUp = Input.GetMouseButtonUp((int)this.button);
			if (mouseButtonUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = mouseButtonUp;
		}

		// Token: 0x0400240F RID: 9231
		[RequiredField]
		public MouseButton button;

		// Token: 0x04002410 RID: 9232
		public FsmEvent sendEvent;

		// Token: 0x04002411 RID: 9233
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
