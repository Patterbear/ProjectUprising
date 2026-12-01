using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000701 RID: 1793
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when the user hits any Key or Mouse Button.")]
	public class AnyKey : FsmStateAction
	{
		// Token: 0x0600329A RID: 12954 RVA: 0x000DB09C File Offset: 0x000D929C
		public override void Reset()
		{
			this.sendEvent = null;
		}

		// Token: 0x0600329B RID: 12955 RVA: 0x000DB0A8 File Offset: 0x000D92A8
		public override void OnUpdate()
		{
			if (Input.anyKeyDown)
			{
				base.Fsm.Event(this.sendEvent);
			}
		}

		// Token: 0x040020C0 RID: 8384
		[Tooltip("Event to send when any Key or Mouse Button is pressed.")]
		[RequiredField]
		public FsmEvent sendEvent;
	}
}
