using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200094D RID: 2381
public class ContextMenuButton : MonoBehaviour
{
	// Token: 0x17000BE5 RID: 3045
	// (get) Token: 0x060047DE RID: 18398 RVA: 0x001726D8 File Offset: 0x001708D8
	// (set) Token: 0x060047DF RID: 18399 RVA: 0x001726E0 File Offset: 0x001708E0
	public ContextMenuButton.eAction ButtonAction
	{
		get
		{
			return this._buttonAction;
		}
		set
		{
			this._buttonAction = value;
			this.UpdateButton();
		}
	}

	// Token: 0x17000BE6 RID: 3046
	// (get) Token: 0x060047E0 RID: 18400 RVA: 0x001726F0 File Offset: 0x001708F0
	// (set) Token: 0x060047E1 RID: 18401 RVA: 0x001726F8 File Offset: 0x001708F8
	public ContextMenuController Controller { get; set; }

	// Token: 0x17000BE7 RID: 3047
	// (get) Token: 0x060047E2 RID: 18402 RVA: 0x00172704 File Offset: 0x00170904
	public bool RequiresConfirmation
	{
		get
		{
			return this._buttonAction == ContextMenuButton.eAction.Kick || this._buttonAction == ContextMenuButton.eAction.LeaveGuild || this._buttonAction == ContextMenuButton.eAction.Promote || this._buttonAction == ContextMenuButton.eAction.Demote;
		}
	}

	// Token: 0x060047E3 RID: 18403 RVA: 0x00172744 File Offset: 0x00170944
	public static bool CanDisplayAction(ContextMenuButton.eAction action, Id playerId, string guildId)
	{
		switch (action)
		{
		case ContextMenuButton.eAction.AddFriend:
			return !TrackedProxyPlayerManager.Instance.IsFriend(playerId) && !BasicInfoHandler.Instance.IsReceivedPendingFriend(playerId);
		case ContextMenuButton.eAction.PartyInvite:
			return (!TrackedProxyPlayerManager.Instance.IsFriend(playerId) || TrackedProxyPlayerManager.Instance.IsFriendOnline(playerId)) && PartyHandler.Instance.CanInvite && PartyHandler.Instance.EligibleForInvitation(playerId);
		case ContextMenuButton.eAction.Mute:
			return !ProfileManager.Instance.IsPlayerMuted(playerId);
		case ContextMenuButton.eAction.Remove:
			return TrackedProxyPlayerManager.Instance.IsFriend(playerId) || (!TrackedProxyPlayerManager.Instance.IsFriend(playerId) && !BasicInfoHandler.Instance.IsReceivedPendingFriend(playerId));
		case ContextMenuButton.eAction.GuildInvite:
			return Hub.Instance.GetManager<GuildManager>().CanInvite && string.IsNullOrEmpty(guildId);
		}
		return true;
	}

	// Token: 0x060047E4 RID: 18404 RVA: 0x0017284C File Offset: 0x00170A4C
	public void UpdateButton()
	{
		switch (this.ButtonAction)
		{
		case ContextMenuButton.eAction.Profile:
			this.label.text = "ID_UICHAT_PROFILE";
			break;
		case ContextMenuButton.eAction.PrivateChat:
			this.label.text = "ID_UICHAT_PRIVATE_CHAT";
			break;
		case ContextMenuButton.eAction.AddFriend:
			this.label.text = "ID_UIPREFAB_Add_Friend";
			break;
		case ContextMenuButton.eAction.PartyInvite:
			this.label.text = "ID_UI_INVITE";
			break;
		case ContextMenuButton.eAction.Mute:
			this.label.text = "ID_UICHAT_MUTE";
			break;
		case ContextMenuButton.eAction.LeaveGuild:
			this.label.text = "ID_UI_LEAVEGUILD";
			break;
		case ContextMenuButton.eAction.Promote:
			this.label.text = "ID_UI_PROMOTE";
			break;
		case ContextMenuButton.eAction.Demote:
			this.label.text = "ID_UI_DEMOTE";
			break;
		case ContextMenuButton.eAction.Kick:
			this.label.text = "ID_UI_KICK";
			break;
		case ContextMenuButton.eAction.Report:
			this.label.text = "ID_UICHAT_REPORT";
			break;
		case ContextMenuButton.eAction.Remove:
			this.label.text = "ID_UI_REMOVE";
			break;
		case ContextMenuButton.eAction.GuildInvite:
			this.label.text = "ID_UI_Guild_Invite";
			break;
		case ContextMenuButton.eAction.Inspect:
			this.label.text = "ID_UI_INSPECT";
			break;
		}
		if (this.GetButtonColor() == eButtonColor.Red)
		{
			this.label.color = this.redLabelColor;
		}
	}

