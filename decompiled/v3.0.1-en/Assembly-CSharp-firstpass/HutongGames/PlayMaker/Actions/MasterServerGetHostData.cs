using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000807 RID: 2055
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get host data from the master server.")]
	public class MasterServerGetHostData : FsmStateAction
	{
		// Token: 0x060036B8 RID: 14008 RVA: 0x000E8A5C File Offset: 0x000E6C5C
		public override void Reset()
		{
			this.hostIndex = null;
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

		// Token: 0x060036B9 RID: 14009 RVA: 0x000E8AB8 File Offset: 0x000E6CB8
		public override void OnEnter()
		{
			this.GetHostData();
			base.Finish();
		}

		// Token: 0x060036BA RID: 14010 RVA: 0x000E8AC8 File Offset: 0x000E6CC8
		private void GetHostData()
		{
			int num = MasterServer.PollHostList().Length;
			int value = this.hostIndex.Value;
			if (value < 0 || value >= num)
			{
				this.LogError("MasterServer Host index out of range!");
				return;
			}
			HostData hostData = MasterServer.PollHostList()[value];
			if (hostData == null)
			{
				this.LogError("MasterServer HostData could not found at index " + value);
				return;
			}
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
		}

		// Token: 0x04002535 RID: 9525
		[RequiredField]
		[Tooltip("The index into the MasterServer Host List")]
		public FsmInt hostIndex;

		// Token: 0x04002536 RID: 9526
		[UIHint(UIHint.Variable)]
		[Tooltip("Does this server require NAT punchthrough?")]
		public FsmBool useNat;

		// Token: 0x04002537 RID: 9527
		[Tooltip("The type of the game (e.g., 'MyUniqueGameType')")]
		[UIHint(UIHint.Variable)]
		public FsmString gameType;

		// Token: 0x04002538 RID: 9528
		[UIHint(UIHint.Variable)]
		[Tooltip("The name of the game (e.g., 'John Does's Game')")]
		public FsmString gameName;

		// Token: 0x04002539 RID: 9529
		[Tooltip("Currently connected players")]
		[UIHint(UIHint.Variable)]
		public FsmInt connectedPlayers;

		// Token: 0x0400253A RID: 9530
		[Tooltip("Maximum players limit")]
		[UIHint(UIHint.Variable)]
		public FsmInt playerLimit;

		// Token: 0x0400253B RID: 9531
		[Tooltip("Server IP address.")]
		[UIHint(UIHint.Variable)]
		public FsmString ipAddress;

		// Token: 0x0400253C RID: 9532
		[Tooltip("Server port")]
		[UIHint(UIHint.Variable)]
		public FsmInt port;

		// Token: 0x0400253D RID: 9533
		[Tooltip("Does the server require a password?")]
		[UIHint(UIHint.Variable)]
		public FsmBool passwordProtected;

		// Token: 0x0400253E RID: 9534
		[Tooltip("A miscellaneous comment (can hold data)")]
		[UIHint(UIHint.Variable)]
		public FsmString comment;

		// Token: 0x0400253F RID: 9535
		[Tooltip("The GUID of the host, needed when connecting with NAT punchthrough.")]
		[UIHint(UIHint.Variable)]
		public FsmString guid;
	}
}
