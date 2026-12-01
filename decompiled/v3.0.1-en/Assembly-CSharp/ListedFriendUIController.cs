using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009FA RID: 2554
public class ListedFriendUIController : MonoBehaviour
{
	// Token: 0x06004DD3 RID: 19923 RVA: 0x0019012C File Offset: 0x0018E32C
	public void OnEnable()
	{
		PartyHandler.Instance.PartyInfoUpdatedEvent += this.OnPartyUpdate;
		PartyHandler.Instance.InvitationStartedEvent += this.OnInvitationStarted;
		MultiplayerSession.PlayerReadyStateUpdatedEvent += this.UpdateReadyState;
		this._menuHandler = base.GetComponent<ContextMenuHandler>();
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x00190184 File Offset: 0x0018E384
	public void OnDisable()
	{
		PartyHandler.Instance.PartyInfoUpdatedEvent -= this.OnPartyUpdate;
		PartyHandler.Instance.InvitationStartedEvent -= this.OnInvitationStarted;
		MultiplayerSession.PlayerReadyStateUpdatedEvent -= this.UpdateReadyState;
		TrackedProxyPlayerManager.Instance.UnregisterForBasicInfoUpdates(this._playerID, new Action(this.RefreshUI));
	}

	// Token: 0x06004DD5 RID: 19925 RVA: 0x001901EC File Offset: 0x0018E3EC
	public void SetFriendUI(FriendsListEntryData entry)
	{
		if (this._playerID != entry.Id)
		{
			TrackedProxyPlayerManager.Instance.UnregisterForBasicInfoUpdates(this._playerID, new Action(this.RefreshUI));
		}
		TrackedProxyPlayerManager.Instance.RegisterForBasicInfoUpdates(entry.Id, new Action(this.RefreshUI));
		ContextMenuController.eContextMenuMode mode = (!entry.IsFriend) ? ContextMenuController.eContextMenuMode.FriendRequestListMenu : ContextMenuController.eContextMenuMode.FriendsListMenu;
		this._menuHandler.SetPlayerInfo(mode, new ContextMenuController.PlayerInfo(entry.Id, entry.Username, entry.GuildId));
		this._playerID = entry.Id;
		this._heroName.LiteralText = entry.Username;
		if (entry.Level != 0)
		{
			this._heroLevel.LiteralText = entry.Level.ToString();
		}
		else
		{
			this.heroLevelContainer.SetActive(false);
		}
		if (!string.IsNullOrEmpty(entry.CharacterName))
		{
			this._guildName.gameObject.SetActive(true);
			this._guildName.LiteralText = entry.CharacterName;
		}
		else
		{
			this._guildName.gameObject.SetActive(false);
		}
		if (!string.IsNullOrEmpty(entry.GuildId))
		{
			this.emblem.SetGuildId(entry.GuildId);
			this.emblem.SetEmblem(new GuildEmblem(entry.GuildEmblem));
		}
		else
		{
			this.emblem.gameObject.SetActive(false);
		}
		this._status.enabled = true;
		this.RefreshUI();
	}

	// Token: 0x06004DD6 RID: 19926 RVA: 0x00190388 File Offset: 0x0018E588
	private void RefreshUI()
	{
		this._isFriend = this.CheckIfFriend(this._playerID);
		this._isPending = this.CheckIfPending(this._playerID);
		this._isReceivedRequest = this.CheckIfReceivedRequest(this._playerID);
		this._isPartyMember = this.CheckIfPartyMember(this._playerID);
		this._isInvitee = this.CheckIfInvitee(this._playerID);
		string empty = string.Empty;
		this._hasRejected = this.TryGetRejection(this._playerID, out empty);
		this.SetAvailableUI();
		this._iconLogic.SetPlayerID(this._playerID);
		this._invitedIcon.SetActive(false);
		this._blockedIconBlue.SetActive(false);
		this._blockedIconRed.SetActive(false);
		this._readyIcon.SetActive(false);
		this._notReadyIcon.SetActive(false);
		this._declinedIcon.SetActive(false);
		this._status.enabled = true;
		if (this._hasRejected)
		{
			this._declinedIcon.SetActive(true);
			this._status.text = empty;
			this._status.color = Color.red;
		}
		else if (this._isInvitee)
		{
			this._invitedIcon.SetActive(true);
			this._status.text = "ID_UI_INVITE_SENT";
			this._status.color = Color.red;
		}
		else if (this._isPartyMember)
		{
			MultiplayerSession.eReadyState playerReadyState = MultiplayerSession.GetPlayerReadyState(this._playerID);
			if (playerReadyState == MultiplayerSession.eReadyState.Ready)
			{
				this._readyIcon.SetActive(true);
				this._status.text = "ID_UI_READY";
				this._status.color = Color.green;
			}
			else
			{
				this._notReadyIcon.SetActive(true);
				this._status.text = "ID_UI_INVITE_ACCEPTED";
				this._status.color = Color.green;
			}
		}
		else if (this._isReceivedRequest)
		{
			this._status.text = "ID_UI_FRIEND_REQUEST";
			this._status.color = Color.red;
		}
		else if ((this._isFriend && TrackedProxyPlayerManager.Instance.IsFriendOnline(this._playerID)) || TrackedProxyPlayerManager.Instance.IsInOverworld(this._playerID))
		{
			this._status.text = "ID_UI_ONLINE";
			this._status.color = Color.green;
		}
		else
		{
			this._status.enabled = false;
		}
	}

	// Token: 0x06004DD7 RID: 19927 RVA: 0x00190600 File Offset: 0x0018E800
	private void OnPartyUpdate(Id leader, List<PartyMemberData> members, List<PartyInviteeData> invitees)
	{
		this.RefreshUI();
	}

	// Token: 0x06004DD8 RID: 19928 RVA: 0x00190608 File Offset: 0x0018E808
	private void UpdateReadyState()
	{
		if (this._isPartyMember)
		{
			this.RefreshUI();
		}
	}

	// Token: 0x06004DD9 RID: 19929 RVA: 0x0019061C File Offset: 0x0018E81C
	private void SetAvailableUI()
	{
		switch (FriendsListUIController.instance.CurrentStatus)
		{
		case FriendsListUIController.eFriendListStatus.ExistFriends:
		case FriendsListUIController.eFriendListStatus.SearchResult:
			if (this._isPending)
			{
				this._relateBtnLabel.text = "ID_UI_PENDING";
				this.AllowRelateButton(false);
			}
			else
			{
				this.AllowRelateButton(true);
				this._relateBtnLabel.text = ((!this._isFriend) ? "ID_UI_ADD" : "ID_UI_REMOVE");
				if (this.hasColoredButtonSprites)
				{
					GameUtils.UpdateImageButtonSprite(this._relateBtn, (!this._isFriend) ? "Blue" : "Red");
				}
			}
			this.AllowAcceptAndDeclineBtn(this._isReceivedRequest);
			break;
		case FriendsListUIController.eFriendListStatus.PartyInvite:
			if (this._isPartyMember)
			{
				this.AllowRelateButton(true);
				this._relateBtnLabel.text = "ID_UI_REMOVE";
				if (this.hasColoredButtonSprites)
				{
					GameUtils.UpdateImageButtonSprite(this._relateBtn, "Red");
				}
			}
			else if (this._isInvitee)
			{
				this.AllowRelateButton(true);
				this._relateBtnLabel.text = "ID_UI_CANCEL";
				if (this.hasColoredButtonSprites)
				{
					GameUtils.UpdateImageButtonSprite(this._relateBtn, "Red");
				}
			}
			else
			{
				this._relateBtnLabel.text = "ID_UI_INVITE";
				if (this.hasColoredButtonSprites)
				{
					GameUtils.UpdateImageButtonSprite(this._relateBtn, "Blue");
				}
				this.AllowRelateButton(PartyHandler.Instance.CanInvite && PartyHandler.Instance.EligibleForInvitation(this._playerID));
			}
			this._relateBtn.SetActive(true);
			break;
		}
	}

	// Token: 0x06004DDA RID: 19930 RVA: 0x001907C8 File Offset: 0x0018E9C8
	private bool CheckIfFriend(Id playerID)
	{
		return TrackedProxyPlayerManager.Instance.IsFriend(playerID);
	}

	// Token: 0x06004DDB RID: 19931 RVA: 0x001907D8 File Offset: 0x0018E9D8
	private bool CheckIfPending(Id playerID)
	{
		return BasicInfoHandler.Instance.IsPendingFriend(playerID);
	}

	// Token: 0x06004DDC RID: 19932 RVA: 0x001907E8 File Offset: 0x0018E9E8
	private bool CheckIfReceivedRequest(Id playerID)
	{
		return BasicInfoHandler.Instance.IsReceivedPendingFriend(playerID);
	}

	// Token: 0x06004DDD RID: 19933 RVA: 0x001907F8 File Offset: 0x0018E9F8
	private bool CheckIfPartyMember(Id playerID)
	{
		return PartyHandler.IsInParty && PartyHandler.Instance.FindPlaceInParty(playerID) >= 0;
	}

	// Token: 0x06004DDE RID: 19934 RVA: 0x00190818 File Offset: 0x0018EA18
	private bool CheckIfInvitee(Id playerID)
	{
		if (PartyHandler.IsInParty)
		{
			foreach (PartyInviteeData partyInviteeData in PartyHandler.Invitees)
			{
				if (partyInviteeData.InviteeUserId == playerID)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x06004DDF RID: 19935 RVA: 0x0019089C File Offset: 0x0018EA9C
	private bool TryGetRejection(Id playerID, out string reason)
	{
		reason = string.Empty;
		return PartyHandler.IsInParty && PartyHandler.Instance.TryGetRejectionReason(playerID, out reason);
	}

	// Token: 0x06004DE0 RID: 19936 RVA: 0x001908C0 File Offset: 0x0018EAC0
	public void OnRelateBtnClick()
	{
		switch (FriendsListUIController.instance.CurrentStatus)
		{
		case FriendsListUIController.eFriendListStatus.ExistFriends:
		case FriendsListUIController.eFriendListStatus.SearchResult:
			if (this._isFriend)
			{
				BasicInfoHandler.Instance.OnRemoveFriend(this._playerID);
			}
			else
			{
				BasicInfoHandler.Instance.SendFriendRequest(this._playerID);
			}
			break;
		case FriendsListUIController.eFriendListStatus.PartyInvite:
			if (this._isInvitee)
			{
				this.CancelInvitation();
			}
			else if (this._isPartyMember)
			{
				this.RemoveFromPartyInvitation();
			}
			else
			{
				this.SendPartyInvitation();
			}
			break;
		}
		this.AllowRelateButton(false);
	}

	// Token: 0x06004DE1 RID: 19937 RVA: 0x00190964 File Offset: 0x0018EB64
	private void SendPartyInvitation()
	{
		PartyHandler.Instance.SendInvitation(this._playerID);
	}

	// Token: 0x06004DE2 RID: 19938 RVA: 0x00190978 File Offset: 0x0018EB78
	private void RemoveFromPartyInvitation()
	{
		if (PartyHandler.IsInParty)
		{
			PartyHandler.Instance.KickMember(this._playerID);
		}
	}

	// Token: 0x06004DE3 RID: 19939 RVA: 0x00190994 File Offset: 0x0018EB94
	private void CancelInvitation()
	{
		if (PartyHandler.IsInParty)
		{
			PartyHandler.Instance.CancelInvitation(this._playerID);
		}
	}

	// Token: 0x06004DE4 RID: 19940 RVA: 0x001909B0 File Offset: 0x0018EBB0
	private void OnInvitationStarted()
	{
		if (FriendsListUIController.instance.CurrentStatus == FriendsListUIController.eFriendListStatus.PartyInvite)
		{
			this.AllowRelateButton(false);
		}
	}

	// Token: 0x06004DE5 RID: 19941 RVA: 0x001909CC File Offset: 0x0018EBCC
	private void AllowRelateButton(bool flag)
	{
		this._relateBtn.GetComponent<UIButton>().isEnabled = flag;
		this._relateClickBlocker.SetActive(!flag);
	}

	// Token: 0x06004DE6 RID: 19942 RVA: 0x001909FC File Offset: 0x0018EBFC
	private void AllowAcceptAndDeclineBtn(bool flag)
	{
		this._addFriendBtn.SetActive(flag);
		this._declineFriendBtn.SetActive(flag);
	}

	// Token: 0x06004DE7 RID: 19943 RVA: 0x00190A18 File Offset: 0x0018EC18
	public void OnAcceptRequestBtnClick()
	{
		BasicInfoHandler.Instance.OnAcceptRequest(this._playerID);
		this._addFriendBtn.GetComponent<UIButton>().isEnabled = false;
		this._declineFriendBtn.GetComponent<UIButton>().isEnabled = false;
	}

	// Token: 0x06004DE8 RID: 19944 RVA: 0x00190A58 File Offset: 0x0018EC58
	public void OnRejectRequestBtnClick()
	{
		BasicInfoHandler.Instance.OnRejectRequest(this._playerID);
		this._addFriendBtn.GetComponent<UIButton>().isEnabled = false;
		this._declineFriendBtn.GetComponent<UIButton>().isEnabled = false;
	}

	// Token: 0x04005223 RID: 21027
	public UILabel _heroLevel;

	// Token: 0x04005224 RID: 21028
	public GameObject heroLevelContainer;

	// Token: 0x04005225 RID: 21029
	public UILabel _heroName;

	// Token: 0x04005226 RID: 21030
	public UILabel _guildName;

	// Token: 0x04005227 RID: 21031
	public UILabel _status;

	// Token: 0x04005228 RID: 21032
	public PlayerIconLogic _iconLogic;

	// Token: 0x04005229 RID: 21033
	public GuildEmblemUIController emblem;

	// Token: 0x0400522A RID: 21034
	public GameObject _invitedIcon;

	// Token: 0x0400522B RID: 21035
	public GameObject _blockedIconRed;

	// Token: 0x0400522C RID: 21036
	public GameObject _blockedIconBlue;

	// Token: 0x0400522D RID: 21037
	public GameObject _readyIcon;

	// Token: 0x0400522E RID: 21038
	public GameObject _declinedIcon;

	// Token: 0x0400522F RID: 21039
	public GameObject _notReadyIcon;

	// Token: 0x04005230 RID: 21040
	public GameObject _relateBtn;

	// Token: 0x04005231 RID: 21041
	public UILabel _relateBtnLabel;

	// Token: 0x04005232 RID: 21042
	public GameObject _relateClickBlocker;

	// Token: 0x04005233 RID: 21043
	public GameObject _addFriendBtn;

	// Token: 0x04005234 RID: 21044
	public GameObject _declineFriendBtn;

	// Token: 0x04005235 RID: 21045
	public GameObject _expandContainer;

	// Token: 0x04005236 RID: 21046
	public bool hasColoredButtonSprites = true;

	// Token: 0x04005237 RID: 21047
	private bool _isExpand;

	// Token: 0x04005238 RID: 21048
	private bool _isFriend;

	// Token: 0x04005239 RID: 21049
	private bool _isPending;

	// Token: 0x0400523A RID: 21050
	private bool _isReceivedRequest;

	// Token: 0x0400523B RID: 21051
	private bool _isOnline;

	// Token: 0x0400523C RID: 21052
	private bool _isPartyMember;

	// Token: 0x0400523D RID: 21053
	private bool _isInvitee;

	// Token: 0x0400523E RID: 21054
	private bool _hasRejected;

	// Token: 0x0400523F RID: 21055
	private Id _playerID;

	// Token: 0x04005240 RID: 21056
	private ContextMenuHandler _menuHandler;
}