	// Token: 0x060047E5 RID: 18405 RVA: 0x001729D0 File Offset: 0x00170BD0
	public eButtonColor GetButtonColor()
	{
		switch (this.ButtonAction)
		{
		case ContextMenuButton.eAction.Mute:
		case ContextMenuButton.eAction.LeaveGuild:
		case ContextMenuButton.eAction.Kick:
		case ContextMenuButton.eAction.Report:
		case ContextMenuButton.eAction.Remove:
			return eButtonColor.Red;
		}
		return eButtonColor.Blue;
	}

	// Token: 0x060047E6 RID: 18406 RVA: 0x00172A10 File Offset: 0x00170C10
	public void OnClick()
	{
		if (this.RequiresConfirmation)
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralDialogue;
			ContextMenuButton.eAction buttonAction = this.ButtonAction;
			if (buttonAction != ContextMenuButton.eAction.Promote && buttonAction != ContextMenuButton.eAction.Demote)
			{
				uimodalModel.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString("ID_UI_Guild_ConfirmAction_" + this._buttonAction, true), this.Controller.Player.playerName);
			}
			else
			{
				GuildMemberData.eRoleType eRoleType = (this.ButtonAction != ContextMenuButton.eAction.Promote) ? (this.Controller.Player.guildRole - 1) : (this.Controller.Player.guildRole + 1);
				string key = "ID_UI_Guild_ConfirmAction_" + this._buttonAction;
				if (eRoleType == GuildMemberData.eRoleType.Master)
				{
					key = "ID_UI_Guild_ConfirmAction_Promote_Master";
				}
				uimodalModel.PreLocalizedTextBody = string.Format(GlobalStringData.GetLocalizedString(key, true), this.Controller.Player.playerName, GlobalStringData.GetLocalizedString(eRoleType.GetRoleName(), true));
			}
			uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_Guild_ConfirmActionAccept_" + this._buttonAction;
			uimodalModel.buttons[eModalButtons.Accept].color = this.GetButtonColor();
			uimodalModel.buttons[eModalButtons.Decline].text = "ID_UI_Guild_ConfirmActionDecline_" + this._buttonAction;
			uimodalModel.action = delegate(eModalButtons button)
			{
				bool flag = false;
				if (button == eModalButtons.Accept)
				{
					flag = true;
					GuildMemberData ownMemberData = Hub.Instance.GetManager<GuildManager>().OwnMemberData;
					ContextMenuButton.eAction buttonAction2 = this.ButtonAction;
					if (buttonAction2 != ContextMenuButton.eAction.Promote)
					{
						if (buttonAction2 == ContextMenuButton.eAction.Demote)
						{
							flag = ownMemberData.Role.CanDemote(this.Controller.Player.guildRole);
						}
					}
					else
					{
						flag = ownMemberData.Role.CanPromote(this.Controller.Player.guildRole);
					}
				}
				if (flag)
				{
					this.TakeAction();
				}
				else
				{
					this.Controller.Close();
				}
			};
			this.Controller.IsAtConfirmationStage = true;
			uimodalModel.CreateAndShow();
		}
		else
		{
			this.TakeAction();
		}
	}

	// Token: 0x060047E7 RID: 18407 RVA: 0x00172BBC File Offset: 0x00170DBC
	private void TakeAction()
	{
		switch (this.ButtonAction)
		{
		case ContextMenuButton.eAction.Profile:
			this.OnProfileClick();
			break;
		case ContextMenuButton.eAction.PrivateChat:
			this.OnPrivateChatClick();
			break;
		case ContextMenuButton.eAction.AddFriend:
			this.OnAddFriendClick();
			break;
		case ContextMenuButton.eAction.PartyInvite:
			this.OnPartyInviteClick();
			break;
		case ContextMenuButton.eAction.Mute:
			this.OnMuteClick();
			break;
		case ContextMenuButton.eAction.LeaveGuild:
			this.OnLeaveGuildClick();
			break;
		case ContextMenuButton.eAction.Promote:
			this.OnPromoteClick();
			break;
		case ContextMenuButton.eAction.Demote:
			this.OnDemoteClick();
			break;
		case ContextMenuButton.eAction.Kick:
			this.OnKickClick();
			break;
		case ContextMenuButton.eAction.Report:
			this.OnReportClick();
			break;
		case ContextMenuButton.eAction.Remove:
			this.OnRemoveClick();
			break;
		case ContextMenuButton.eAction.GuildInvite:
			this.OnGuildInvite();
			break;
		case ContextMenuButton.eAction.Inspect:
			this.OnInspect();
			break;
		}
		this.Controller.Close();
	}

	// Token: 0x060047E8 RID: 18408 RVA: 0x00172CAC File Offset: 0x00170EAC
	private void OnProfileClick()
	{
	}

	// Token: 0x060047E9 RID: 18409 RVA: 0x00172CB0 File Offset: 0x00170EB0
	private void OnPrivateChatClick()
	{
		FusionChatManager manager = Hub.Instance.GetManager<FusionChatManager>();
		if (ChatTabUI.instance == null || !ChatTabUI.instance.IsChatTabActive)
		{
			UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Chat/UI_ChatFull_Container", UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
		}
		manager.StartPrivateChat(this.Controller.Player.playerId);
		ChatTabUI.instance.SelectChannel(eChatChannelType.Private, this.Controller.Player.playerId);
	}

	// Token: 0x060047EA RID: 18410 RVA: 0x00172D38 File Offset: 0x00170F38
	private void OnAddFriendClick()
	{
		BasicInfoHandler.Instance.SendFriendRequest(this.Controller.Player.playerId);
	}

	// Token: 0x060047EB RID: 18411 RVA: 0x00172D64 File Offset: 0x00170F64
	private void OnPartyInviteClick()
	{
		PartyHandler.Instance.SendInvitation(this.Controller.Player.playerId);
	}

	// Token: 0x060047EC RID: 18412 RVA: 0x00172D90 File Offset: 0x00170F90
	private void OnMuteClick()
	{
		ProfileManager.Instance.MutePlayer(this.Controller.Player.playerId);
	}

	// Token: 0x060047ED RID: 18413 RVA: 0x00172DBC File Offset: 0x00170FBC
	private void OnReportClick()
	{
		GameUtils.OpenSalesforceInWebBrowser();
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x00172DC4 File Offset: 0x00170FC4
	private void OnRemoveClick()
	{
		BasicInfoHandler.Instance.OnRemoveFriend(this.Controller.Player.playerId);
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x00172DF0 File Offset: 0x00170FF0
	private void OnPromoteClick()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.GetManager<GuildManager>().Promote(this.Controller.Player.playerId, delegate(eResponseCode response, GuildData guild)
		{
			SparxAPI.HideLoadingSpinner();
		});
	}

	// Token: 0x060047F0 RID: 18416 RVA: 0x00172E44 File Offset: 0x00171044
	private void OnDemoteClick()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.GetManager<GuildManager>().Demote(this.Controller.Player.playerId, delegate(eResponseCode response, GuildData guild)
		{
			SparxAPI.HideLoadingSpinner();
		});
	}

	// Token: 0x060047F1 RID: 18417 RVA: 0x00172E98 File Offset: 0x00171098
	private void OnKickClick()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.GetManager<GuildManager>().Kick(this.Controller.Player.playerId, delegate(eResponseCode response, GuildData guild)
		{
			SparxAPI.HideLoadingSpinner();
		});
	}

	// Token: 0x060047F2 RID: 18418 RVA: 0x00172EEC File Offset: 0x001710EC
	private void OnLeaveGuildClick()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.GetManager<GuildManager>().Leave(delegate(eResponseCode response, bool success)
		{
			SparxAPI.HideLoadingSpinner();
		});
	}

	// Token: 0x060047F3 RID: 18419 RVA: 0x00172F20 File Offset: 0x00171120
	private void OnGuildInvite()
	{
		Hub.Instance.GetManager<GuildManager>().InviteByUid(this.Controller.Player.playerId, delegate(eResponseCode response, bool success)
		{
		});
	}

	// Token: 0x060047F4 RID: 18420 RVA: 0x00172F6C File Offset: 0x0017116C
	private void OnInspect()
	{
		SparxAPI.ShowLoadingSpinner();
		Hub.Instance.GetManager<SocialManager>().GetPlayerCurrentCharacter(this.Controller.Player.playerId, delegate(eResponseCode response, CharacterRecord character)
		{
			SparxAPI.HideLoadingSpinner();
			if (response.CheckAndShowModal(null))
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_PlayerInspect_Container", UIHierarchyHelper.eUIType.None, null, false);
				if (gameObject != null)
				{
					gameObject.GetComponent<InspectUIController>().SetCharacter(character);
				}
			}
		});
	}

	// Token: 0x04004D24 RID: 19748
	public UIButton button;

	// Token: 0x04004D25 RID: 19749
	public UILabel label;

	// Token: 0x04004D26 RID: 19750
	public Color redLabelColor = new Color(254f, 70f, 83f);

	// Token: 0x04004D27 RID: 19751
	private ContextMenuButton.eAction _buttonAction;

	// Token: 0x0200094E RID: 2382
	public enum eAction
	{
		// Token: 0x04004D30 RID: 19760
		Profile,
		// Token: 0x04004D31 RID: 19761
		PrivateChat,
		// Token: 0x04004D32 RID: 19762
		AddFriend,
		// Token: 0x04004D33 RID: 19763
		PartyInvite,
		// Token: 0x04004D34 RID: 19764
		Mute,
		// Token: 0x04004D35 RID: 19765
		LeaveGuild,
		// Token: 0x04004D36 RID: 19766
		Promote,
		// Token: 0x04004D37 RID: 19767
		Demote,
		// Token: 0x04004D38 RID: 19768
		Kick,
		// Token: 0x04004D39 RID: 19769
		Report,
		// Token: 0x04004D3A RID: 19770
		Remove,
		// Token: 0x04004D3B RID: 19771
		GuildInvite,
		// Token: 0x04004D3C RID: 19772
		Inspect
	}
}
