using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200098A RID: 2442
public class FriendsListUIController : FusionScreenUI
{
	// Token: 0x17000C23 RID: 3107
	// (get) Token: 0x060049BE RID: 18878 RVA: 0x0017D810 File Offset: 0x0017BA10
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000C24 RID: 3108
	// (get) Token: 0x060049BF RID: 18879 RVA: 0x0017D814 File Offset: 0x0017BA14
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000C25 RID: 3109
	// (get) Token: 0x060049C0 RID: 18880 RVA: 0x0017D818 File Offset: 0x0017BA18
	// (set) Token: 0x060049C1 RID: 18881 RVA: 0x0017D820 File Offset: 0x0017BA20
	public FriendsListUIController.eFriendListStatus CurrentStatus
	{
		get
		{
			return this._currentStatus;
		}
		set
		{
			this._currentStatus = value;
		}
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x0017D82C File Offset: 0x0017BA2C
	private void Awake()
	{
		FriendsListUIController.instance = this;
		this._friendObjList = new List<GameObject>();
		this._friendList = new List<FriendsListEntryData>();
		if (EventManager.HasBeenCreated && EventManager.instance != null)
		{
			EventManager.instance.AddListener<FriendsChangedEvent>(new EventManager.EventDelegate<FriendsChangedEvent>(this.OnFriendsListChanged), 0);
			EventManager.instance.AddListener<FriendOnlineEvent>(new EventManager.EventDelegate<FriendOnlineEvent>(this.OnOnlineFriendsChanged), 0);
		}
		if (Hub.Instance != null)
		{
			FriendsManager manager = Hub.Instance.GetManager<FriendsManager>();
			if (manager != null)
			{
				FriendsManager friendsManager = manager;
				friendsManager.OnError = (EB.Action<string>)Delegate.Combine(friendsManager.OnError, new EB.Action<string>(this.OnError));
				FriendsManager friendsManager2 = manager;
				friendsManager2.OnRequestSuccess = (EB.Action)Delegate.Combine(friendsManager2.OnRequestSuccess, new EB.Action(this.OnRequestSuccess));
			}
		}
		if (UIPartyContainerController.RequestShowEmptyList != null)
		{
			UIPartyContainerController.RequestShowEmptyList(true);
		}
	}

	// Token: 0x060049C3 RID: 18883 RVA: 0x0017D914 File Offset: 0x0017BB14
	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (EventManager.HasBeenCreated && EventManager.instance != null)
		{
			EventManager.instance.RemoveListener<FriendsChangedEvent>(new EventManager.EventDelegate<FriendsChangedEvent>(this.OnFriendsListChanged));
			EventManager.instance.RemoveListener<FriendOnlineEvent>(new EventManager.EventDelegate<FriendOnlineEvent>(this.OnOnlineFriendsChanged));
		}
		if (Hub.Instance != null)
		{
			FriendsManager manager = Hub.Instance.GetManager<FriendsManager>();
			if (manager != null)
			{
				FriendsManager friendsManager = manager;
				friendsManager.OnError = (EB.Action<string>)Delegate.Remove(friendsManager.OnError, new EB.Action<string>(this.OnError));
				FriendsManager friendsManager2 = manager;
				friendsManager2.OnRequestSuccess = (EB.Action)Delegate.Remove(friendsManager2.OnRequestSuccess, new EB.Action(this.OnRequestSuccess));
			}
		}
		if (UIPartyContainerController.RequestShowEmptyList != null)
		{
			UIPartyContainerController.RequestShowEmptyList(false);
		}
	}

	// Token: 0x060049C4 RID: 18884 RVA: 0x0017D9E4 File Offset: 0x0017BBE4
	private void Start()
	{
		this.UpdateFriendList();
	}

