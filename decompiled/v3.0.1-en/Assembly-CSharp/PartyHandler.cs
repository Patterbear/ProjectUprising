using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000499 RID: 1177
public class PartyHandler
{
	// Token: 0x06002644 RID: 9796 RVA: 0x000E55D0 File Offset: 0x000E37D0
	private PartyHandler()
	{
		this.IsConnected = false;
		this._partyManager = Hub.Instance.GetManager<PartyManager>();
		PartyManager partyManager = this._partyManager;
		partyManager.OnInvited = (EB.Action<PartyInvitationData>)Delegate.Combine(partyManager.OnInvited, new EB.Action<PartyInvitationData>(this.OnInvited));
		PartyManager partyManager2 = this._partyManager;
		partyManager2.OnPartyInfoUpdate = (EB.Action<PartyInfoData>)Delegate.Combine(partyManager2.OnPartyInfoUpdate, new EB.Action<PartyInfoData>(this.OnPartyInfoUpdate));
		PartyManager partyManager3 = this._partyManager;
		partyManager3.OnPartyNoInfo = (EB.Action<PartyInfoData>)Delegate.Combine(partyManager3.OnPartyNoInfo, new EB.Action<PartyInfoData>(this.OnPartyInfoUpdate));
		PartyManager partyManager4 = this._partyManager;
		partyManager4.OnInvitationCanceled = (EB.Action<string>)Delegate.Combine(partyManager4.OnInvitationCanceled, new EB.Action<string>(this.OnInvitationCanceled));
		GameEngine.Instance.LoginListener.LoginEvent += this.OnLogin;
	}

	// Token: 0x14000061 RID: 97
	// (add) Token: 0x06002645 RID: 9797 RVA: 0x000E56C8 File Offset: 0x000E38C8
	// (remove) Token: 0x06002646 RID: 9798 RVA: 0x000E56E4 File Offset: 0x000E38E4
	public event PartyHandler.PartyInfoUpdatedHandler PartyInfoUpdatedEvent;

	// Token: 0x14000062 RID: 98
	// (add) Token: 0x06002647 RID: 9799 RVA: 0x000E5700 File Offset: 0x000E3900
	// (remove) Token: 0x06002648 RID: 9800 RVA: 0x000E571C File Offset: 0x000E391C
	public event System.Action<PartyInfoData> LeftPartyEvent;

	// Token: 0x14000063 RID: 99
	// (add) Token: 0x06002649 RID: 9801 RVA: 0x000E5738 File Offset: 0x000E3938
	// (remove) Token: 0x0600264A RID: 9802 RVA: 0x000E5754 File Offset: 0x000E3954
	public event System.Action<PartyInfoData> JoinedPartyEvent;

	// Token: 0x14000064 RID: 100
	// (add) Token: 0x0600264B RID: 9803 RVA: 0x000E5770 File Offset: 0x000E3970
	// (remove) Token: 0x0600264C RID: 9804 RVA: 0x000E578C File Offset: 0x000E398C
	public event System.Action InvitationStartedEvent;

