using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200027B RID: 635
public class ChatTickerIcon : MonoBehaviour
{
	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06001482 RID: 5250 RVA: 0x00097324 File Offset: 0x00095524
	public List<UISprite> Icons
	{
		get
		{
			return new List<UISprite>
			{
				this.guildIcon,
				this.partyIcon,
				this.privateIcon,
				this.globalIcon
			};
		}
	}

	// Token: 0x06001483 RID: 5251 RVA: 0x00097368 File Offset: 0x00095568
	public UISprite ChatDataTypeToIcon(ChatData data)
	{
		if (data is GlobalChatData)
		{
			return this.globalIcon;
		}
		if (data is GuildChatData)
		{
			return this.guildIcon;
		}
		if (data is PartyChatData)
		{
			return this.partyIcon;
		}
		if (data is PrivateChatData)
		{
			return this.privateIcon;
		}
		return null;
	}

	// Token: 0x06001484 RID: 5252 RVA: 0x000973C0 File Offset: 0x000955C0
	public void ShowIcon(UISprite target)
	{
		foreach (UISprite uisprite in this.Icons)
		{
			NGUITools.SetActive(uisprite.gameObject, uisprite == target);
		}
	}

	// Token: 0x04001150 RID: 4432
	public UISprite guildIcon;

	// Token: 0x04001151 RID: 4433
	public UISprite partyIcon;

	// Token: 0x04001152 RID: 4434
	public UISprite privateIcon;

	// Token: 0x04001153 RID: 4435
	public UISprite globalIcon;
}
