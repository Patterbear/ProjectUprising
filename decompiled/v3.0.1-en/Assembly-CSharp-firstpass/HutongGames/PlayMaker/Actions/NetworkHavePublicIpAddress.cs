using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000820 RID: 2080
	[Tooltip("Check if this machine has a public IP address.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkHavePublicIpAddress : FsmStateAction
	{
		// Token: 0x06003716 RID: 14102 RVA: 0x000E9E50 File Offset: 0x000E8050
		public override void Reset()
		{
			this.havePublicIpAddress = null;
			this.publicIpAddressFoundEvent = null;
			this.publicIpAddressNotFoundEvent = null;
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x000E9E68 File Offset: 0x000E8068
		public override void OnEnter()
		{
			bool flag = Network.HavePublicAddress();
			this.havePublicIpAddress.Value = flag;
			if (flag && this.publicIpAddressFoundEvent != null)
			{
				base.Fsm.Event(this.publicIpAddressFoundEvent);
			}
			else if (!flag && this.publicIpAddressNotFoundEvent != null)
			{
				base.Fsm.Event(this.publicIpAddressNotFoundEvent);
			}
			base.Finish();
		}

		// Token: 0x040025A9 RID: 9641
		[Tooltip("True if this machine has a public IP address")]
		[UIHint(UIHint.Variable)]
		public FsmBool havePublicIpAddress;

		// Token: 0x040025AA RID: 9642
		[Tooltip("Event to send if this machine has a public IP address")]
		public FsmEvent publicIpAddressFoundEvent;

		// Token: 0x040025AB RID: 9643
		[Tooltip("Event to send if this machine has no public IP address")]
		public FsmEvent publicIpAddressNotFoundEvent;
	}
}
