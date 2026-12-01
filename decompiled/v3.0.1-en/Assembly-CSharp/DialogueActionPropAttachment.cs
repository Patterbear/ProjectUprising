using System;
using UnityEngine;

// Token: 0x020002E4 RID: 740
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionPropAttachment : DialogueActionBase
{
	// Token: 0x06001890 RID: 6288 RVA: 0x000A9D10 File Offset: 0x000A7F10
	public override string GetDescriptionText()
	{
		return string.Format("{0} Prop {1} to character {2} [{3}]", new object[]
		{
			(!this.attach) ? "Detach" : "Attach",
			this.propName,
			(!(this.characterToAttach != null)) ? null : this.characterToAttach.GetName(),
			this.characterToOrientConversationTag
		});
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x000A9D88 File Offset: 0x000A7F88
	protected override void Execute()
	{
		if (this.characterToAttach != null)
		{
			GameObject gameObject = CharacterComponent.FindCharacter(this.characterToAttach, this.characterToOrientConversationTag);
			if (gameObject == null)
			{
				Debug.LogWarning("Aborting action, character cannot be found: " + this.characterToAttach.name);
				return;
			}
			if (!this.attach)
			{
				if (gameObject == PlayerManager.LocalPlayerGameObject())
				{
					gameObject.transform.parent = null;
				}
				else
				{
					gameObject.transform.parent = ObjectManager.instance.transform;
				}
				return;
			}
			ConversationProp conversationProp = ConversationProp.FindConversationProp(this.propName);
			if (null != conversationProp)
			{
				if (this.attach)
				{
					gameObject.transform.parent = conversationProp.transform;
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
				}
			}
			else
			{
				Debug.LogWarning("Aborting action, prop cannot be found: " + this.propName);
			}
		}
		else
		{
			Debug.LogWarning("Aborting action, character to attach is null!");
		}
	}

	// Token: 0x040013D6 RID: 5078
	[Parameter("Character to Attach", "")]
	public CharacterModel characterToAttach;

	// Token: 0x040013D7 RID: 5079
	[Parameter("Character Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterToOrientConversationTag;

	// Token: 0x040013D8 RID: 5080
	[Parameter("Prop Name", "")]
	public string propName = string.Empty;

	// Token: 0x040013D9 RID: 5081
	[Parameter("Attach", "")]
	public bool attach = true;
}
