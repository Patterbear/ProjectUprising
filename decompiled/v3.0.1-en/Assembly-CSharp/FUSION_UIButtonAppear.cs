using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006EC RID: 1772
[ActionCategory("Fusion Tutorial")]
public class FUSION_UIButtonAppear : FUSION_EventListener<UIButtonAppearEvent>
{
	// Token: 0x060034DB RID: 13531 RVA: 0x0012994C File Offset: 0x00127B4C
	protected override void OnEventReceived()
	{
		if (this.evt.ButtonType == UIButtonAppearEvent.eButtonType.any || this.evt.ButtonType == this.buttonType)
		{
			Debug.Log("UI Button Appear");
			base.Fsm.Event(this.eventToCall);
		}
	}

	// Token: 0x04003CDE RID: 15582
	public UIButtonAppearEvent.eButtonType buttonType;

	// Token: 0x04003CDF RID: 15583
	public FsmEvent eventToCall;
}
