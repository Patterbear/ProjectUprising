using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081E RID: 2078
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Store the current send rate for all NetworkViews")]
	public class NetworkGetSendRate : FsmStateAction
	{
		// Token: 0x0600370F RID: 14095 RVA: 0x000E9DE8 File Offset: 0x000E7FE8
		public override void Reset()
		{
			this.sendRate = null;
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000E9DF4 File Offset: 0x000E7FF4
		public override void OnEnter()
		{
			this.DoGetSendRate();
			base.Finish();
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000E9E04 File Offset: 0x000E8004
		private void DoGetSendRate()
		{
			this.sendRate.Value = Network.sendRate;
		}

		// Token: 0x040025A7 RID: 9639
		[Tooltip("Store the current send rate for NetworkViews")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat sendRate;
	}
}