	// Token: 0x060049C5 RID: 18885 RVA: 0x0017D9EC File Offset: 0x0017BBEC
	public void UpdateFriendList()
	{
		this.UpdateAvailableUI();
		this._friendList.Clear();
		this.noResultsLabel.SetActive(false);
		Comparison<FriendsListEntryData> comparison = new Comparison<FriendsListEntryData>(FriendsListUIController.SortFriendsUI);
		switch (this._currentStatus)
		{
		case FriendsListUIController.eFriendListStatus.ExistFriends:
			if (BasicInfoHandler.Instance != null)
			{
				foreach (KeyValuePair<Id, FriendInfoData> keyValuePair in BasicInfoHandler.Instance.receivedFriends)
				{
					this._friendList.Add(new FriendsListEntryData(keyValuePair.Value));
				}
			}
			TrackedProxyPlayerManager.Instance.ForEachFriend(delegate(BasicProxyPlayerInfo basicInfo)
			{
				this._friendList.Add(new FriendsListEntryData(basicInfo));
			});
			break;
		case FriendsListUIController.eFriendListStatus.SearchResult:
			if (this._searchResultList != null)
			{
				foreach (FriendInfoData friendInfoData in this._searchResultList)
				{
					if (friendInfoData != null && friendInfoData.PlayerId != Hub.Instance.LoginManager.LocalUserId)
					{
						FriendsListEntryData item = new FriendsListEntryData(friendInfoData);
						BasicProxyPlayerInfo basicPlayerInfo = TrackedProxyPlayerManager.Instance.GetBasicPlayerInfo(friendInfoData.PlayerId);
						item.IsFriend = (basicPlayerInfo != null && basicPlayerInfo.PlayerId == item.Id);
						this._friendList.Add(item);
					}
				}
				if (this._searchResultList.Count == 0)
				{
					this.noResultsLabel.SetActive(true);
				}
			}
			break;
		case FriendsListUIController.eFriendListStatus.PartyInvite:
			TrackedProxyPlayerManager.Instance.ForEachOnlineFriend(delegate(BasicProxyPlayerInfo basicInfo)
			{
				if (basicInfo.IsLocalPlayer)
				{
					return;
				}
				if (basicInfo.InParty || basicInfo.CanBeInvited)
				{
					this._friendList.Add(new FriendsListEntryData(basicInfo));
				}
			});
			TrackedProxyPlayerManager.Instance.ForEachGuildMember(delegate(BasicProxyPlayerInfo basicInfo)
			{
				if (basicInfo.IsLocalPlayer)
				{
					return;
				}
				if (!basicInfo.IsOnlineFriend() && ((basicInfo.IsOnline && basicInfo.CanBeInvited) || basicInfo.InParty))
				{
					this._friendList.Add(new FriendsListEntryData(basicInfo));
				}
			});
			TrackedProxyPlayerManager.Instance.ForEachOverworldPlayer(delegate(TrackedProxyPlayer trackedPlayer)
			{
				BasicProxyPlayerInfo basicInfo = trackedPlayer.BasicInfo;
				if (basicInfo.IsLocalPlayer)
				{
					return;
				}
				if (!basicInfo.IsGuildMember && !basicInfo.IsOnlineFriend() && ((basicInfo.IsOnline && basicInfo.CanBeInvited) || basicInfo.InParty))
				{
					this._friendList.Add(new FriendsListEntryData(basicInfo));
				}
			});
			this._partyInviteContainer.GetComponentInChildren<UILabel>().text = ((PartyHandler.PartyMembers == null || PartyHandler.PartyMembers.Count <= 1) ? "ID_UI_BUTTON_INVITEPARTY" : "ID_UI_BUTTON_MANAGEPARTY");
			comparison = new Comparison<FriendsListEntryData>(FriendsListUIController.SortPartyInvite);
			break;
		}
		this.ClearFriendList();
		SpringPanel component = this._scrollView.GetComponent<SpringPanel>();
		if (component != null)
		{
			component.target = Vector3.zero;
			component.enabled = true;
		}
		this._friendList.Sort(comparison);
		foreach (FriendsListEntryData friendUI in this._friendList)
		{
			GameObject gameObject = NGUITools.AddChild(this._table.gameObject, this._friendItemPrefab.Value as GameObject);
			gameObject.GetComponent<ListedFriendUIController>().SetFriendUI(friendUI);
			this._friendObjList.Add(gameObject);
		}
		this._table.Reposition();
		UITable table = this._table;
		table.onReposition = (UITable.OnReposition)Delegate.Combine(table.onReposition, new UITable.OnReposition(delegate()
		{
			base.StartCoroutine(this.DelayDisableAnchor());
		}));
	}

