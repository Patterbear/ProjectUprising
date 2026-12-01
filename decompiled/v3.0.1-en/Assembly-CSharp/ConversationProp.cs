using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class ConversationProp : BaseComponent
{
	// Token: 0x060017C8 RID: 6088 RVA: 0x000A6A98 File Offset: 0x000A4C98
	public static ConversationProp FindConversationProp(string propRequired)
	{
		ConversationProp result;
		if (ConversationProp.sConversationProps.TryGetValue(propRequired, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x000A6ABC File Offset: 0x000A4CBC
	private void Awake()
	{
		if (Application.isPlaying)
		{
			if (!ConversationProp.sConversationProps.ContainsKey(base.gameObject.name))
			{
				ConversationProp.sConversationProps.Add(base.gameObject.name, this);
			}
			else
			{
				DebugSystem.LogError("[ConversationProp]: Duplicate entry for sConversationProps " + base.gameObject.name);
			}
		}
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x000A6B24 File Offset: 0x000A4D24
	private void Destroy()
	{
		if (Application.isPlaying && ConversationProp.sConversationProps.ContainsKey(base.gameObject.name))
		{
			ConversationProp.sConversationProps.Remove(base.gameObject.name);
		}
	}

	// Token: 0x04001322 RID: 4898
	private static Dictionary<string, ConversationProp> sConversationProps = new Dictionary<string, ConversationProp>();
}
