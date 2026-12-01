using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000816 RID: 2070
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the last ping time to the given player in milliseconds. \nIf the player can't be found -1 will be returned. Pings are automatically sent out every couple of seconds.")]
	public class NetworkGetLastPing : FsmStateAction
	{
		// Token: 0x060036F1 RID: 14065 RVA: 0x000E9584 File Offset: 0x000E7784
		public override void Reset()
		{
			this.playerIndex = null;
			this.lastPing = null;
			this.PlayerNotFoundEvent = null;
			this.PlayerFoundEvent = null;
			this.cachePlayerReference = true;
			this.everyFrame = false;
		}

		// Token: 0x060036F2 RID: 14066 RVA: 0x000E95BC File Offset: 0x000E77BC
		public override void OnEnter()
		{
			if (this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			this.GetLastPing();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036F3 RID: 14067 RVA: 0x000E960C File Offset: 0x000E780C
		public override void OnUpdate()
		{
			this.GetLastPing();
		}

		// Token: 0x060036F4 RID: 14068 RVA: 0x000E9614 File Offset: 0x000E7814
		private void GetLastPing()
		{
			if (!this.cachePlayerReference)
			{
				this._player = Network.connections[this.playerIndex.Value];
			}
			int num = Network.GetLastPing(this._player);
			this.lastPing.Value = num;
			if (num == -1 && this.PlayerNotFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerNotFoundEvent);
			}
			if (num != -1 && this.PlayerFoundEvent != null)
			{
				base.Fsm.Event(this.PlayerFoundEvent);
			}
		}

		// Token: 0x04002578 RID: 9592
		[ActionSection("Setup")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Index of the player in the network connections list.")]
		public FsmInt playerIndex;

		// Token: 0x04002579 RID: 9593
		[Tooltip("The player reference is cached, that is if the connections list changes, the player reference remains.")]
		public bool cachePlayerReference = true;

		// Token: 0x0400257A RID: 9594
		public bool everyFrame;

		// Token: 0x0400257B RID: 9595
		[Tooltip("Get the last ping time to the given player in milliseconds.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[ActionSection("Result")]
		public FsmInt lastPing;

		// Token: 0x0400257C RID: 9596
		[Tooltip("Event to send if the player can't be found. Average Ping is set to -1.")]
		public FsmEvent PlayerNotFoundEvent;

		// Token: 0x0400257D RID: 9597
		[Tooltip("Event to send if the player is found (pings back).")]
		public FsmEvent PlayerFoundEvent;

		// Token: 0x0400257E RID: 9598
		private NetworkPlayer _player;
	}
}
