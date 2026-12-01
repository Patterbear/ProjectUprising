using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200079A RID: 1946
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when a Button is released.")]
	public class GetButtonUp : FsmStateAction
	{
		// Token: 0x060034E1 RID: 13537 RVA: 0x000E2D7C File Offset: 0x000E0F7C
		public override void Reset()
		{
			this.buttonName = "Fire1";
			this.sendEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060034E2 RID: 13538 RVA: 0x000E2D9C File Offset: 0x000E0F9C
		public override void OnUpdate()
		{
			bool buttonUp = Input.GetButtonUp(this.buttonName.Value);
			if (buttonUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = buttonUp;
		}

		// Token: 0x04002327 RID: 8999
		[RequiredField]
		[Tooltip("The name of the button. Set in the Unity Input Manager.")]
		public FsmString buttonName;

		// Token: 0x04002328 RID: 9000
		[Tooltip("Event to send if the button is released.")]
		public FsmEvent sendEvent;

		// Token: 0x04002329 RID: 9001
		[Tooltip("Set to True if the button is released.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
