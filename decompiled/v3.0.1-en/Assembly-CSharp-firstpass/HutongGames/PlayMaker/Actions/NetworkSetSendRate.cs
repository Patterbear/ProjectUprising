using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082B RID: 2091
	[Tooltip("Set the send rate for all networkViews. Default is 15")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetSendRate : FsmStateAction
	{
		// Token: 0x0600373C RID: 14140 RVA: 0x000EA4EC File Offset: 0x000E86EC
		public override void Reset()
		{
			this.sendRate = 15f;
		}

		// Token: 0x0600373D RID: 14141 RVA: 0x000EA500 File Offset: 0x000E8700
		public override void OnEnter()
		{
			this.DoSetSendRate();
			base.Finish();
		}

		// Token: 0x0600373E RID: 14142 RVA: 0x000EA510 File Offset: 0x000E8710
		private void DoSetSendRate()
		{
			Network.sendRate = this.sendRate.Value;
		}

		// Token: 0x040025CA RID: 9674
		[RequiredField]
		[Tooltip("The send rate for all networkViews")]
		public FsmFloat sendRate;
	}
}
