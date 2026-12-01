using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000713 RID: 1811
	[Obsolete("This action is obsolete; use Send Event with Event Target instead.")]
	[Tooltip("Sends an Event to all FSMs in the scene or to all FSMs on a Game Object.\nNOTE: This action won't work on the very first frame of the game...")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class BroadcastEvent : FsmStateAction
	{
		// Token: 0x060032DC RID: 13020 RVA: 0x000DBDEC File Offset: 0x000D9FEC
		public override void Reset()
		{
			this.broadcastEvent = null;
			this.gameObject = null;
			this.sendToChildren = false;
			this.excludeSelf = false;
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x000DBE20 File Offset: 0x000DA020
		public override void OnEnter()
		{
			if (!string.IsNullOrEmpty(this.broadcastEvent.Value))
			{
				if (this.gameObject.Value != null)
				{
					base.Fsm.BroadcastEventToGameObject(this.gameObject.Value, this.broadcastEvent.Value, this.sendToChildren.Value, this.excludeSelf.Value);
				}
				else
				{
					base.Fsm.BroadcastEvent(this.broadcastEvent.Value, this.excludeSelf.Value);
				}
			}
			base.Finish();
		}

		// Token: 0x04002101 RID: 8449
		[RequiredField]
		public FsmString broadcastEvent;

		// Token: 0x04002102 RID: 8450
		[Tooltip("Optionally specify a game object to broadcast the event to all FSMs on that game object.")]
		public FsmGameObject gameObject;

		// Token: 0x04002103 RID: 8451
		[Tooltip("Broadcast to all FSMs on the game object's children.")]
		public FsmBool sendToChildren;

		// Token: 0x04002104 RID: 8452
		public FsmBool excludeSelf;
	}
}
