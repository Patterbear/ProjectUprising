using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000761 RID: 1889
	[ActionCategory(ActionCategory.StateMachine)]
	[Tooltip("Sets how subsequent events sent in this state are handled.")]
	public class FsmEventOptions : FsmStateAction
	{
		// Token: 0x0600341F RID: 13343 RVA: 0x000DFE90 File Offset: 0x000DE090
		public override void Reset()
		{
			this.sendToFsmComponent = null;
			this.sendToGameObject = null;
			this.fsmName = string.Empty;
			this.sendToChildren = false;
			this.broadcastToAll = false;
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000DFED4 File Offset: 0x000DE0D4
		public override void OnUpdate()
		{
		}

		// Token: 0x0400223D RID: 8765
		public PlayMakerFSM sendToFsmComponent;

		// Token: 0x0400223E RID: 8766
		public FsmGameObject sendToGameObject;

		// Token: 0x0400223F RID: 8767
		public FsmString fsmName;

		// Token: 0x04002240 RID: 8768
		public FsmBool sendToChildren;

		// Token: 0x04002241 RID: 8769
		public FsmBool broadcastToAll;
	}
}
