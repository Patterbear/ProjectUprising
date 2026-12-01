using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200093B RID: 2363
public class ChatAnnouncementUI : MonoBehaviour
{
	// Token: 0x0600473D RID: 18237 RVA: 0x0016F514 File Offset: 0x0016D714
	public static void OnSubmitGatchaNotification(int gearId)
	{
		Hashtable hashtable = new Hashtable();
		hashtable[ChatData.eExtraType.Announcement.ToString()] = true;
		hashtable[ChatData.eExtraType.SpiritID.ToString()] = gearId;
		Hashtable hashtable2 = new Hashtable();
		hashtable2["ext"] = hashtable;
		Hashtable hashtable3 = new Hashtable();
		hashtable3["filter"] = false;
		Hub.Instance.GetManager<FusionChatManager>().SpeakToGlobal("a", hashtable2, hashtable3);
	}

	// Token: 0x0600473E RID: 18238 RVA: 0x0016F594 File Offset: 0x0016D794
	public static string GetFormattedChatSpiritAnnouncementString(ChatData data)
	{
		if (data.Extra == null || !data.Extra.Contains(ChatData.eExtraType.SpiritID.ToString()))
		{
			return string.Empty;
		}
		GearModel dataModel = ModelLoader.Instance.GetDataModel<GearModel>(Dot.Integer(ChatData.eExtraType.SpiritID.ToString(), data.Extra, 0));
		if (dataModel == null)
		{
			return string.Empty;
		}
		eItemRarity itemRarity = GearUtils.GetItemRarity(dataModel);
		string text = string.Empty;
		for (int i = 0; i < (int)(itemRarity + 1); i++)
		{
			text += "★";
		}
		return Localizer.Format("ID_UICHAT_RARE_SPIRIT_WON", new object[]
		{
			"[url=c]" + data.CharacterName + "[/url]",
			dataModel.GetId(),
			NGUIText.EncodeColor24(itemRarity.GetColor()),
			text,
			GlobalStringData.GetLocalizedString(dataModel.DisplayName, true),
			NGUIText.EncodeColor24(GlobalUIData.Instance.playerTextColor)
		});
	}

	// Token: 0x0600473F RID: 18239 RVA: 0x0016F6A0 File Offset: 0x0016D8A0
	private void Awake()
	{
		this._displayEndTime = float.MinValue;
		this.mainDisplay.SetActive(false);
	}

	// Token: 0x06004740 RID: 18240 RVA: 0x0016F6BC File Offset: 0x0016D8BC
	private void Update()
	{
		bool flag = !GameUtils.HasTimeBeenReached(this._displayEndTime);
		if (flag != this.mainDisplay.activeSelf)
		{
			this.mainDisplay.SetActive(flag);
		}
	}

	// Token: 0x06004741 RID: 18241 RVA: 0x0016F6F8 File Offset: 0x0016D8F8
	private void Start()
	{
		this._chatManager = Hub.Instance.GetManager<FusionChatManager>();
		FusionChatManager chatManager = this._chatManager;
		chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Combine(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
	}

	// Token: 0x06004742 RID: 18242 RVA: 0x0016F734 File Offset: 0x0016D934
	private void OnDestroy()
	{
		FusionChatManager chatManager = this._chatManager;
		chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Remove(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
	}

	// Token: 0x06004743 RID: 18243 RVA: 0x0016F760 File Offset: 0x0016D960
	private void OnChatMessage(ChatData data)
	{
		if (!data.IsChatSpiritAnnouncement || data.FromUserid == Hub.Instance.LoginManager.LocalUserId || !data.IsValidChatSpiritAnnouncement)
		{
			return;
		}
		string formattedChatSpiritAnnouncementString = ChatAnnouncementUI.GetFormattedChatSpiritAnnouncementString(data);
		if (string.IsNullOrEmpty(formattedChatSpiritAnnouncementString))
		{
			return;
		}
		if (!GameUtils.HasTimeBeenReached(this._displayEndTime + 60f))
		{
			return;
		}
		this.messageLabel.LiteralText = formattedChatSpiritAnnouncementString;
		this._displayEndTime = UnityEngine.Time.realtimeSinceStartup + 3f;
	}

	// Token: 0x04004C9E RID: 19614
	public GameObject mainDisplay;

	// Token: 0x04004C9F RID: 19615
	public UILabel messageLabel;

	// Token: 0x04004CA0 RID: 19616
	private float _displayEndTime = float.MinValue;

	// Token: 0x04004CA1 RID: 19617
	private FusionChatManager _chatManager;
}
