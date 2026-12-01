using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BB RID: 1979
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Sends an Event when a Key is released.")]
	public class GetKeyUp : FsmStateAction
	{
		// Token: 0x06003576 RID: 13686 RVA: 0x000E4E38 File Offset: 0x000E3038
		public override void Reset()
		{
			this.sendEvent = null;
			this.key = KeyCode.None;
			this.storeResult = null;
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x000E4E50 File Offset: 0x000E3050
		public override void OnUpdate()
		{
			bool keyUp = Input.GetKeyUp(this.key);
			if (keyUp)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = keyUp;
		}

		// Token: 0x040023F0 RID: 9200
		[RequiredField]
		public KeyCode key;

		// Token: 0x040023F1 RID: 9201
		public FsmEvent sendEvent;

		// Token: 0x040023F2 RID: 9202
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
