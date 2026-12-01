using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000806 RID: 2054
	[Tooltip("Get the number of hosts on the master server.\n\nUse MasterServer Get Host Data to get host data at a specific index.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerGetHostCount : FsmStateAction
	{
		// Token: 0x060036B6 RID: 14006 RVA: 0x000E8A38 File Offset: 0x000E6C38
		public override void OnEnter()
		{
			this.count.Value = MasterServer.PollHostList().Length;
			base.Finish();
		}

		// Token: 0x04002534 RID: 9524
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The number of hosts on the MasterServer.")]
		public FsmInt count;
	}
}
