using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class ChatTicker : MonoBehaviour
{
	// Token: 0x06001475 RID: 5237 RVA: 0x00096E00 File Offset: 0x00095000
	public void OpenedChatModal()
	{
		this._chatManager.SetGlobalNotifications(false);
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x00096E10 File Offset: 0x00095010
	public void ToggleChatState()
	{
		int @int = PlayerPrefs.GetInt("ChatTicker_IsMinimzed");
		PlayerPrefs.SetInt("ChatTicker_IsMinimzed", (@int != 1) ? 1 : 0);
		this.UpdateState();
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x00096E48 File Offset: 0x00095048
	private void Start()
	{
		this._messages = new List<ChatData>();
		this._chatManager = Hub.Instance.GetManager<FusionChatManager>();
		FusionChatManager chatManager = this._chatManager;
		chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Combine(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
		FusionChatManager chatManager2 = this._chatManager;
		chatManager2.OnSetGlobalNotification = (EB.Action<bool>)Delegate.Combine(chatManager2.OnSetGlobalNotification, new EB.Action<bool>(this.ToggleNotifications));
		ProfileManager.Instance.onPlayerMuted += this.OnPlayerMuted;
		EventManager.instance.AddListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateEvent), 0);
		this.ToggleNotifications(this._chatManager.HasGlobalNotifications);
		this.UpdateState();
		this.InitDisplay();
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x00096F08 File Offset: 0x00095108
	private void InitDisplay()
	{
		this._chatManager.SortByTime();
		List<ChatData> allMessagesByChannel = this._chatManager.GetAllMessagesByChannel(this._chatManager.SelectedChannel, this.tickers.Count);
		for (int i = 0; i < allMessagesByChannel.Count; i++)
		{
			this.AddChatMessage(allMessagesByChannel[i]);
		}
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x00096F68 File Offset: 0x00095168
	private void OnDestroy()
	{
		if (this._chatManager != null)
		{
			FusionChatManager chatManager = this._chatManager;
			chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Remove(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
			FusionChatManager chatManager2 = this._chatManager;
			chatManager2.OnSetGlobalNotification = (EB.Action<bool>)Delegate.Remove(chatManager2.OnSetGlobalNotification, new EB.Action<bool>(this.ToggleNotifications));
		}
		EventManager.instance.RemoveListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateEvent));
		ProfileManager.Instance.onPlayerMuted -= this.OnPlayerMuted;
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x00096FFC File Offset: 0x000951FC
	private void OnChatMessage(ChatData data)
	{
		if (data.Valid)
		{
			if ((ChatTabUI.instance == null || !ChatTabUI.instance.IsChatTabActive) && (data is PrivateChatData || data is GuildChatData))
			{
				this._chatManager.SetGlobalNotifications(true);
			}
			this.AddChatMessage(data);
		}
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x0009705C File Offset: 0x0009525C
	private void ToggleNotifications(bool flag)
	{
		foreach (GameObject go in this.notifications)
		{
			NGUITools.SetActive(go, flag);
		}
	}

	// Token: 0x0600147C RID: 5244 RVA: 0x000970C4 File Offset: 0x000952C4
	private void AddChatMessage(ChatData data)
	{
		bool flag = data.Channel == this._chatManager.SelectedChannel;
		bool flag2 = data.Channel == eChatChannelType.Private;
		if (!flag || (flag2 && data.FromUserid != this._chatManager.privateSelected && data.FromUserid != Hub.Instance.LoginManager.LocalUserId))
		{
			return;
		}
		this._messages.Insert(0, data);
		if (this._messages.Count > this.tickers.Count)
		{
			this._messages.RemoveRange(this.tickers.Count, this._messages.Count - this.tickers.Count);
		}
		this.UpdateTickerMessages();
	}

	// Token: 0x0600147D RID: 5245 RVA: 0x00097194 File Offset: 0x00095394
	private void UpdateTickerMessages()
	{
		int num = 0;
		for (int i = 0; i < this.tickers.Count; i++)
		{
			this.tickers[i].Message = ((i >= this._messages.Count) ? null : this._messages[num]);
			if (UIUtils.LineCount(this.tickers[i].chatMessage) > 1)
			{
				if (i < this.tickers.Count - 1)
				{
					this.tickers[i + 1].Message = null;
					i++;
				}
				else
				{
					this.tickers[i].chatMessage.maxLineCount = 1;
					this.tickers[i].chatMessage.overflowMethod = UILabel.Overflow.ClampContent;
				}
			}
			num++;
		}
	}

	// Token: 0x0600147E RID: 5246 RVA: 0x00097274 File Offset: 0x00095474
	private void UpdateState()
	{
		if (GameStateManager.Instance != null)
		{
			bool flag = GameStateManager.Instance.State == eGameState.Dungeon;
			bool flag2 = PlayerPrefs.GetInt("ChatTicker_IsMinimzed") == 1;
			NGUITools.SetActive(this.fullState, !flag2 && !flag);
			NGUITools.SetActive(this.minimalState, flag2 || flag);
		}
	}

	// Token: 0x0600147F RID: 5247 RVA: 0x000972DC File Offset: 0x000954DC
	private void OnGameStateEvent(GameStateChangedEvent e)
	{
		this.UpdateState();
	}

	// Token: 0x06001480 RID: 5248 RVA: 0x000972E4 File Offset: 0x000954E4
	public void OnPlayerMuted(Id id)
	{
		this._messages.RemoveAll((ChatData data) => data.FromUserid == id);
		this.UpdateTickerMessages();
	}

	// Token: 0x04001149 RID: 4425
	public const string STATE_VARIABLE = "ChatTicker_IsMinimzed";

	// Token: 0x0400114A RID: 4426
	public List<GameObject> notifications;

	// Token: 0x0400114B RID: 4427
	public List<ChatTickerMessage> tickers;

	// Token: 0x0400114C RID: 4428
	public GameObject fullState;

	// Token: 0x0400114D RID: 4429
	public GameObject minimalState;

	// Token: 0x0400114E RID: 4430
	private List<ChatData> _messages;

	// Token: 0x0400114F RID: 4431
	private FusionChatManager _chatManager;
}
