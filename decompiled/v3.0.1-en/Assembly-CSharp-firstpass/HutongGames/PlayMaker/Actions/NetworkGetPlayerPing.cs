using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000812 RID: 2066
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the last average ping time to the given player in milliseconds. \nIf the player can't be found -1 will be returned. Pings are automatically sent out every couple of seconds.")]
	public class NetworkGetPlayerPing : FsmStateAction
	{
		// Token: 0x060036E1 RID: 14049 RVA: 0x000E92C8 File Offset: 0x000E74C8
		public override void Reset()
		{
			this.playerIndex = null;
			this.averagePing = null;
			this.PlayerNotFoundEvent = null;
			this.PlayerFoundEvent = null;
			this.cachePlayerReference = true;
			this.everyFrame = false;
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x000E9300 File Offset: 0x000E7500
		public override void OnEnter()
		{
			if (this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			this.GetAveragePing();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x000E9350 File Offset: 0x000E7550
		public override void OnUpdate()
		{
			this.GetAveragePing();
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x000E9358 File Offset: 0x000E7558
		private void GetAveragePing()
		{
			if (!this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			int num = Network.GetAveragePing(this._player);
			if (!this.averagePing.IsNone)
			{
				this.averagePing.Value = num;
			}
			if (num == -1 && this.PlayerNotFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerNotFoundEvent);
			}
			if (num != -1 && this.PlayerFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerFoundEvent);
			}
		}

		// Token: 0x04002568 RID: 9576
		[UIHint(UIHint.Variable)]
		[Tooltip("The Index of the player in the network connections list.")]
		[RequiredField]
		[ActionSection("Setup")]
		public FsmInt playerIndex;

		// Token: 0x04002569 RID: 9577
		[Tooltip("The player reference is cached, that is if the connections list changes, the player reference remains.")]
		public bool cachePlayerReference = true;

		// Token: 0x0400256A RID: 9578
		public bool everyFrame;

		// Token: 0x0400256B RID: 9579
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		[RequiredField]
		[Tooltip("Get the last average ping time to the given player in milliseconds.")]
		public FsmInt averagePing;

		// Token: 0x0400256C RID: 9580
		[Tooltip("Event to send if the player can't be found. Average Ping is set to -1.")]
		public FsmEvent PlayerNotFoundEvent;

		// Token: 0x0400256D RID: 9581
		[Tooltip("Event to send if the player is found (pings back).")]
		public FsmEvent PlayerFoundEvent;

		// Token: 0x0400256E RID: 9582
		private NetworkPlayer _player;
	}
}
