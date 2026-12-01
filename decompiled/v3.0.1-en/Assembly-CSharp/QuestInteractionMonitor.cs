using System;

// Token: 0x02000482 RID: 1154
public class QuestInteractionMonitor
{
	// Token: 0x0600251C RID: 9500 RVA: 0x000E01F8 File Offset: 0x000DE3F8
	public void Start(ConversationModel interactionContainer)
	{
		Dialogue.Play(interactionContainer);
		if (Dialogue.GetActiveInteraction() != null)
		{
			Dialogue.AddEndCallback(new Dialogue.InteractionEndDelegate(this.DialogueEnd));
		}
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x000E021C File Offset: 0x000DE41C
	public void DialogueEnd()
	{
		QuestManager.Instance().EndInteraction();
		Dialogue.RemoveEndCallback(new Dialogue.InteractionEndDelegate(this.DialogueEnd));
	}
}
