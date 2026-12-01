using System;
using UnityEngine;

// Token: 0x020002E8 RID: 744
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionUtterance : DialogueActionBase
{
	// Token: 0x06001898 RID: 6296 RVA: 0x000A9F98 File Offset: 0x000A8198
	public override string GetDescriptionText()
	{
		string arg = "null";
		string arg2 = "null";
		string arg3 = "null";
		if (this.utterance != null)
		{
			arg = ((!(this.utterance.characterSpeaking != null)) ? "null" : this.utterance.characterSpeaking.GetName());
			arg2 = this.utterance.characterSpeakingConversationTag.ToString();
			arg3 = this.utterance.soundToPlay.ToString();
		}
		return string.Format("Utterance - character {0} [{1}], sound: {2}", arg, arg2, arg3);
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x000AA02C File Offset: 0x000A822C
	public override Color GetBackgroundColor()
	{
		return Color.cyan;
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x000AA034 File Offset: 0x000A8234
	protected override void Execute()
	{
		this.utterance.Start();
	}

	// Token: 0x0600189B RID: 6299 RVA: 0x000AA044 File Offset: 0x000A8244
	protected override void Stop()
	{
		this.utterance.Stop();
	}

	// Token: 0x040013E2 RID: 5090
	public DialogueActionUtterance.UtteranceSequence utterance = new DialogueActionUtterance.UtteranceSequence();

	// Token: 0x020002E9 RID: 745
	[Serializable]
	public class UtteranceSequence
	{
		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x000AA05C File Offset: 0x000A825C
		// (set) Token: 0x0600189E RID: 6302 RVA: 0x000AA064 File Offset: 0x000A8264
		public bool IsExpanded { get; set; }

		// Token: 0x0600189F RID: 6303 RVA: 0x000AA070 File Offset: 0x000A8270
		public void Start()
		{
			if (!this.MakeUtterance(this.soundToPlay, true))
			{
				string text = "unknown";
				Interaction activeInteraction = Dialogue.GetActiveInteraction();
				if (activeInteraction != null)
				{
					Dialogue.DialogueData.DialoguePoint currentDialoguePoint = activeInteraction.GetCurrentDialoguePoint();
					if (currentDialoguePoint != null)
					{
						text = GlobalStringData.GetKeyFromCommentedKey((CharacterManager.Instance.CurrentCharacter != null && CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender != eGender.Male) ? currentDialoguePoint.callForFemalePlayerCharacter : currentDialoguePoint.callForMalePlayerCharacter);
					}
				}
				DebugSystem.LogError(string.Format("Error in utterance for dialog point key: {0}, value: {1}", text, GlobalStringData.GetLocalizedString(text, true)));
			}
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x000AA110 File Offset: 0x000A8310
		public void Stop()
		{
			this.MakeUtterance(this.soundToPlay, false);
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x000AA120 File Offset: 0x000A8320
		private bool MakeUtterance(FusionAudio.eDialogueEvent dialogEvent, bool play = true)
		{
			Dialogue.DialogueData dialogueData = Dialogue.GetActiveInteraction().GetDialogueData();
			if (play)
			{
				if (dialogueData.duckAudio)
				{
					for (int i = 0; i < dialogueData.duckingSettings.Count; i++)
					{
						dialogueData.duckingSettings[i].Apply();
					}
				}
			}
			else if (dialogueData.duckAudio)
			{
				for (int j = 0; j < dialogueData.duckingSettings.Count; j++)
				{
					dialogueData.duckingSettings[j].Revert();
				}
			}
			if (dialogEvent == FusionAudio.eDialogueEvent.None || dialogEvent == FusionAudio.eDialogueEvent.DLG_Blank)
			{
				return true;
			}
			if (!(null != this.characterSpeaking) || !this.characterSpeaking.isPlayer)
			{
				return FusionAudio.PostEvent(dialogEvent, play);
			}
			GameObject gameObject = CharacterComponent.FindCharacter(this.characterSpeaking, this.characterSpeakingConversationTag);
			if (!(null != gameObject))
			{
				DebugSystem.LogError("Error: Character field not set.");
				return false;
			}
			PlayerController component = gameObject.GetComponent<PlayerController>();
			if (null != component)
			{
				return FusionAudio.PostPlayerDialogueEvent(dialogEvent, component, play);
			}
			DebugSystem.LogError("Error: null PlayerController for " + this.characterSpeaking.name);
			return false;
		}

		// Token: 0x040013E3 RID: 5091
		public CharacterModel characterSpeaking;

		// Token: 0x040013E4 RID: 5092
		public SpawnerLocationComponent.eConversationTag characterSpeakingConversationTag;

		// Token: 0x040013E5 RID: 5093
		public FusionAudio.eDialogueEvent soundToPlay;
	}
}
