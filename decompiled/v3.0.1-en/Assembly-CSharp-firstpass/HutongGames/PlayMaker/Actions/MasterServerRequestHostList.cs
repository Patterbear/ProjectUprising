using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200080B RID: 2059
	[Tooltip("Request a host list from the master server.\n\nUse MasterServer Get Host Data to get info on each host in the host list.")]
	[ActionCategory(ActionCategory.Network)]
	public class MasterServerRequestHostList : FsmStateAction
	{
		// Token: 0x060036C8 RID: 14024 RVA: 0x000E8EFC File Offset: 0x000E70FC
		public override void Reset()
		{
			this.gameTypeName = null;
			this.HostListArrivedEvent = null;
		}

		// Token: 0x060036C9 RID: 14025 RVA: 0x000E8F0C File Offset: 0x000E710C
		public override void OnEnter()
		{
			this.DoMasterServerRequestHost();
		}

		// Token: 0x060036CA RID: 14026 RVA: 0x000E8F14 File Offset: 0x000E7114
		public override void OnUpdate()
		{
			this.WatchServerRequestHost();
		}

		// Token: 0x060036CB RID: 14027 RVA: 0x000E8F1C File Offset: 0x000E711C
		private void DoMasterServerRequestHost()
		{
			MasterServer.ClearHostList();
			MasterServer.RequestHostList(this.gameTypeName.Value);
		}

		// Token: 0x060036CC RID: 14028 RVA: 0x000E8F34 File Offset: 0x000E7134
		private void WatchServerRequestHost()
		{
			if (MasterServer.PollHostList().Length != 0)
			{
				base.Fsm.Event(this.HostListArrivedEvent);
				base.Finish();
			}
		}

		// Token: 0x04002558 RID: 9560
		[Tooltip("The unique game type name.")]
		[RequiredField]
		public FsmString gameTypeName;

		// Token: 0x04002559 RID: 9561
		[Tooltip("Event sent when the host list has arrived. NOTE: The action will not Finish until the host list arrives.")]
		public FsmEvent HostListArrivedEvent;
	}
}
