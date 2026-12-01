using System;
using UnityEngine;

// Token: 0x020002E5 RID: 741
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionSoundEvent : DialogueActionBase
{
	// Token: 0x06001893 RID: 6291 RVA: 0x000A9EA8 File Offset: 0x000A80A8
	public override string GetDescriptionText()
	{
		return string.Format("Play Sound: {0} (owner:{1} [{2}])", this.sound, (!(this.owner != null)) ? null : this.owner.GetName(), this.characterConversationTag);
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000A9EF8 File Offset: 0x000A80F8
	public override Color GetBackgroundColor()
	{
		return Color.red;
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000A9F00 File Offset: 0x000A8100
	protected override void Execute()
	{
		if (Enum.IsDefined(typeof(FusionAudio.eEvent), this.sound))
		{
			bool play = this.soundAction == DialogueActionSoundEvent.ESoundAction.Play;
			GameObject gameObject = CharacterComponent.FindCharacter(this.owner, this.characterConversationTag);
			if (gameObject != null)
			{
				FusionAudio.PostEvent(this.sound, gameObject, play);
			}
			else
			{
				FusionAudio.PostEvent(this.sound, play);
			}
		}
	}

	// Token: 0x040013DA RID: 5082
	[Parameter("Sound To Play", "")]
	public FusionAudio.eEvent sound;

	// Token: 0x040013DB RID: 5083
	[Parameter("Character", "")]
	public CharacterModel owner;

	// Token: 0x040013DC RID: 5084
	[Parameter("Conversation Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x040013DD RID: 5085
	[Parameter("Action", "")]
	public DialogueActionSoundEvent.ESoundAction soundAction;

	// Token: 0x020002E6 RID: 742
	public enum ESoundAction
	{
		// Token: 0x040013DF RID: 5087
		Play,
		// Token: 0x040013E0 RID: 5088
		Stop
	}
}
