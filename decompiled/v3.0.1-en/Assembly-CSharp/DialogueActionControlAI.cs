using System;
using UnityEngine;

// Token: 0x020002D6 RID: 726
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionControlAI : DialogueActionBase
{
	// Token: 0x0600184C RID: 6220 RVA: 0x000A8BF8 File Offset: 0x000A6DF8
	public override string GetDescriptionText()
	{
		return string.Format("Control AI for character {0} [{1}]:{2}", (!(this.character != null)) ? null : this.character.GetName(), this.characterConversationTag, this.Control);
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x000A8C48 File Offset: 0x000A6E48
	protected override void Execute()
	{
		GameObject gameObject = CharacterComponent.FindCharacter(this.character, this.characterConversationTag);
		if (null != gameObject)
		{
			EnemyController component = gameObject.GetComponent<EnemyController>();
			if (null != component)
			{
				component.ControlledByCinematic = this.Control;
			}
		}
	}

	// Token: 0x04001389 RID: 5001
	[Parameter("Character", "")]
	public CharacterModel character;

	// Token: 0x0400138A RID: 5002
	[Parameter("Conversation Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x0400138B RID: 5003
	[Parameter("Control AI", "")]
	public bool Control = true;
}
