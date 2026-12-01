using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000490 RID: 1168
public class BasicInfoHandler
{
	// Token: 0x060025A6 RID: 9638 RVA: 0x000E328C File Offset: 0x000E148C
	private BasicInfoHandler()
	{
		this._friendsManager = Hub.Instance.GetManager<FriendsManager>();
		FriendsManager friendsManager = this._friendsManager;
		friendsManager.OnFriendRequestReceivedUpdate = (EB.Action<FriendInfoData, string>)Delegate.Combine(friendsManager.OnFriendRequestReceivedUpdate, new EB.Action<FriendInfoData, string>(this.OnFriendRequestReceivedUpdate));
		FriendsManager friendsManager2 = this._friendsManager;
		friendsManager2.OnFriendRequestAcceptedUpdate = (EB.Action<FriendInfoData, bool>)Delegate.Combine(friendsManager2.OnFriendRequestAcceptedUpdate, new EB.Action<FriendInfoData, bool>(this.OnFriendRequestAcceptedUpdate));
		FriendsManager friendsManager3 = this._friendsManager;
		friendsManager3.OnFriendRequestRejectedUpdate = (EB.Action<FriendInfoData, bool>)Delegate.Combine(friendsManager3.OnFriendRequestRejectedUpdate, new EB.Action<FriendInfoData, bool>(this.OnFriendRequestRejectedUpdate));
		FriendsManager friendsManager4 = this._friendsManager;
		friendsManager4.OnFriendRequestCancelledUpdate = (EB.Action<FriendInfoData, bool>)Delegate.Combine(friendsManager4.OnFriendRequestCancelledUpdate, new EB.Action<FriendInfoData, bool>(this.OnFriendRequestCancelledUpdate));
		FriendsManager friendsManager5 = this._friendsManager;
		friendsManager5.OnFriendRemovedUpdate = (EB.Action<FriendInfoData, bool>)Delegate.Combine(friendsManager5.OnFriendRemovedUpdate, new EB.Action<FriendInfoData, bool>(this.OnFriendRemovedUpdate));
		FriendsManager friendsManager6 = this._friendsManager;
		friendsManager6.OnMutualFriendsListUpdate = (EB.Action<Dictionary<Id, FriendInfoData>>)Delegate.Combine(friendsManager6.OnMutualFriendsListUpdate, new EB.Action<Dictionary<Id, FriendInfoData>>(this.OnMutualFriendsListUpdate));
		FriendsManager friendsManager7 = this._friendsManager;
		friendsManager7.OnSentFriendsListUpdate = (EB.Action<Dictionary<Id, FriendInfoData>>)Delegate.Combine(friendsManager7.OnSentFriendsListUpdate, new EB.Action<Dictionary<Id, FriendInfoData>>(this.OnSentFriendsListUpdate));
		FriendsManager friendsManager8 = this._friendsManager;
		friendsManager8.OnReceivedFriendsListUpdate = (EB.Action<Dictionary<Id, FriendInfoData>>)Delegate.Combine(friendsManager8.OnReceivedFriendsListUpdate, new EB.Action<Dictionary<Id, FriendInfoData>>(this.OnReceivedFriendsListUpdate));
		FriendsManager friendsManager9 = this._friendsManager;
		friendsManager9.OnInvited = (EB.Action<FriendInvitationData>)Delegate.Combine(friendsManager9.OnInvited, new EB.Action<FriendInvitationData>(this.OnInvited));
		ProfileManager.Instance.onPlayerMuted += this.OnPlayerMuted;
		PlayerStatusManager manager = Hub.Instance.GetManager<PlayerStatusManager>();
		manager.OnPlayerOnlineStatusUpdate = (EB.Action<Id>)Delegate.Combine(manager.OnPlayerOnlineStatusUpdate, new EB.Action<Id>(this.OnPlayerStatusUpdate));
		PushManager manager2 = Hub.Instance.GetManager<PushManager>();
		manager2.OnConnected = (EB.Action)Delegate.Combine(manager2.OnConnected, new EB.Action(this.OnConnected));
		PushManager manager3 = Hub.Instance.GetManager<PushManager>();
		manager3.OnDisconnected = (EB.Action)Delegate.Combine(manager3.OnDisconnected, new EB.Action(this.OnDisconnected));
		EventManager.instance.AddListener<OnCharacterOpenedEvent>(new EventManager.EventDelegate<OnCharacterOpenedEvent>(this.OnCharacterOpened), 0);
		ProxyPlayerManager manager4 = Hub.Instance.GetManager<ProxyPlayerManager>();
		manager4.OnBasicPlayerAttributesUpdate = (EB.Action<Id, Hashtable>)Delegate.Remove(manager4.OnBasicPlayerAttributesUpdate, new EB.Action<Id, Hashtable>(this.OnBasicPlayerAttributesUpdate));
		ProxyPlayerManager manager5 = Hub.Instance.GetManager<ProxyPlayerManager>();
		manager5.OnBasicPlayerAttributesUpdate = (EB.Action<Id, Hashtable>)Delegate.Combine(manager5.OnBasicPlayerAttributesUpdate, new EB.Action<Id, Hashtable>(this.OnBasicPlayerAttributesUpdate));
		ProxyPlayerManager manager6 = Hub.Instance.GetManager<ProxyPlayerManager>();
		manager6.OnPullBasicPlayerAttributes = (EB.Action<List<Id>>)Delegate.Remove(manager6.OnPullBasicPlayerAttributes, new EB.Action<List<Id>>(this.OnPullBasicPlayerAttributes));
		ProxyPlayerManager manager7 = Hub.Instance.GetManager<ProxyPlayerManager>();
		manager7.OnPullBasicPlayerAttributes = (EB.Action<List<Id>>)Delegate.Combine(manager7.OnPullBasicPlayerAttributes, new EB.Action<List<Id>>(this.OnPullBasicPlayerAttributes));
		GuildManager manager8 = Hub.Instance.GetManager<GuildManager>();
		manager8.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(manager8.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
		GuildManager manager9 = Hub.Instance.GetManager<GuildManager>();
		manager9.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(manager9.OnGuildInfoUpdate, new EB.Action<GuildData>(this.OnGuildInfoUpdate));
		this.InitializeNonCharacterInfo(this._completeBasicInfo);
	}

	// Token: 0x060025A7 RID: 9639 RVA: 0x000E3604 File Offset: 0x000E1804
	private static BasicInfoHandler.eFriendsListType ParseFriendsListType(string data)
	{
		BasicInfoHandler.eFriendsListType result = BasicInfoHandler.eFriendsListType.Received;
		switch (data)
		{
		case "mutual":
			return BasicInfoHandler.eFriendsListType.Mutual;
		case "sent":
			return BasicInfoHandler.eFriendsListType.Sent;
		case "received":
			return BasicInfoHandler.eFriendsListType.Received;
		}
		UnityEngine.Debug.LogError("Invalid string for eFriendsListType: " + data);
		return result;
	}

	// Token: 0x17000533 RID: 1331
	// (get) Token: 0x060025A8 RID: 9640 RVA: 0x000E36AC File Offset: 0x000E18AC
	public Dictionary<Id, FriendInfoData> receivedFriends
	{
		get
		{
			return this._receivedFriends;
		}
	}

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x060025A9 RID: 9641 RVA: 0x000E36B4 File Offset: 0x000E18B4
	public static BasicInfoHandler Instance
	{
		get
		{
			return BasicInfoHandler._instance;
		}
	}

	// Token: 0x060025AA RID: 9642 RVA: 0x000E36BC File Offset: 0x000E18BC
	public static void Create()
	{
		if (BasicInfoHandler._instance == null)
		{
			BasicInfoHandler._instance = new BasicInfoHandler();
		}
	}

	// Token: 0x060025AB RID: 9643 RVA: 0x000E36D4 File Offset: 0x000E18D4
	public void OnEnter()
	{
		this._isInDungeonOrOverworld = true;
		this.Connect();
		if (!this._sendBasicDataCoroutineIsRunning)
		{
			Coroutines.Run(this.SendBasicData());
		}
		if (!this._checkForPlayerTimeoutsCoroutineIsRunning)
		{
			Coroutines.Run(this.CheckForPlayerTimeouts());
		}
	}

	// Token: 0x060025AC RID: 9644 RVA: 0x000E371C File Offset: 0x000E191C
	public static void OnExit()
	{
		if (BasicInfoHandler._instance != null)
		{
			BasicInfoHandler._instance._isInDungeonOrOverworld = false;
		}
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x000E3734 File Offset: 0x000E1934
	public void OnConnected()
	{
		this.Connect();
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x000E373C File Offset: 0x000E193C
	public void OnDisconnected()
	{
		this._connected = false;
	}

	// Token: 0x060025AF RID: 9647 RVA: 0x000E3748 File Offset: 0x000E1948
	public bool IsPendingFriend(Id playerId)
	{
		return this._sentFriends.ContainsKey(playerId);
	}

	// Token: 0x060025B0 RID: 9648 RVA: 0x000E3758 File Offset: 0x000E1958
	public bool IsReceivedPendingFriend(Id playerId)
	{
		return this._receivedFriends.ContainsKey(playerId);
	}

	// Token: 0x060025B1 RID: 9649 RVA: 0x000E3768 File Offset: 0x000E1968
	public void SendFriendRequest(Id friendID)
	{
		if (this.IsPendingFriend(friendID))
		{
			this.OnCancelRequest(friendID);
		}
		this._friendsManager.RequestFriend(friendID);
		EventManager.instance.Raise(new FriendStatusChangedEvent(friendID, FriendStatusChangedEvent.eStatus.RequestSent));
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x000E37A8 File Offset: 0x000E19A8
	public void OnRemoveFriend(Id playerID)
	{
		this._friendsManager.RemoveFriend(playerID);
		EventManager.instance.Raise(new FriendStatusChangedEvent(playerID, FriendStatusChangedEvent.eStatus.NotAFriend));
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x000E37C8 File Offset: 0x000E19C8
	public void OnCancelRequest(Id playerID)
	{
		this._friendsManager.CancelFriendRequest(playerID);
		EventManager.instance.Raise(new FriendStatusChangedEvent(playerID, FriendStatusChangedEvent.eStatus.NotAFriend));
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x000E37E8 File Offset: 0x000E19E8
	public void OnAcceptRequest(Id playerID)
	{
		this._friendsManager.AcceptFriendRequest(playerID);
		EventManager.instance.Raise(new FriendStatusChangedEvent(playerID, FriendStatusChangedEvent.eStatus.Friend));
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x000E3808 File Offset: 0x000E1A08
	public void OnRejectRequest(Id playerID)
	{
		this._friendsManager.RejectFriendRequest(playerID);
		EventManager.instance.Raise(new FriendStatusChangedEvent(playerID, FriendStatusChangedEvent.eStatus.NotAFriend));
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x000E3828 File Offset: 0x000E1A28
	public void RequestBasicPlayerAttributes(Id playerId)
	{
		Hub.Instance.GetManager<ProxyPlayerManager>().RequestBasicPlayerAttributes(playerId);
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x000E383C File Offset: 0x000E1A3C
	public int GetPendingFriendRequestCount()
	{
		return this._receivedFriends.Count;
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x000E384C File Offset: 0x000E1A4C
	private void OnCharacterOpened(OnCharacterOpenedEvent evt)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (!this._hasCurrentCharacterBeenInitialized || this._currentCharacterId != currentCharacter.Id)
		{
			this._hasCurrentCharacterBeenInitialized = true;
			this._currentCharacterId = currentCharacter.Id;
			this._completeBasicInfo = new BasicProxyPlayerInfo();
			this._updatesToBasicInfo = new BasicProxyPlayerInfo();
			this.InitializeNonCharacterInfo(this._completeBasicInfo);
			this._completeBasicInfo.Stamina = currentCharacter.SparxCharacterData.Stamina;
			this._completeBasicInfo.Level = currentCharacter.GeneralRecord.level;
			this._completeBasicInfo.CanBeInvited = PartyHandler.CanBeInvited();
			this._updatesToBasicInfo.CopyData(this._completeBasicInfo.Data);
		}
		this.Connect();
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x000E3910 File Offset: 0x000E1B10
	private void InitializeNonCharacterInfo(BasicProxyPlayerInfo info)
	{
		info.IsOnline = true;
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (manager.CurrentGuild != null)
		{
			info.GuildID = manager.CurrentGuild.Id;
			info.GuildEmblem = manager.CurrentGuild.Emblem;
		}
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x000E395C File Offset: 0x000E1B5C
	private void Connect()
	{
		if (this._connected)
		{
			return;
		}
		if (Hub.Instance.GetManager<PushManager>().State != SubSystemState.Connected)
		{
			return;
		}
		this.UpdateFriendList();
		this._connected = true;
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x000E3998 File Offset: 0x000E1B98
	private void OnPullBasicPlayerAttributes(List<Id> vips)
	{
		Hub.Instance.GetManager<ProxyPlayerManager>().UpdateBasicPlayerAttributesVip(this._completeBasicInfo.Data, vips);
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x000E39C0 File Offset: 0x000E1BC0
	private IEnumerator SendBasicData()
	{
		this._sendBasicDataCoroutineIsRunning = true;
		WaitForSeconds wait = new WaitForSeconds(0.5f);
		while (this._isInDungeonOrOverworld)
		{
			CharacterRecord characterRecord = CharacterManager.Instance.CurrentCharacter;
			if (characterRecord != null)
			{
				if (this._completeBasicInfo.Stamina != characterRecord.SparxCharacterData.Stamina)
				{
					this._updatesToBasicInfo.Stamina = characterRecord.SparxCharacterData.Stamina;
				}
				if (this._completeBasicInfo.Level != characterRecord.GeneralRecord.level)
				{
					this._updatesToBasicInfo.Level = characterRecord.GeneralRecord.level;
				}
				if (this._completeBasicInfo.CanBeInvited != PartyHandler.CanBeInvited())
				{
					this._updatesToBasicInfo.CanBeInvited = PartyHandler.CanBeInvited();
				}
			}
			if (this._updatesToBasicInfo.Data.Count > 0 && this._connected)
			{
				this._completeBasicInfo.CopyData(this._updatesToBasicInfo.Data);
				Hub.Instance.GetManager<ProxyPlayerManager>().UpdateBasicPlayerAttributes(this._updatesToBasicInfo.Data);
				this._updatesToBasicInfo.Data.Clear();
			}
			yield return wait;
		}
		this._sendBasicDataCoroutineIsRunning = false;
		yield break;
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x000E39DC File Offset: 0x000E1BDC
	private void OnGuildInfoUpdate(GuildData guild)
	{
		if (guild != null)
		{
			this._updatesToBasicInfo.GuildID = guild.Id;
			this._updatesToBasicInfo.GuildEmblem = guild.Emblem;
		}
		else
		{
			this._updatesToBasicInfo.GuildID = string.Empty;
			this._updatesToBasicInfo.GuildEmblem = null;
		}
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x000E3A34 File Offset: 0x000E1C34
	private IEnumerator CheckForPlayerTimeouts()
	{
		this._checkForPlayerTimeoutsCoroutineIsRunning = true;
		float TimeoutCheckPeriod = 5f;
		WaitForSeconds wait = new WaitForSeconds(TimeoutCheckPeriod);
		while (this._isInDungeonOrOverworld)
		{
			TrackedProxyPlayerManager.Instance.ForEachFriend(delegate(BasicProxyPlayerInfo basicInfo)
			{
				if (UnityEngine.Time.time - basicInfo.LastUpdateTimestamp >= 20f)
				{
					this.SetFriendOnlineStatus(basicInfo, false);
				}
			});
			yield return wait;
		}
		this._checkForPlayerTimeoutsCoroutineIsRunning = false;
		yield break;
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x000E3A50 File Offset: 0x000E1C50
	private void OnBasicPlayerAttributesUpdate(Id playerId, Hashtable data)
	{
		BasicProxyPlayerInfo basicPlayerInfo = TrackedProxyPlayerManager.Instance.GetBasicPlayerInfo(playerId);
		if (basicPlayerInfo != null)
		{
			basicPlayerInfo.ApplyAndCopyData(data);
		}
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x000E3A78 File Offset: 0x000E1C78
	private void OnPlayerMuted(Id playerId)
	{
		if (TrackedProxyPlayerManager.Instance.IsFriend(playerId))
		{
			this._friendsManager.RemoveFriend(playerId);
		}
		if (this._receivedFriends.ContainsKey(playerId))
		{
			this._friendsManager.RejectFriendRequest(playerId);
		}
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x000E3AC0 File Offset: 0x000E1CC0
	private void OnPlayerStatusUpdate(Id id)
	{
		BasicProxyPlayerInfo basicPlayerInfo = TrackedProxyPlayerManager.Instance.GetBasicPlayerInfo(id);
		if (basicPlayerInfo != null && basicPlayerInfo.IsFriend)
		{
			basicPlayerInfo.LastUpdateTimestamp = UnityEngine.Time.time;
			this.SetFriendOnlineStatus(basicPlayerInfo, true);
		}
	}

	// Token: 0x060025C2 RID: 9666 RVA: 0x000E3B00 File Offset: 0x000E1D00
	private void SetFriendOnlineStatus(BasicProxyPlayerInfo player, bool nowOnline)
	{
		if (player.IsFriend)
		{
			bool isOnline = player.IsOnline;
			player.IsOnline = nowOnline;
			bool flag = isOnline != nowOnline;
			if (flag)
			{
				bool flag2 = !isOnline && nowOnline;
				if (flag2)
				{
					this.RequestBasicPlayerAttributes(player.PlayerId);
				}
				EventManager.instance.Raise(new FriendOnlineEvent(player.PlayerId));
			}
		}
	}

	// Token: 0x060025C3 RID: 9667 RVA: 0x000E3B68 File Offset: 0x000E1D68
	private void UpdateFriendList()
	{
		this._friendsManager.GetAllFriends();
	}

	// Token: 0x060025C4 RID: 9668 RVA: 0x000E3B78 File Offset: 0x000E1D78
	private void OnFriendRequestReceivedUpdate(FriendInfoData data, string status)
	{
		if (ProfileManager.Instance.IsPlayerMuted(data.PlayerId))
		{
			return;
		}
		BasicInfoHandler.eFriendsListType eFriendsListType = BasicInfoHandler.ParseFriendsListType(status);
		if (eFriendsListType == BasicInfoHandler.eFriendsListType.Mutual)
		{
			this.RemoveData(data, BasicInfoHandler.eFriendsListType.Received);
			this.RemoveData(data, BasicInfoHandler.eFriendsListType.Sent);
		}
		this.AddData(data, eFriendsListType);
		EventManager.instance.Raise(new FriendStatusChangedEvent(data.PlayerId, FriendStatusChangedEvent.eStatus.RequestReceived));
	}

	// Token: 0x060025C5 RID: 9669 RVA: 0x000E3BD8 File Offset: 0x000E1DD8
	private void OnFriendRequestAcceptedUpdate(FriendInfoData data, bool isCallback)
	{
		this.AddData(data, BasicInfoHandler.eFriendsListType.Mutual);
		this.RemoveData(data, (!isCallback) ? BasicInfoHandler.eFriendsListType.Sent : BasicInfoHandler.eFriendsListType.Received);
		EventManager.instance.Raise(new FriendStatusChangedEvent(data.PlayerId, FriendStatusChangedEvent.eStatus.Friend));
		EventManager.instance.Raise(new FriendsChangedEvent());
	}

	// Token: 0x060025C6 RID: 9670 RVA: 0x000E3C28 File Offset: 0x000E1E28
	private void OnFriendRequestRejectedUpdate(FriendInfoData data, bool isCallback)
	{
		this.RemoveData(data, (!isCallback) ? BasicInfoHandler.eFriendsListType.Sent : BasicInfoHandler.eFriendsListType.Received);
		EventManager.instance.Raise(new FriendStatusChangedEvent(data.PlayerId, FriendStatusChangedEvent.eStatus.NotAFriend));
		EventManager.instance.Raise(new FriendsChangedEvent());
	}

	// Token: 0x060025C7 RID: 9671 RVA: 0x000E3C70 File Offset: 0x000E1E70
	private void OnFriendRequestCancelledUpdate(FriendInfoData data, bool isCallback)
	{
		this.RemoveData(data, (!isCallback) ? BasicInfoHandler.eFriendsListType.Received : BasicInfoHandler.eFriendsListType.Sent);
		EventManager.instance.Raise(new FriendStatusChangedEvent(data.PlayerId, FriendStatusChangedEvent.eStatus.NotAFriend));
	}

	// Token: 0x060025C8 RID: 9672 RVA: 0x000E3CA8 File Offset: 0x000E1EA8
	private void OnFriendRemovedUpdate(FriendInfoData data, bool isCallback)
	{
		this.RemoveData(data, BasicInfoHandler.eFriendsListType.Mutual);
		EventManager.instance.Raise(new FriendsChangedEvent());
		EventManager.instance.Raise(new FriendOnlineEvent(data.PlayerId));
		EventManager.instance.Raise(new FriendStatusChangedEvent(data.PlayerId, FriendStatusChangedEvent.eStatus.NotAFriend));
	}

	// Token: 0x060025C9 RID: 9673 RVA: 0x000E3CF8 File Offset: 0x000E1EF8
	private void OnMutualFriendsListUpdate(Dictionary<Id, FriendInfoData> data)
	{
		this.SetData(data, BasicInfoHandler.eFriendsListType.Mutual);
		EventManager.instance.Raise(new FriendsChangedEvent());
	}

	// Token: 0x060025CA RID: 9674 RVA: 0x000E3D14 File Offset: 0x000E1F14
	private void OnSentFriendsListUpdate(Dictionary<Id, FriendInfoData> data)
	{
		this.SetData(data, BasicInfoHandler.eFriendsListType.Sent);
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x000E3D20 File Offset: 0x000E1F20
	private void OnReceivedFriendsListUpdate(Dictionary<Id, FriendInfoData> data)
	{
		this.SetData(data, BasicInfoHandler.eFriendsListType.Received);
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x000E3D2C File Offset: 0x000E1F2C
	private void OnInvited(FriendInvitationData invitation)
	{
		if (ProfileManager.Instance.IsPlayerMuted(invitation.inviterID))
		{
			this.OnRejectRequest(invitation.inviterID);
			return;
		}
		if (!this._invitations.Contains(invitation.inviterID))
		{
			this._invitations.Add(invitation.inviterID);
			EventManager.instance.Raise(new FriendStatusChangedEvent(invitation.inviterID, FriendStatusChangedEvent.eStatus.RequestReceived));
		}
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x000E3D98 File Offset: 0x000E1F98
	private void OnInvitedResult(bool accepts, Id playerId)
	{
		if (this == null)
		{
			return;
		}
		this._invitations.Remove(playerId);
		if (accepts)
		{
			this.OnAcceptRequest(playerId);
		}
		else
		{
			this.OnRejectRequest(playerId);
		}
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x000E3DC8 File Offset: 0x000E1FC8
	private void SetData(Dictionary<Id, FriendInfoData> data, BasicInfoHandler.eFriendsListType status)
	{
		switch (status)
		{
		case BasicInfoHandler.eFriendsListType.Mutual:
			this.SetFriendData(data);
			break;
		case BasicInfoHandler.eFriendsListType.Sent:
			this._sentFriends = data;
			break;
		case BasicInfoHandler.eFriendsListType.Received:
			this._receivedFriends = data;
			break;
		}
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x000E3E14 File Offset: 0x000E2014
	private void AddData(FriendInfoData addedFriendInfo, BasicInfoHandler.eFriendsListType status)
	{
		switch (status)
		{
		case BasicInfoHandler.eFriendsListType.Mutual:
			this.AddFriend(addedFriendInfo);
			break;
		case BasicInfoHandler.eFriendsListType.Sent:
			if (!this._sentFriends.ContainsKey(addedFriendInfo.PlayerId))
			{
				this._sentFriends.Add(addedFriendInfo.PlayerId, addedFriendInfo);
			}
			else
			{
				this._sentFriends[addedFriendInfo.PlayerId] = addedFriendInfo;
			}
			break;
		case BasicInfoHandler.eFriendsListType.Received:
			if (!this._receivedFriends.ContainsKey(addedFriendInfo.PlayerId))
			{
				this._receivedFriends.Add(addedFriendInfo.PlayerId, addedFriendInfo);
			}
			else
			{
				this._receivedFriends[addedFriendInfo.PlayerId] = addedFriendInfo;
			}
			break;
		}
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x000E3ED0 File Offset: 0x000E20D0
	private void RemoveData(FriendInfoData removedFriendInfo, BasicInfoHandler.eFriendsListType status)
	{
		switch (status)
		{
		case BasicInfoHandler.eFriendsListType.Mutual:
		{
			BasicProxyPlayerInfo basicPlayerInfo = TrackedProxyPlayerManager.Instance.GetBasicPlayerInfo(removedFriendInfo.PlayerId);
			if (basicPlayerInfo != null)
			{
				basicPlayerInfo.IsFriend = false;
				TrackedProxyPlayerManager.Instance.TryClearSingleUnusedProxyPlayer(removedFriendInfo.PlayerId);
			}
			break;
		}
		case BasicInfoHandler.eFriendsListType.Sent:
			if (this._sentFriends.ContainsKey(removedFriendInfo.PlayerId))
			{
				this._sentFriends.Remove(removedFriendInfo.PlayerId);
			}
			break;
		case BasicInfoHandler.eFriendsListType.Received:
			if (this._receivedFriends.ContainsKey(removedFriendInfo.PlayerId))
			{
				this._receivedFriends.Remove(removedFriendInfo.PlayerId);
			}
			break;
		}
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x000E3F84 File Offset: 0x000E2184
	private void SetFriendData(Dictionary<Id, FriendInfoData> newDataToTrack)
	{
		TrackedProxyPlayerManager.Instance.ForEachFriend(delegate(BasicProxyPlayerInfo basicInfo)
		{
			basicInfo.IsFriend = false;
		});
		foreach (KeyValuePair<Id, FriendInfoData> keyValuePair in newDataToTrack)
		{
			this.AddFriend(keyValuePair.Value);
		}
		TrackedProxyPlayerManager.Instance.TryClearUnusedProxyPlayers();
	}

	// Token: 0x060025D2 RID: 9682 RVA: 0x000E401C File Offset: 0x000E221C
	private void AddFriend(FriendInfoData addedFriendInfo)
	{
		TrackedProxyPlayer orCreateTrackedProxyPlayer = TrackedProxyPlayerManager.Instance.GetOrCreateTrackedProxyPlayer(addedFriendInfo.PlayerId, addedFriendInfo.Name);
		orCreateTrackedProxyPlayer.BasicInfo.IsOnline = addedFriendInfo.isOnline;
		orCreateTrackedProxyPlayer.BasicInfo.IsFriend = true;
		this.RequestBasicPlayerAttributes(addedFriendInfo.PlayerId);
	}

	// Token: 0x040030C0 RID: 12480
	private FriendsManager _friendsManager;

	// Token: 0x040030C1 RID: 12481
	private Dictionary<Id, FriendInfoData> _sentFriends = new Dictionary<Id, FriendInfoData>();

	// Token: 0x040030C2 RID: 12482
	private Dictionary<Id, FriendInfoData> _receivedFriends = new Dictionary<Id, FriendInfoData>();

	// Token: 0x040030C3 RID: 12483
	private List<Id> _invitations = new List<Id>();

	// Token: 0x040030C4 RID: 12484
	private bool _isInDungeonOrOverworld;

	// Token: 0x040030C5 RID: 12485
	private bool _connected;

	// Token: 0x040030C6 RID: 12486
	private BasicProxyPlayerInfo _updatesToBasicInfo = new BasicProxyPlayerInfo();

	// Token: 0x040030C7 RID: 12487
	private BasicProxyPlayerInfo _completeBasicInfo = new BasicProxyPlayerInfo();

	// Token: 0x040030C8 RID: 12488
	private bool _sendBasicDataCoroutineIsRunning;

	// Token: 0x040030C9 RID: 12489
	private bool _checkForPlayerTimeoutsCoroutineIsRunning;

	// Token: 0x040030CA RID: 12490
	private bool _hasCurrentCharacterBeenInitialized;

	// Token: 0x040030CB RID: 12491
	private int _currentCharacterId;

	// Token: 0x040030CC RID: 12492
	private static BasicInfoHandler _instance;

	// Token: 0x02000491 RID: 1169
	private enum eFriendsListType
	{
		// Token: 0x040030D0 RID: 12496
		Mutual,
		// Token: 0x040030D1 RID: 12497
		Sent,
		// Token: 0x040030D2 RID: 12498
		Received
	}
}
