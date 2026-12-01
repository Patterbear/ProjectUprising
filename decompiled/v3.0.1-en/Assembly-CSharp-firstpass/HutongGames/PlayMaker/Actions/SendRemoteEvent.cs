using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082E RID: 2094
	[Tooltip("Send an Fsm Event on a remote machine. Uses Unity RPC functions.")]
	[ActionCategory(ActionCategory.Network)]
	public class SendRemoteEvent : FsmStateAction
	{
		// Token: 0x06003749 RID: 14153 RVA: 0x000EA690 File Offset: 0x000E8890
		public override void Reset()
		{
			this.gameObject = null;
			this.remoteEvent = null;
			this.mode = RPCMode.All;
			this.stringData = null;
			this.mode = RPCMode.All;
		}

		// Token: 0x0600374A RID: 14154 RVA: 0x000EA6B8 File Offset: 0x000E88B8
		public override void OnEnter()
		{
			this.DoRemoteEvent();
			base.Finish();
		}

		// Token: 0x0600374B RID: 14155 RVA: 0x000EA6C8 File Offset: 0x000E88C8
		private void DoRemoteEvent()
		{
		}

		// Token: 0x040025D1 RID: 9681
		[CheckForComponent(typeof(NetworkView))]
		[Tooltip("The game object that sends the event.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040025D2 RID: 9682
		[RequiredField]
		[Tooltip("The event you want to send.")]
		public FsmEvent remoteEvent;

		// Token: 0x040025D3 RID: 9683
		[Tooltip("Optional string data. Use 'Get Event Info' action to retrieve it.")]
		public FsmString stringData;

		// Token: 0x040025D4 RID: 9684
		[Tooltip("Option for who will receive an RPC.")]
		public RPCMode mode;
	}
}
