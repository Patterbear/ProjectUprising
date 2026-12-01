using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class ButtonChat : MonoBehaviour
{
	// Token: 0x0600146F RID: 5231 RVA: 0x00096CC4 File Offset: 0x00094EC4
	public void OpenedChatModal()
	{
		this.ToggleNotifications(false);
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x00096CD0 File Offset: 0x00094ED0
	private void Start()
	{
		this._chatManager = Hub.Instance.GetManager<FusionChatManager>();
		FusionChatManager chatManager = this._chatManager;
		chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Combine(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
		this.ToggleNotifications(this._chatManager.HasNotifications);
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x00096D28 File Offset: 0x00094F28
	private void OnDestroy()
	{
		FusionChatManager chatManager = this._chatManager;
		chatManager.OnChatMessage = (EB.Action<ChatData>)Delegate.Remove(chatManager.OnChatMessage, new EB.Action<ChatData>(this.OnChatMessage));
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x00096D54 File Offset: 0x00094F54
	private void OnChatMessage(ChatData data)
	{
		if ((ChatTabUI.instance == null || !ChatTabUI.instance.IsChatTabActive) && this._chatManager.ShouldTriggerNotification(data))
		{
			this.ToggleNotifications(true);
		}
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x00096D90 File Offset: 0x00094F90
	private void ToggleNotifications(bool flag)
	{
		foreach (GameObject go in this.notifications)
		{
			NGUITools.SetActive(go, flag);
		}
	}

	// Token: 0x04001147 RID: 4423
	public List<GameObject> notifications;

	// Token: 0x04001148 RID: 4424
	private FusionChatManager _chatManager;
}
