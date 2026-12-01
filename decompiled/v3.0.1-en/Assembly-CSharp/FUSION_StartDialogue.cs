using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x020006B9 RID: 1721
[ActionCategory("Fusion")]
public class FUSION_StartDialogue : FsmStateAction
{
	// Token: 0x06003458 RID: 13400 RVA: 0x00128074 File Offset: 0x00126274
	public override void OnEnter()
	{
		bool flag = false;
		ConversationModel model = ConversationCatalog.Instance.GetModel(this.dialogueID);
		if (null != model)
		{
			Dialogue.Play(model);
			flag = true;
		}
		else
		{
			Debug.LogWarning("FUSION_StartDialogue.OnEnter() : null == dialogue, null == conversation, and dialogueGameObject does not exist");
			base.Finish();
		}
		if (flag)
		{
			Dialogue.AddEndCallback(new Dialogue.InteractionEndDelegate(this.DialogueEnd));
			if (!FsmEvent.IsNullOrEmpty(this.callOnStart))
			{
				base.Fsm.Event(this.callOnStart);
			}
		}
	}

	// Token: 0x06003459 RID: 13401 RVA: 0x001280F8 File Offset: 0x001262F8
	public void DialogueEnd()
	{
		if (!FsmEvent.IsNullOrEmpty(this.callOnEnd))
		{
			base.Fsm.Event(this.callOnEnd);
		}
		base.Finish();
		Dialogue.RemoveEndCallback(new Dialogue.InteractionEndDelegate(this.DialogueEnd));
	}

	// Token: 0x0600345A RID: 13402 RVA: 0x00128140 File Offset: 0x00126340
	public override void OnExit()
	{
		Dialogue.RemoveEndCallback(new Dialogue.InteractionEndDelegate(this.DialogueEnd));
	}

	// Token: 0x04003C69 RID: 15465
	public int dialogueID;

	// Token: 0x04003C6A RID: 15466
	public FsmGameObject dialogueGameObject;

	// Token: 0x04003C6B RID: 15467
	public FsmEvent callOnStart;

	// Token: 0x04003C6C RID: 15468
	public FsmEvent callOnEnd;
}
