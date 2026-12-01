using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000808 RID: 2056
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the next host data from the master server. \nEach time this action is called it gets the next connected host.This lets you quickly loop through all the connected hosts to get information on each one.")]
	public class MasterServerGetNextHostData : FsmStateAction
	{
		// Token: 0x060036BC RID: 14012 RVA: 0x000E8BDC File Offset: 0x000E6DDC
		public override void Reset()
		{
			this.finishedEvent = null;
			this.loopEvent = null;
			this.index = null;
			this.useNat = null;
			this.gameType = null;
			this.gameName = null;
			this.connectedPlayers = null;
			this.playerLimit = null;
			this.ipAddress = null;
			this.port = null;
			this.passwordProtected = null;
			this.comment = null;
			this.guid = null;
		}

		// Token: 0x060036BD RID: 14013 RVA: 0x000E8C44 File Offset: 0x000E6E44
		public override void OnEnter()
		{
			this.DoGetNextHostData();
			base.Finish();
		}

		// Token: 0x060036BE RID: 14014 RVA: 0x000E8C54 File Offset: 0x000E6E54
		private void DoGetNextHostData()
		{
			if (this.nextItemIndex >= MasterServer.PollHostList().Length)
			{
				this.nextItemIndex = 0;
				base.Fsm.Event(this.finishedEvent);
				return;
			}
			HostData hostData = MasterServer.PollHostList()[this.nextItemIndex];
			this.index.Value = this.nextItemIndex;
			this.useNat.Value = hostData.useNat;
			this.gameType.Value = hostData.gameType;
			this.gameName.Value = hostData.gameName;
			this.connectedPlayers.Value = hostData.connectedPlayers;
			this.playerLimit.Value = hostData.playerLimit;
			this.ipAddress.Value = hostData.ip[0];
			this.port.Value = hostData.port;
			this.passwordProtected.Value = hostData.passwordProtected;
			this.comment.Value = hostData.comment;
			this.guid.Value = hostData.guid;
			if (this.nextItemIndex >= MasterServer.PollHostList().Length)
			{
				base.Fsm.Event(this.finishedEvent);
				this.nextItemIndex = 0;
				return;
			}
			this.nextItemIndex++;
			if (this.loopEvent != null)
			{
				base.Fsm.Event(this.loopEvent);
			}
		}

		// Token: 0x04002540 RID: 9536
		[ActionSection("Set up")]
		[Tooltip("Event to send for looping.")]
		public FsmEvent loopEvent;

		// Token: 0x04002541 RID: 9537
		[Tooltip("Event to send when there are no more hosts.")]
		public FsmEvent finishedEvent;

		// Token: 0x04002542 RID: 9538
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		[Tooltip("The index into the MasterServer Host List")]
		public FsmInt index;

		// Token: 0x04002543 RID: 9539
		[UIHint(UIHint.Variable)]
		[Tooltip("Does this server require NAT punchthrough?")]
		public FsmBool useNat;

		// Token: 0x04002544 RID: 9540
		[Tooltip("The type of the game (e.g., 'MyUniqueGameType')")]
		[UIHint(UIHint.Variable)]
		public FsmString gameType;

		// Token: 0x04002545 RID: 9541
		[Tooltip("The name of the game (e.g., 'John Does's Game')")]
		[UIHint(UIHint.Variable)]
		public FsmString gameName;

		// Token: 0x04002546 RID: 9542
		[UIHint(UIHint.Variable)]
		[Tooltip("Currently connected players")]
		public FsmInt connectedPlayers;

		// Token: 0x04002547 RID: 9543
		[Tooltip("Maximum players limit")]
		[UIHint(UIHint.Variable)]
		public FsmInt playerLimit;

		// Token: 0x04002548 RID: 9544
		[UIHint(UIHint.Variable)]
		[Tooltip("Server IP address.")]
		public FsmString ipAddress;

		// Token: 0x04002549 RID: 9545
		[Tooltip("Server port")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x0400254A RID: 9546
		[Tooltip("Does the server require a password?")]
		[UIHint(UIHint.Variable)]
		public FsmBool passwordProtected;

		// Token: 0x0400254B RID: 9547
		[Tooltip("A miscellaneous comment (can hold data)")]
		[UIHint(UIHint.Variable)]
		public FsmString comment;

		// Token: 0x0400254C RID: 9548
		[Tooltip("The GUID of the host, needed when connecting with NAT punchthrough.")]
		[UIHint(UIHint.Variable)]
		public FsmString guid;

		// Token: 0x0400254D RID: 9549
		private int nextItemIndex;

		// Token: 0x0400254E RID: 9550
		private bool noMoreItems;
	}
}
