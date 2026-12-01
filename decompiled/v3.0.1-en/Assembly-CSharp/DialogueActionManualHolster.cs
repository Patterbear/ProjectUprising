using System;
using UnityEngine;

// Token: 0x020002E2 RID: 738
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionManualHolster : DialogueActionBase
{
	// Token: 0x0600188A RID: 6282 RVA: 0x000A9BA0 File Offset: 0x000A7DA0
	public override string GetDescriptionText()
	{
		return string.Format("Manual {0} Weapon for character {1} [{2}]", (!this.Holster) ? "Unholster" : "Holster", (!(this.character != null)) ? null : this.character.GetName(), this.characterConversationTag);
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x000A9C00 File Offset: 0x000A7E00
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
			if (this.Holster)
			{
				component.Holster();
			}
			else
			{
				component.Unholster();
			}
		}
	}

	// Token: 0x040013D1 RID: 5073
	[Parameter("Character", "")]
	public CharacterModel character;

	// Token: 0x040013D2 RID: 5074
	[Parameter("Conversation Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x040013D3 RID: 5075
	[Parameter("Holster Weapon", "")]
	public bool Holster = true;
}
