using System;
using System.Collections.Generic;

// Token: 0x020002C0 RID: 704
public class ConversationCharacter : BaseComponent
{
	// Token: 0x060017BE RID: 6078 RVA: 0x000A6974 File Offset: 0x000A4B74
	public static ConversationCharacter FindConversationCharacter(CharacterModel characterRequired)
	{
		return (!(null != characterRequired)) ? null : ConversationCharacter.sConversationCharacters.Find((ConversationCharacter comp) => comp.modelID == characterRequired.GetId());
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x000A69BC File Offset: 0x000A4BBC
	private void OnEnable()
	{
		ConversationCharacter.sConversationCharacters.Add(this);
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x000A69CC File Offset: 0x000A4BCC
	private void OnDisable()
	{
		ConversationCharacter.sConversationCharacters.Remove(this);
	}

	// Token: 0x0400131F RID: 4895
	public int modelID;

	// Token: 0x04001320 RID: 4896
	private static List<ConversationCharacter> sConversationCharacters = new List<ConversationCharacter>();
}