	// Token: 0x14000065 RID: 101
	// (add) Token: 0x0600264D RID: 9805 RVA: 0x000E57A8 File Offset: 0x000E39A8
	// (remove) Token: 0x0600264E RID: 9806 RVA: 0x000E57C4 File Offset: 0x000E39C4
	public event System.Action<Id> KickMemberEvent;

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x0600264F RID: 9807 RVA: 0x000E57E0 File Offset: 0x000E39E0
	public int MaxPartySize
	{
		get
		{
			return DungeonSetupManager.Instance.MaxCharacters;
		}
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x06002650 RID: 9808 RVA: 0x000E57EC File Offset: 0x000E39EC
	public int PartySize
	{
		get
		{
			if (this._partyInfo != null)
			{
				return this._partyInfo.MemberCount;
			}
			return 0;
		}
	}

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x06002651 RID: 9809 RVA: 0x000E5808 File Offset: 0x000E3A08
	public static PartyHandler Instance
	{
		get
		{
			if (PartyHandler._instance == null)
			{
				PartyHandler._instance = new PartyHandler();
			}
			return PartyHandler._instance;
		}
	}

	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x06002652 RID: 9810 RVA: 0x000E5824 File Offset: 0x000E3A24
	public static List<PartyMemberData> PartyMembers
	{
		get
		{
			if (PartyHandler.Instance._partyInfo != null)
			{
				return PartyHandler.Instance._partyInfo.Members;
			}
			return null;
		}
	}

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x06002653 RID: 9811 RVA: 0x000E5854 File Offset: 0x000E3A54
	public static List<PartyInviteeData> Invitees
	{
		get
		{
			if (PartyHandler.Instance._partyInfo != null)
			{
				return PartyHandler.Instance._partyInfo.Invitations;
			}
			return null;
		}
	}

	// Token: 0x1700055B RID: 1371
	// (get) Token: 0x06002654 RID: 9812 RVA: 0x000E5884 File Offset: 0x000E3A84
	public static Id PartyLeader
	{
		get
		{
			if (PartyHandler.Instance._partyInfo != null)
			{
				return PartyHandler.Instance._partyInfo.LeaderUserId;
			}
			return Id.Null;
		}
	}

	// Token: 0x1700055C RID: 1372
	// (get) Token: 0x06002655 RID: 9813 RVA: 0x000E58B8 File Offset: 0x000E3AB8
	public static bool IsInParty
	{
		get
		{
			return PartyHandler.Instance._partyInfo != null;
		}
	}

	// Token: 0x1700055D RID: 1373
	// (get) Token: 0x06002656 RID: 9814 RVA: 0x000E58CC File Offset: 0x000E3ACC
	public static int NumberInParty
	{
		get
		{
			return (PartyHandler.Instance._partyInfo == null) ? 0 : PartyHandler.PartyMembers.Count;
		}
	}

	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x06002657 RID: 9815 RVA: 0x000E58F0 File Offset: 0x000E3AF0
	public static int NumberInvitee
	{
		get
		{
			return (PartyHandler.Invitees == null) ? 0 : PartyHandler.Invitees.Count;
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x06002658 RID: 9816 RVA: 0x000E590C File Offset: 0x000E3B0C
	public string PartyName
	{
		get
		{
			if (this._partyInfo != null)
			{
				return this._partyInfo.PartyId;
			}
			return null;
		}
	}

	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x06002659 RID: 9817 RVA: 0x000E5928 File Offset: 0x000E3B28
	public bool CanInvite
	{
		get
		{
			return !this._inviteLock && (PartyHandler.Invitees == null || PartyHandler.PartyMembers.Count + PartyHandler.Invitees.Count < this.MaxPartySize);
		}
	}

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x0600265A RID: 9818 RVA: 0x000E596C File Offset: 0x000E3B6C
	// (set) Token: 0x0600265B RID: 9819 RVA: 0x000E5974 File Offset: 0x000E3B74
	public bool IsConnected { get; private set; }

	// Token: 0x0600265C RID: 9820 RVA: 0x000E5980 File Offset: 0x000E3B80
	public static void Initialize()
	{
		if (PartyHandler._instance == null)
		{
			PartyHandler._instance = new PartyHandler();
		}
	}

	// Token: 0x0600265D RID: 9821 RVA: 0x000E5998 File Offset: 0x000E3B98
	public void SendInvitation(string playerName)
	{
		if (this.CanInvite && this.EligibleForInvitation(playerName))
		{
			if (this.InvitationStartedEvent != null)
			{
				this.InvitationStartedEvent();
			}
			this._inviteLock = true;
			SparxAPI.ShowLoadingSpinner();
			DungeonSetupManager.Instance.GetOrCreateGame(delegate
			{
				this._partyManager.AddInvitationByName(playerName, this.PartyName);
				this._inviteLock = false;
				SparxAPI.HideLoadingSpinner();
			});
		}
	}

	// Token: 0x0600265E RID: 9822 RVA: 0x000E5A10 File Offset: 0x000E3C10
	public void SendInvitation(Id playerID)
	{
		if (this.CanInvite && this.EligibleForInvitation(playerID))
		{
			if (this.InvitationStartedEvent != null)
			{
				this.InvitationStartedEvent();
			}
			this._inviteLock = true;
			this._inviteRejections.Remove(playerID);
			SparxAPI.ShowLoadingSpinner();
			DungeonSetupManager.Instance.GetOrCreateGame(delegate
			{
				this._partyManager.AddInvitationByUid(playerID, this.PartyName);
				this._inviteLock = false;
				SparxAPI.HideLoadingSpinner();
			});
		}
	}

	// Token: 0x0600265F RID: 9823 RVA: 0x000E5A98 File Offset: 0x000E3C98
	public void CancelInvitation(Id inviteeID)
	{
		this._partyManager.CancelInvitation(inviteeID);
	}

	// Token: 0x06002660 RID: 9824 RVA: 0x000E5AA8 File Offset: 0x000E3CA8
	public void AcceptInvitation(PartyInvitationData invitation)
	{
		if (GameStateManager.Instance.State == eGameState.Overworld || GameStateManager.Instance.State == eGameState.Town || (GameStateManager.Instance.State == eGameState.SpiritRealm && !UIWindowingSystem.Instance.IsLocked))
		{
			this._partyManager.AcceptInvitation(invitation.PartyId);
			UIWindowingSystem.Instance.CloseWindowsExcept(new Type[]
			{
				typeof(SpiritRealmUIController),
				typeof(LoadingLogic),
				typeof(ChatTabUI)
			}, true);
			SparxAPI.ShowLoadingSpinner();
			DungeonSetupManager.Instance.JoinGame(invitation.PartyId, delegate
			{
				SparxAPI.HideLoadingSpinner();
				DebugSystem.Log("JoinGame completed", LogType.Log);
			});
		}
		else
		{
			this.RefuseInvitation(invitation, "ID_UI_PARTYINVITATION_BUSY");
			DebugSystem.Log(string.Concat(new object[]
			{
				"Not accepting invvitation state=",
				GameStateManager.Instance.State,
				" locked=",
				UIWindowingSystem.Instance.IsLocked
			}), LogType.Log);
		}
	}

	// Token: 0x06002661 RID: 9825 RVA: 0x000E5BC8 File Offset: 0x000E3DC8
	public void RefuseInvitation(PartyInvitationData invitation, string reason)
	{
		this._partyManager.RejectInvitation(invitation.PartyId, reason, new EB.Action<bool>(this.OnRejectInvitationResult));
	}

	// Token: 0x06002662 RID: 9826 RVA: 0x000E5BE8 File Offset: 0x000E3DE8
	public void UpdatePartyInfo()
	{
		this._partyManager.GetInfo();
	}

	// Token: 0x06002663 RID: 9827 RVA: 0x000E5BF8 File Offset: 0x000E3DF8
	public void CreateParty()
	{
		this._partyManager.Create();
	}

	// Token: 0x06002664 RID: 9828 RVA: 0x000E5C08 File Offset: 0x000E3E08
	public int FindPlaceInParty(Id playerId)
	{
		List<PartyMemberData> partyMembers = PartyHandler.PartyMembers;
		if (partyMembers != null)
		{
			PartyMemberData item = partyMembers.Find((PartyMemberData player) => player.UserId == playerId);
			return partyMembers.IndexOf(item);
		}
		return -1;
	}

	// Token: 0x06002665 RID: 9829 RVA: 0x000E5C4C File Offset: 0x000E3E4C
	public bool TryGetRejectionReason(Id playerID, out string reason)
	{
		reason = string.Empty;
		if (this._inviteRejections.ContainsKey(playerID))
		{
			PartyHandler.PartyRejectionInfo partyRejectionInfo = this._inviteRejections[playerID];
			if (partyRejectionInfo.age < 60.0)
			{
				reason = partyRejectionInfo.reason;
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002666 RID: 9830 RVA: 0x000E5CA0 File Offset: 0x000E3EA0
	public void KickMember(Id playerId)
	{
		if (this._partyManager != null)
		{
			this._partyManager.Kick(playerId);
		}
		if (this.KickMemberEvent != null)
		{
			this.KickMemberEvent(playerId);
		}
	}

	// Token: 0x06002667 RID: 9831 RVA: 0x000E5CDC File Offset: 0x000E3EDC
	public void LeaveParty()
	{
		if (this._partyInfo != null && Hub.Instance.LoginManager.LocalUserId == this._partyInfo.LeaderUserId && this._partyInfo.MemberCount > 0)
		{
			foreach (PartyMemberData partyMemberData in PartyHandler.PartyMembers)
			{
				if (partyMemberData.UserId != Hub.Instance.LoginManager.LocalUserId)
				{
					this._partyManager.AssignLeader(partyMemberData.UserId);
					break;
				}
			}
		}
		this._partyManager.Leave();
		this._leavingParty = true;
	}

	// Token: 0x06002668 RID: 9832 RVA: 0x000E5DC4 File Offset: 0x000E3FC4
	public void ClearInvitations()
	{
		List<ToastDialogueController> list = new List<ToastDialogueController>();
		list.AddRange(this.invitationWindows.Values);
		foreach (ToastDialogueController toastDialogueController in list)
		{
			toastDialogueController.OnRefuse();
		}
	}

	// Token: 0x06002669 RID: 9833 RVA: 0x000E5E3C File Offset: 0x000E403C
	private void OnLogin()
	{
		this.UpdatePartyInfo();
	}

	// Token: 0x0600266A RID: 9834 RVA: 0x000E5E44 File Offset: 0x000E4044
	public static bool CanBeInvited(out string reason)
	{
		if (PartyHandler.NumberInParty > 1)
		{
			reason = "ID_UI_PARTYINVITATION_ALREADYINPARTY";
			return false;
		}
		if (!GlobalUIData.Instance.IsFTEFinished())
		{
			reason = "ID_UI_PARTYINVITATION_BUSY";
			return false;
		}
		if (!UIWindowingSystem.Instance.CanShowToast || UIWindowingSystem.Instance.IsLocked || (GameStateManager.Instance.State != eGameState.Overworld && GameStateManager.Instance.State != eGameState.Town && GameStateManager.Instance.State != eGameState.SpiritRealm))
		{
			reason = "ID_UI_PARTYINVITATION_BUSY";
			return false;
		}
		reason = string.Empty;
		return true;
	}

	// Token: 0x0600266B RID: 9835 RVA: 0x000E5EE0 File Offset: 0x000E40E0
	public static bool CanBeInvited()
	{
		string text;
		return PartyHandler.CanBeInvited(out text);
	}

	// Token: 0x0600266C RID: 9836 RVA: 0x000E5EF4 File Offset: 0x000E40F4
	private void OnInvited(PartyInvitationData invitation)
	{
		if (ProfileManager.Instance.IsPlayerMuted(invitation.InviterId) || Dialogue.IsConversationActive())
		{
			this.RefuseInvitation(invitation, "ID_UI_PARTYINVITATION_REFUSE");
			return;
		}
		string reason;
		if (!PartyHandler.CanBeInvited(out reason))
		{
			this.RefuseInvitation(invitation, reason);
		}
		else
		{
			if (this.invitationWindows.ContainsKey(invitation.PartyId))
			{
				return;
			}
			UIModalToastDialogueModel toasterModel = new UIModalToastDialogueModel();
			toasterModel.visualStyle = eModalVisualStyle.ToastDialogue;
			toasterModel.textTitle = "ID_UI_MODAL_PARTYINVITATION_TITLE";
			toasterModel.PreLocalizedTextBody = Localizer.Format("ID_UI_MODAL_PARTYINVITATION_BODY", new object[]
			{
				invitation.InviterCharacter
			});
			toasterModel.queued = true;
			toasterModel.buttons[eModalButtons.Decline].color = eButtonColor.Red;
			toasterModel.cancelNoButton = true;
			toasterModel.action = delegate(eModalButtons button)
			{
				bool accept = false;
				if (button == eModalButtons.MutePlayer)
				{
					ProfileManager.Instance.MutePlayer(invitation.InviterId);
				}
				else if (button == eModalButtons.Accept)
				{
					accept = true;
				}
				this.invitationWindows.Remove(invitation.PartyId);
				toasterModel.ModalWindowObj.GetComponent<ToastDialogueController>().RemoveWindow(false);
				if (accept)
				{
					if (PartyHandler.NumberInvitee > 0)
					{
						foreach (PartyInviteeData partyInviteeData in this._partyInfo.Invitations)
						{
							this.CancelInvitation(partyInviteeData.InviteeUserId);
						}
					}
					DungeonSetupManager.Instance.CleanUp(delegate
					{
						this.OnInvitedResult(accept, invitation);
					});
				}
				else
				{
					this.OnInvitedResult(accept, invitation);
				}
			};
			UIModalWindow uimodalWindow = toasterModel.CreateAndShow();
			if (uimodalWindow != null)
			{
				this.invitationWindows[invitation.PartyId] = uimodalWindow.GetComponent<ToastDialogueController>();
			}
			else
			{
				this.RefuseInvitation(invitation, "ID_UI_PARTYINVITATION_BUSY");
			}
		}
	}

	// Token: 0x0600266D RID: 9837 RVA: 0x000E607C File Offset: 0x000E427C
	private void OnInvitedResult(bool accepts, PartyInvitationData invitation)
	{
		if (accepts)
		{
			this.AcceptInvitation(invitation);
		}
		else
		{
			this.RefuseInvitation(invitation, "ID_UI_PARTYINVITATION_REFUSE");
		}
	}

	// Token: 0x0600266E RID: 9838 RVA: 0x000E609C File Offset: 0x000E429C
	private void OnInvitationCanceled(string partyId)
	{
		if (this.invitationWindows.ContainsKey(partyId))
		{
			this.invitationWindows[partyId].RemoveWindow(true);
			this.invitationWindows.Remove(partyId);
		}
	}

	// Token: 0x0600266F RID: 9839 RVA: 0x000E60DC File Offset: 0x000E42DC
	public void DisconnectParty()
	{
		if (this._partyInfo != null)
		{
			UnityEngine.Debug.LogWarning("Disconnect on first call ");
			this.LeaveParty();
		}
	}

	// Token: 0x06002670 RID: 9840 RVA: 0x000E60FC File Offset: 0x000E42FC
	private void OnPartyInfoUpdate(PartyInfoData data)
	{
		if (!this.IsConnected)
		{
			this.IsConnected = true;
		}
		PartyInfoData partyInfo = this._partyInfo;
		this._partyInfo = data;
		if (data != null)
		{
			if (data.InvitationRejectData != null)
			{
				if (!this._inviteRejections.ContainsKey(data.InvitationRejectData.PlayerId))
				{
					this._inviteRejections.Add(data.InvitationRejectData.PlayerId, new PartyHandler.PartyRejectionInfo());
				}
				this._inviteRejections[data.InvitationRejectData.PlayerId].reason = data.InvitationRejectData.Reason;
			}
			if (this.PartyInfoUpdatedEvent != null)
			{
				this.PartyInfoUpdatedEvent(PartyHandler.PartyLeader, PartyHandler.PartyMembers, data.Invitations);
			}
		}
		else if (this.PartyInfoUpdatedEvent != null)
		{
			this.PartyInfoUpdatedEvent(Id.Null, null, null);
		}
		if (data != null)
		{
			if (partyInfo == null)
			{
				if (this._leavingParty)
				{
					this._leavingParty = false;
				}
			}
			else
			{
				List<PartyMemberData> members = partyInfo.Members;
				List<PartyMemberData> partyMembers = PartyHandler.PartyMembers;
				foreach (PartyMemberData partyMemberData in partyMembers)
				{
					PartyMemberData partyMemberData2 = null;
					foreach (PartyMemberData partyMemberData3 in members)
					{
						if (partyMemberData3 == partyMemberData)
						{
							partyMemberData2 = partyMemberData3;
							break;
						}
					}
					if (partyMemberData2 != null)
					{
						members.Remove(partyMemberData2);
					}
				}
			}
		}
		else if (this._leavingParty)
		{
			this._leavingParty = false;
		}
		Id localUserId = Hub.Instance.LoginManager.LocalUserId;
		bool flag = PartyHandler.PartyContainsPlayer(partyInfo, localUserId);
		bool flag2 = PartyHandler.PartyContainsPlayer(this._partyInfo, localUserId);
		if (!flag && flag2)
		{
			if (this.JoinedPartyEvent != null)
			{
				this.JoinedPartyEvent(this._partyInfo);
			}
		}
		else if (flag && !flag2)
		{
			if (this.LeftPartyEvent != null)
			{
				this.LeftPartyEvent(partyInfo);
			}
		}
		else if (flag && flag2 && partyInfo.PartyId != this._partyInfo.PartyId)
		{
			if (this.LeftPartyEvent != null)
			{
				this.LeftPartyEvent(partyInfo);
			}
			if (this.JoinedPartyEvent != null)
			{
				this.JoinedPartyEvent(this._partyInfo);
			}
		}
	}

	// Token: 0x06002671 RID: 9841 RVA: 0x000E63C4 File Offset: 0x000E45C4
	private static bool PartyContainsPlayer(PartyInfoData partyInfo, Id userId)
	{
		if (partyInfo == null)
		{
			return false;
		}
		foreach (PartyMemberData partyMemberData in partyInfo.Members)
		{
			if (partyMemberData.UserId == userId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002672 RID: 9842 RVA: 0x000E6448 File Offset: 0x000E4648
	public bool EligibleForInvitation(string playerName)
	{
		if (this._partyInfo == null)
		{
			return true;
		}
		foreach (PartyMemberData partyMemberData in this._partyInfo.Members)
		{
			if (partyMemberData.Name == playerName)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002673 RID: 9843 RVA: 0x000E64D4 File Offset: 0x000E46D4
	public bool EligibleForInvitation(Id playerId)
	{
		if (PartyHandler.PartyContainsPlayer(this._partyInfo, playerId))
		{
			return false;
		}
		if (this._partyInfo != null && this._partyInfo.Invitations != null)
		{
			foreach (PartyInviteeData partyInviteeData in this._partyInfo.Invitations)
			{
				if (partyInviteeData.InviteeUserId == playerId)
				{
					return false;
				}
			}
		}
		return TrackedProxyPlayerManager.Instance == null || TrackedProxyPlayerManager.Instance.CanBeInvited(playerId);
	}

	// Token: 0x06002674 RID: 9844 RVA: 0x000E6598 File Offset: 0x000E4798
	private void OnRejectInvitationResult(bool success)
	{
		this._partyManager.GetInfo();
	}

	// Token: 0x040030F7 RID: 12535
	private static PartyHandler _instance;

	// Token: 0x040030F8 RID: 12536
	private bool _inviteLock;

	// Token: 0x040030F9 RID: 12537
	private Dictionary<Id, PartyHandler.PartyRejectionInfo> _inviteRejections = new Dictionary<Id, PartyHandler.PartyRejectionInfo>();

	// Token: 0x040030FA RID: 12538
	private PartyManager _partyManager;

	// Token: 0x040030FB RID: 12539
	private bool _leavingParty;

	// Token: 0x040030FC RID: 12540
	private PartyInfoData _partyInfo;

	// Token: 0x040030FD RID: 12541
	private Dictionary<string, ToastDialogueController> invitationWindows = new Dictionary<string, ToastDialogueController>();

	// Token: 0x0200049A RID: 1178
	private class PartyRejectionInfo
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x000E65C4 File Offset: 0x000E47C4
		// (set) Token: 0x06002678 RID: 9848 RVA: 0x000E65CC File Offset: 0x000E47CC
		public string reason
		{
			get
			{
				return this._reason;
			}
			set
			{
				this._reason = value;
				this.timestamp = DateTime.Now;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06002679 RID: 9849 RVA: 0x000E65E0 File Offset: 0x000E47E0
		public double age
		{
			get
			{
				return (DateTime.Now - this.timestamp).TotalSeconds;
			}
		}

		// Token: 0x04003105 RID: 12549
		private string _reason;

		// Token: 0x04003106 RID: 12550
		private DateTime timestamp;
	}

	// Token: 0x02000B82 RID: 2946
	// (Invoke) Token: 0x06005944 RID: 22852
	public delegate void PartyInfoUpdatedHandler(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees);
}