	// Token: 0x060049C6 RID: 18886 RVA: 0x0017DD50 File Offset: 0x0017BF50
	private IEnumerator DelayDisableAnchor()
	{
		yield return new WaitForSeconds(1f);
		this._table.GetComponent<UIWidget>().enabled = false;
		yield break;
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x0017DD6C File Offset: 0x0017BF6C
	private void ClearFriendList()
	{
		foreach (GameObject gameObject in this._friendObjList)
		{
			gameObject.name = "zzz";
			gameObject.SetActive(false);
			UnityEngine.Object.Destroy(gameObject);
		}
		this._friendObjList.Clear();
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x0017DDF0 File Offset: 0x0017BFF0
	private void UpdateAvailableUI()
	{
		if (this._friendModeContainer != null && this._searchResultContainer != null && this._partyInviteContainer != null)
		{
			this._friendModeContainer.SetActive(this._currentStatus == FriendsListUIController.eFriendListStatus.ExistFriends);
			this._searchResultContainer.SetActive(this._currentStatus == FriendsListUIController.eFriendListStatus.SearchResult);
			this._partyInviteContainer.SetActive(this._currentStatus == FriendsListUIController.eFriendListStatus.PartyInvite);
		}
	}

	// Token: 0x060049C9 RID: 18889 RVA: 0x0017DE6C File Offset: 0x0017C06C
	private void OnFriendsListChanged(FriendsChangedEvent e)
	{
		this.UpdateFriendList();
	}

	// Token: 0x060049CA RID: 18890 RVA: 0x0017DE74 File Offset: 0x0017C074
	private void OnOnlineFriendsChanged(FriendOnlineEvent e)
	{
		this.UpdateFriendList();
	}

	// Token: 0x060049CB RID: 18891 RVA: 0x0017DE7C File Offset: 0x0017C07C
	private void OnError(string err)
	{
	}

	// Token: 0x060049CC RID: 18892 RVA: 0x0017DE80 File Offset: 0x0017C080
	private void OnRequestSuccess()
	{
	}

	// Token: 0x060049CD RID: 18893 RVA: 0x0017DE84 File Offset: 0x0017C084
	public void OnSearchSubmit()
	{
		this.OnSearchClick(null);
	}

	// Token: 0x060049CE RID: 18894 RVA: 0x0017DE90 File Offset: 0x0017C090
	public void OnSearchClick(GameObject go)
	{
		string value = this._input.value;
		if (value != string.Empty)
		{
			SparxAPI.ShowLoadingSpinner();
			Hub.Instance.GetManager<SocialManager>().FindUidByName(value, new EB.Action<eResponseCode, List<FriendInfoData>>(this.OnFriendsByNameFound));
		}
	}

	// Token: 0x060049CF RID: 18895 RVA: 0x0017DEDC File Offset: 0x0017C0DC
	private void OnFriendsByNameFound(eResponseCode code, List<FriendInfoData> playerList)
	{
		SparxAPI.HideLoadingSpinner();
		if (this == null)
		{
			return;
		}
		if (code.CheckAndShowModal(null))
		{
			this._currentStatus = FriendsListUIController.eFriendListStatus.SearchResult;
			if (playerList != null)
			{
				this._searchResultList = playerList;
			}
			this.UpdateFriendList();
		}
	}

	// Token: 0x060049D0 RID: 18896 RVA: 0x0017DF24 File Offset: 0x0017C124
	public void OnBackBtnClick()
	{
		this._currentStatus = FriendsListUIController.eFriendListStatus.ExistFriends;
		this.UpdateFriendList();
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x0017DF34 File Offset: 0x0017C134
	private static int SortPartyInvite(FriendsListEntryData entryA, FriendsListEntryData entryB)
	{
		if (entryA.InParty && !entryB.InParty)
		{
			return -1;
		}
		if (!entryA.InParty && entryB.InParty)
		{
			return 1;
		}
		if (entryA.InParty && entryB.InParty)
		{
			if (entryA.PlaceInParty < entryB.PlaceInParty)
			{
				return -1;
			}
			if (entryA.PlaceInParty > entryB.PlaceInParty)
			{
				return 1;
			}
		}
		if (entryA.IsGuildMember && !entryB.IsGuildMember)
		{
			return -1;
		}
		if (!entryA.IsGuildMember && entryB.IsGuildMember)
		{
			return 1;
		}
		if (entryA.IsFriend && !entryB.IsFriend)
		{
			return -1;
		}
		if (!entryA.IsFriend && entryB.IsFriend)
		{
			return 1;
		}
		if (entryA.Level > entryB.Level)
		{
			return -1;
		}
		if (entryA.Level < entryB.Level)
		{
			return 1;
		}
		return string.Compare(entryA.Username, entryB.Username);
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x0017E05C File Offset: 0x0017C25C
	private static int SortFriendsUI(FriendsListEntryData entryA, FriendsListEntryData entryB)
	{
		if (entryA.IsReceivedPendingFriend && !entryB.IsReceivedPendingFriend)
		{
			return -1;
		}
		if (!entryA.IsReceivedPendingFriend && entryB.IsReceivedPendingFriend)
		{
			return 1;
		}
		if (entryA.IsGuildMember && !entryB.IsGuildMember)
		{
			return -1;
		}
		if (!entryA.IsGuildMember && entryB.IsGuildMember)
		{
			return 1;
		}
		if (entryA.IsFriend && !entryB.IsFriend)
		{
			return -1;
		}
		if (!entryA.IsFriend && entryB.IsFriend)
		{
			return 1;
		}
		if (entryA.Level > entryB.Level)
		{
			return -1;
		}
		if (entryA.Level < entryB.Level)
		{
			return 1;
		}
		return string.Compare(entryA.Username, entryB.Username);
	}

	// Token: 0x04004F12 RID: 20242
	public UITable _table;

	// Token: 0x04004F13 RID: 20243
	public UIInput _input;

	// Token: 0x04004F14 RID: 20244
	public UIScrollView _scrollView;

	// Token: 0x04004F15 RID: 20245
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference _friendItemPrefab;

	// Token: 0x04004F16 RID: 20246
	public GameObject _friendModeContainer;

	// Token: 0x04004F17 RID: 20247
	public GameObject _searchResultContainer;

	// Token: 0x04004F18 RID: 20248
	public GameObject _partyInviteContainer;

	// Token: 0x04004F19 RID: 20249
	public GameObject noResultsLabel;

	// Token: 0x04004F1A RID: 20250
	public static FriendsListUIController instance;

	// Token: 0x04004F1B RID: 20251
	private List<GameObject> _friendObjList;

	// Token: 0x04004F1C RID: 20252
	private List<FriendsListEntryData> _friendList;

	// Token: 0x04004F1D RID: 20253
	private List<FriendInfoData> _searchResultList;

	// Token: 0x04004F1E RID: 20254
	private FriendsListUIController.eFriendListStatus _currentStatus;

	// Token: 0x0200098B RID: 2443
	public enum eFriendListStatus
	{
		// Token: 0x04004F20 RID: 20256
		ExistFriends,
		// Token: 0x04004F21 RID: 20257
		SearchResult,
		// Token: 0x04004F22 RID: 20258
		PartyInvite
	}
}
