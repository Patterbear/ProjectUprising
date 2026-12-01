using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200085F RID: 2143
	[ActionCategory(ActionCategory.StateMachine)]
	[Obsolete("This action is obsolete; use Send Event with Event Target instead.")]
	[Tooltip("Sends an Event to another Fsm after an optional delay. Specify an Fsm Name or use the first Fsm on the object.")]
	public class SendEventToFsm : FsmStateAction
	{
		// Token: 0x06003821 RID: 14369 RVA: 0x000ED758 File Offset: 0x000EB958
		public override void Reset()
		{
			this.gameObject = null;
			this.fsmName = null;
			this.sendEvent = null;
			this.delay = null;
			this.requireReceiver = false;
		}

		// Token: 0x06003822 RID: 14370 RVA: 0x000ED780 File Offset: 0x000EB980
		public override void OnEnter()
		{
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				base.Finish();
				return;
			}
			PlayMakerFSM gameObjectFsm = ActionHelpers.GetGameObjectFsm(this.go, this.fsmName.Value);
			if (gameObjectFsm == null)
			{
				if (this.requireReceiver)
				{
					this.LogError("GameObject doesn't have FsmComponent: " + this.go.name + " " + this.fsmName.Value);
				}
				return;
			}
			if ((double)this.delay.Value < 0.001)
			{
				gameObjectFsm.Fsm.Event(this.sendEvent.Value);
				base.Finish();
			}
			else
			{
				this.delayedEvent = gameObjectFsm.Fsm.DelayedEvent(FsmEvent.GetFsmEvent(this.sendEvent.Value), this.delay.Value);
			}
		}

		// Token: 0x06003823 RID: 14371 RVA: 0x000ED880 File Offset: 0x000EBA80
		public override void OnUpdate()
		{
			if (DelayedEvent.WasSent(this.delayedEvent))
			{
				base.Finish();
			}
		}

		// Token: 0x040026B0 RID: 9904
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026B1 RID: 9905
		[UIHint(UIHint.FsmName)]
		[Tooltip("Optional name of Fsm on Game Object")]
		public FsmString fsmName;

		// Token: 0x040026B2 RID: 9906
		[UIHint(UIHint.FsmEvent)]
		[RequiredField]
		public FsmString sendEvent;

		// Token: 0x040026B3 RID: 9907
		[HasFloatSlider(0f, 10f)]
		public FsmFloat delay;

		// Token: 0x040026B4 RID: 9908
		private bool requireReceiver;

		// Token: 0x040026B5 RID: 9909
		private GameObject go;

		// Token: 0x040026B6 RID: 9910
		private DelayedEvent delayedEvent;
	}
}
