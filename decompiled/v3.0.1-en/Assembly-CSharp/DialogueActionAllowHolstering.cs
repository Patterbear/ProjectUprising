using System;
using UnityEngine;

// Token: 0x020002D1 RID: 721
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionAllowHolstering : DialogueActionBase
{
	// Token: 0x0600182A RID: 6186 RVA: 0x000A86EC File Offset: 0x000A68EC
	public override string GetDescriptionText()
	{
		return string.Format("Allow Weapon Holstering for {0} [{1}]: {2}", (!(this.character != null)) ? "null" : this.character.GetName(), this.characterConversationTag, this.AllowHolsteringChanges);
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x000A8740 File Offset: 0x000A6940
	protected override void Execute()
	{
		GameObject gameObject = CharacterComponent.FindCharacter(this.character, this.characterConversationTag);
		if (null != gameObject)
		{
			Holstering component = gameObject.GetComponent<Holstering>();
			if (component == null)
			{
				Debug.LogError("Character " + gameObject.name + " does not have Holstering component!");
				return;
			}
			component.AreHolsteringStateChangesAllowed = this.AllowHolsteringChanges;
		}
	}

	// Token: 0x04001374 RID: 4980
	[Parameter("Character", "")]
	public CharacterModel character;

	// Token: 0x04001375 RID: 4981
	[Parameter("Conversation Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x04001376 RID: 4982
	[Parameter("Allow Holstering Changes", "")]
	public bool AllowHolsteringChanges = true;
}
