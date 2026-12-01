using System;
using System.Collections.Generic;

// Token: 0x020002C1 RID: 705
public class ConversationLocation : BaseComponent
{
	// Token: 0x060017C3 RID: 6083 RVA: 0x000A69F0 File Offset: 0x000A4BF0
	public static ConversationLocation FindConversationLocation(string gameObjectRequired)
	{
		ConversationLocation result = null;
		ConversationLocation.sConversationLocations.TryGetValue(gameObjectRequired, out result);
		return result;
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x000A6A10 File Offset: 0x000A4C10
	private void OnEnable()
	{
		if (ConversationLocation.sConversationLocations.ContainsKey(base.name))
		{
			DebugSystem.LogError("ConversationLocation.OnEnable() : sConversationLocations already contains a ConversationLocation named " + base.name);
			ConversationLocation.sConversationLocations[base.name] = this;
		}
		else
		{
			ConversationLocation.sConversationLocations.Add(base.name, this);
		}
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x000A6A70 File Offset: 0x000A4C70
	private void OnDisable()
	{
		ConversationLocation.sConversationLocations.Remove(base.name);
	}

	// Token: 0x04001321 RID: 4897
	private static Dictionary<string, ConversationLocation> sConversationLocations = new Dictionary<string, ConversationLocation>();
}
