using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000814 RID: 2068
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Get the number of connected players.\n\nOn a client this returns 1 (the server).")]
	public class NetworkGetConnectionsCount : FsmStateAction
	{
		// Token: 0x060036EA RID: 14058 RVA: 0x000E94FC File Offset: 0x000E76FC
		public override void Reset()
		{
			this.connectionsCount = null;
			this.everyFrame = true;
		}

		// Token: 0x060036EB RID: 14059 RVA: 0x000E950C File Offset: 0x000E770C
		public override void OnEnter()
		{
			this.connectionsCount.Value = Network.connections.Length;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060036EC RID: 14060 RVA: 0x000E9534 File Offset: 0x000E7734
		public override void OnUpdate()
		{
			this.connectionsCount.Value = Network.connections.Length;
		}

		// Token: 0x04002575 RID: 9589
		[UIHint(UIHint.Variable)]
		[Tooltip("Number of connected players.")]
		public FsmInt connectionsCount;

		// Token: 0x04002576 RID: 9590
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
