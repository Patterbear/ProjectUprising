using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200027C RID: 636
public class ChatTickerMessage : MonoBehaviour
{
	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06001486 RID: 5254 RVA: 0x00097474 File Offset: 0x00095674
	// (set) Token: 0x06001487 RID: 5255 RVA: 0x0009747C File Offset: 0x0009567C
	public ChatData Message
	{
		get
		{
			return this._message;
		}
		set
		{
			this._message = value;
			this.UpdateState();
		}
	}

	// Token: 0x06001488 RID: 5256 RVA: 0x0009748C File Offset: 0x0009568C
	public void Start()
	{
		this.UpdateState();
	}

	// Token: 0x06001489 RID: 5257 RVA: 0x00097494 File Offset: 0x00095694
	public void UpdateState()
	{
		NGUITools.SetActive(base.gameObject, this._message != null);
		if (this._message != null)
		{
			UISprite target = this.chatIcons.ChatDataTypeToIcon(this._message);
			this.chatIcons.ShowIcon(target);
			string literalText = string.Empty;
			string literalText2 = string.Empty;
			if (this._message.IsChatSpiritAnnouncement)
			{
				literalText = string.Format("[{0}]{1}:[-]", NGUIText.EncodeColor24(this.ChatDataTypeToColor(this._message)), GlobalStringData.GetLocalizedString("ID_UIPREFAB_SUPPLIES", true));
				literalText2 = ChatAnnouncementUI.GetFormattedChatSpiritAnnouncementString(this._message);
				this.chatMessage.supportEncoding = true;
			}
			else
			{
				literalText = string.Format("[{0}]{1}:[-]", NGUIText.EncodeColor24(this.ChatDataTypeToColor(this._message)), this._message.CharacterName);
				literalText2 = this._message.Message;
				this.chatMessage.supportEncoding = false;
			}
			if (null != this.chatUsername)
			{
				this.chatUsername.LiteralText = literalText;
			}
			this.chatMessage.LiteralText = literalText2;
		}
	}

	// Token: 0x0600148A RID: 5258 RVA: 0x000975AC File Offset: 0x000957AC
	private Color ChatDataTypeToColor(ChatData data)
	{
		if (data is GlobalChatData)
		{
			if (data.IsChatSpiritAnnouncement)
			{
				return GlobalUIData.Instance.relicMerchantTextColor;
			}
			return this.globalColor;
		}
		else
		{
			if (data is GuildChatData)
			{
				return this.guildColor;
			}
			if (data is PartyChatData)
			{
				return this.partyColor;
			}
			if (data is PrivateChatData)
			{
				return this.privateColor;
			}
			return Color.gray;
		}
	}

	// Token: 0x04001154 RID: 4436
	private const string unformattedUsername = "[{0}]{1}:[-]";

	// Token: 0x04001155 RID: 4437
	public UILabel chatUsername;

	// Token: 0x04001156 RID: 4438
	public UILabel chatMessage;

	// Token: 0x04001157 RID: 4439
	public ChatTickerIcon chatIcons;

	// Token: 0x04001158 RID: 4440
	public Color globalColor = Color.green;

	// Token: 0x04001159 RID: 4441
	public Color guildColor = Color.green;

	// Token: 0x0400115A RID: 4442
	public Color privateColor = Color.red;

	// Token: 0x0400115B RID: 4443
	public Color partyColor = Color.cyan;

	// Token: 0x0400115C RID: 4444
	private ChatData _message;
}
