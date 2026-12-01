using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BA RID: 1978
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when a Key is pressed.")]
	public class GetKeyDown : FsmStateAction
	{
		// Token: 0x06003573 RID: 13683 RVA: 0x000E4DDC File Offset: 0x000E2FDC
		public override void Reset()
		{
			this.sendEvent = null;
			this.key = KeyCode.None;
			this.storeResult = null;
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x000E4DF4 File Offset: 0x000E2FF4
		public override void OnUpdate()
		{
			bool keyDown = Input.GetKeyDown(this.key);
			if (keyDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = keyDown;
		}

		// Token: 0x040023ED RID: 9197
		[RequiredField]
		public KeyCode key;

		// Token: 0x040023EE RID: 9198
		public FsmEvent sendEvent;

		// Token: 0x040023EF RID: 9199
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
