using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008CC RID: 2252
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Sends events based on Touch Phases. Optionally filter by a fingerID.")]
	public class TouchEvent : FsmStateAction
	{
		// Token: 0x06003A00 RID: 14848 RVA: 0x000F3D50 File Offset: 0x000F1F50
		public override void Reset()
		{
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.storeFingerId = null;
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x000F3D78 File Offset: 0x000F1F78
		public override void OnUpdate()
		{
			if (Input.touchCount > 0)
			{
				foreach (Touch touch in Input.touches)
				{
					if ((this.fingerId.IsNone || touch.fingerId == this.fingerId.Value) && touch.phase == this.touchPhase)
					{
						this.storeFingerId.Value = touch.fingerId;
						base.Fsm.Event(this.sendEvent);
					}
				}
			}
		}

		// Token: 0x0400287E RID: 10366
		public FsmInt fingerId;

		// Token: 0x0400287F RID: 10367
		public TouchPhase touchPhase;

		// Token: 0x04002880 RID: 10368
		public FsmEvent sendEvent;

		// Token: 0x04002881 RID: 10369
		[UIHint(UIHint.Variable)]
		public FsmInt storeFingerId;
	}
}
