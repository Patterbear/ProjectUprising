using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200081A RID: 2074
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the minimum number of ViewID numbers in the ViewID pool given to clients by the server. The default value is 100.\n\nThe ViewID pools are given to each player as he connects and are refreshed with new numbers if the player runs out. The server and clients should be in sync regarding this value.\n\nSetting this higher only on the server has the effect that he sends more view ID numbers to clients, than they really want.\n\nSetting this higher only on clients means they request more view IDs more often, for example twice in a row, as the pools received from the server don't contain enough numbers. ")]
	public class NetworkGetMinimumAllocatableViewIDs : FsmStateAction
	{
		// Token: 0x06003700 RID: 14080 RVA: 0x000E986C File Offset: 0x000E7A6C
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x06003701 RID: 14081 RVA: 0x000E9878 File Offset: 0x000E7A78
		public override void OnEnter()
		{
			this.result.Value = Network.minimumAllocatableViewIDs;
			base.Finish();
		}

		// Token: 0x0400258A RID: 9610
		[Tooltip("Get the minimum number of ViewID numbers in the ViewID pool given to clients by the server. The default value is 100.")]
		[UIHint(UIHint.Variable)]
		public FsmInt result;
	}
}
