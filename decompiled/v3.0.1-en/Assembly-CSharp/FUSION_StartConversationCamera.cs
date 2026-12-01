using System;
using HutongGames.PlayMaker;

// Token: 0x020006B8 RID: 1720
[ActionCategory("Fusion")]
public class FUSION_StartConversationCamera : FsmStateAction
{
	// Token: 0x06003456 RID: 13398 RVA: 0x00128010 File Offset: 0x00126210
	public override void OnEnter()
	{
		ConversationModel model = ConversationCatalog.Instance.GetModel(this.conversationId);
		if (null != model)
		{
			Dialogue.DialogueData.DialoguePointCamera dialoguePointCamera = null;
			Dialogue.DialogueData.DialoguePoint dialoguePoint = null;
			model.FindStartingCamera(ref dialoguePointCamera, ref dialoguePoint);
			if (dialoguePointCamera != null && dialoguePoint != null)
			{
				dialoguePointCamera.Execute(dialoguePoint, model.dialogueData.dialoguePoints);
			}
		}
		base.Finish();
	}

	// Token: 0x04003C68 RID: 15464
	public int conversationId;
}
