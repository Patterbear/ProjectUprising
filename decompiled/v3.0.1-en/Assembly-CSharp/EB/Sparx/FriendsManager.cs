using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008A2 RID: 2210
	public class FriendsManager : SubSystem, Updatable
	{
		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x00158AAC File Offset: 0x00156CAC
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004150 RID: 16720 RVA: 0x00158AB0 File Offset: 0x00156CB0
		public override void Initialize(Config config)
		{
			this._api = new FriendsAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06004151 RID: 16721 RVA: 0x00158AC8 File Offset: 0x00156CC8
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this._allFriendsData = Dot.Object("allFriends", base.Hub.LoginManager.LoginData, null);
		}

		// Token: 0x06004152 RID: 16722 RVA: 0x00158B00 File Offset: 0x00156D00
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06004153 RID: 16723 RVA: 0x00158B04 File Offset: 0x00156D04
		public void GetAllFriends()
		{
			if (this._allFriendsData != null)
			{
				this.GetAllFriendsCallback(null, this._allFriendsData);
			}
			else
			{
				this._api.AllFriends(new Action<string, Hashtable>(this.GetAllFriendsCallback));
			}
		}

		// Token: 0x06004154 RID: 16724 RVA: 0x00158B48 File Offset: 0x00156D48
		public void GetMutualFriends()
		{
			this._api.MutualFriends(new Action<string, Hashtable>(this.GetMutualFriendsCallback));
		}

		// Token: 0x06004155 RID: 16725 RVA: 0x00158B64 File Offset: 0x00156D64
		public void GetSentFriendRequests()
		{
			this._api.SentFriendRequests(new Action<string, Hashtable>(this.GetSentFriendRequestsCallback));
		}

		// Token: 0x06004156 RID: 16726 RVA: 0x00158B80 File Offset: 0x00156D80
		public void GetReceivedFriendRequests()
		{
			this._api.ReceivedFriendRequests(new Action<string, Hashtable>(this.GetReceivedFriendRequestsCallback));
		}

		// Token: 0x06004157 RID: 16727 RVA: 0x00158B9C File Offset: 0x00156D9C
		private Dictionary<Id, FriendInfoData> HashtableToFriendList(Hashtable result)
		{
			ArrayList arrayList = Dot.Array("friends", result, new ArrayList());
			Dictionary<Id, FriendInfoData> dictionary = new Dictionary<Id, FriendInfoData>();
			foreach (object obj in arrayList)
			{
				Hashtable data = (Hashtable)obj;
				FriendInfoData friendInfoData = new FriendInfoData(data);
				dictionary.Add(friendInfoData.PlayerId, friendInfoData);
			}
			return dictionary;
		}

		// Token: 0x06004158 RID: 16728 RVA: 0x00158C34 File Offset: 0x00156E34
		private void GetAllFriendsCallback(string err, Hashtable data)
		{
			if (err != null || data == null)
			{
				return;
			}
			Hashtable hashtable = Dot.Object("friends", data, null);
			if (hashtable != null)
			{
				ArrayList arrayList = Dot.Array("mutual", hashtable, new ArrayList());
				if (this.OnMutualFriendsListUpdate != null && arrayList.Count > 0)
				{
					this.OnMutualFriendsListUpdate(this.ArrayListToFriendList(arrayList));
				}
				ArrayList arrayList2 = Dot.Array("sent", hashtable, new ArrayList());
				if (this.OnSentFriendsListUpdate != null && arrayList2.Count > 0)
				{
					this.OnSentFriendsListUpdate(this.ArrayListToFriendList(arrayList2));
				}
				ArrayList arrayList3 = Dot.Array("received", hashtable, new ArrayList());
				if (this.OnReceivedFriendsListUpdate != null && arrayList3.Count > 0)
				{
					this.OnReceivedFriendsListUpdate(this.ArrayListToFriendList(arrayList3));
				}
			}
		}

		// Token: 0x06004159 RID: 16729 RVA: 0x00158D10 File Offset: 0x00156F10
		private Dictionary<Id, FriendInfoData> ArrayListToFriendList(ArrayList friendsData)
		{
			Dictionary<Id, FriendInfoData> dictionary = new Dictionary<Id, FriendInfoData>();
			foreach (object obj in friendsData)
			{
				Hashtable data = (Hashtable)obj;
				FriendInfoData friendInfoData = new FriendInfoData(data);
				dictionary.Add(friendInfoData.PlayerId, friendInfoData);
			}
			return dictionary;
		}

		// Token: 0x0600415A RID: 16730 RVA: 0x00158D94 File Offset: 0x00156F94
		private void GetMutualFriendsCallback(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			if (this.OnMutualFriendsListUpdate != null)
			{
				this.OnMutualFriendsListUpdate(this.HashtableToFriendList(result));
			}
		}

		// Token: 0x0600415B RID: 16731 RVA: 0x00158DD4 File Offset: 0x00156FD4
		private void GetSentFriendRequestsCallback(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			if (this.OnSentFriendsListUpdate != null)
			{
				this.OnSentFriendsListUpdate(this.HashtableToFriendList(result));
			}
		}

		// Token: 0x0600415C RID: 16732 RVA: 0x00158E14 File Offset: 0x00157014
		private void GetReceivedFriendRequestsCallback(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			if (this.OnReceivedFriendsListUpdate != null)
			{
				this.OnReceivedFriendsListUpdate(this.HashtableToFriendList(result));
			}
		}

		// Token: 0x0600415D RID: 16733 RVA: 0x00158E54 File Offset: 0x00157054
		public void RequestFriend(string inviteeName)
		{
			this._api.RequestFriend(null, inviteeName, new Action<string, Hashtable>(this.RequestFriendCallBack));
		}

		// Token: 0x0600415E RID: 16734 RVA: 0x00158E84 File Offset: 0x00157084
		public void RequestFriend(Id inviteeID)
		{
			this._api.RequestFriend(new long?(inviteeID.Value), null, new Action<string, Hashtable>(this.RequestFriendCallBack));
		}

		// Token: 0x0600415F RID: 16735 RVA: 0x00158EAC File Offset: 0x001570AC
		public void AcceptFriendRequest(Id inviterId)
		{
			this._api.AcceptFriendRequest(inviterId.Value, new Action<string, Hashtable>(this.AcceptFriendRequestCallBack));
		}

		// Token: 0x06004160 RID: 16736 RVA: 0x00158ECC File Offset: 0x001570CC
		public void RejectFriendRequest(Id inviterId)
		{
			this._api.RejectFriendRequest(inviterId.Value, new Action<string, Hashtable>(this.RejectFriendRequestCallBack));
		}

		// Token: 0x06004161 RID: 16737 RVA: 0x00158EEC File Offset: 0x001570EC
		public void CancelFriendRequest(Id inviteeId)
		{
			this._api.CancelFriendRequest(inviteeId.Value, new Action<string, Hashtable>(this.CancelFriendRequestCallBack));
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x00158F0C File Offset: 0x0015710C
		public void RemoveFriend(Id friendId)
		{
			this._api.RemoveFriend(friendId.Value, new Action<string, Hashtable>(this.RemoveFriendCallBack));
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x00158F2C File Offset: 0x0015712C
		private void RequestFriendCallBack(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				if (this.OnError != null)
				{
					this.OnError(err);
				}
				return;
			}
			FriendInfoData obj = new FriendInfoData(result);
			if (this.OnFriendRequestReceivedUpdate != null)
			{
				this.OnFriendRequestReceivedUpdate(obj, Dot.String("status", result, string.Empty));
			}
			if (this.OnRequestSuccess != null)
			{
				this.OnRequestSuccess();
			}
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x00158FA8 File Offset: 0x001571A8
		private void AcceptFriendRequestCallBack(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			FriendInfoData obj = new FriendInfoData(result);
			if (this.OnFriendRequestAcceptedUpdate != null)
			{
				this.OnFriendRequestAcceptedUpdate(obj, true);
			}
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x00158FE8 File Offset: 0x001571E8
		private void RejectFriendRequestCallBack(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			FriendInfoData obj = new FriendInfoData(result);
			if (this.OnFriendRequestRejectedUpdate != null)
			{
				this.OnFriendRequestRejectedUpdate(obj, true);
			}
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x00159028 File Offset: 0x00157228
		private void CancelFriendRequestCallBack(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			FriendInfoData obj = new FriendInfoData(result);
			if (this.OnFriendRequestCancelledUpdate != null)
			{
				this.OnFriendRequestCancelledUpdate(obj, true);
			}
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x00159068 File Offset: 0x00157268
		private void RemoveFriendCallBack(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				return;
			}
			FriendInfoData obj = new FriendInfoData(result);
			if (this.OnFriendRemovedUpdate != null)
			{
				this.OnFriendRemovedUpdate(obj, true);
			}
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x001590A8 File Offset: 0x001572A8
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "receivedFriendRequest":
				this.OnReceivedFriendRequest(payload);
				break;
			case "1":
			case "acceptedFriendRequest":
				this.OnAcceptedFriendRequest(payload);
				break;
			case "rejectedFriendRequest":
				this.OnRejectedFriendRequest(payload);
				break;
			case "cancelledFriendRequest":
				this.OnCancelledFriendRequest(payload);
				break;
			case "2":
			case "removedFriend":
				this.OnRemovedFriend(payload);
				break;
			}
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x00159198 File Offset: 0x00157398
		public void OnReceivedFriendRequest(object payload)
		{
			Hub.Instance.GetManager<SocialManager>().SetPortrait(Dot.Long("uid", payload, -1L), Dot.String("p", payload, null), SocialManager.PortraitPriority.High);
			if (this.OnInvited != null)
			{
				FriendInfoData obj = new FriendInfoData((Hashtable)payload);
				if (this.OnFriendRequestReceivedUpdate != null)
				{
					this.OnFriendRequestReceivedUpdate(obj, Dot.String("status", payload, string.Empty));
				}
				FriendInvitationData obj2 = new FriendInvitationData((Hashtable)payload);
				this.OnInvited(obj2);
			}
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x00159224 File Offset: 0x00157424
		public void OnAcceptedFriendRequest(object payload)
		{
			FriendInfoData friendInfoData = new FriendInfoData((Hashtable)payload);
			Hub.Instance.GetManager<SocialManager>().SetPortrait(friendInfoData.PlayerId.Value, Dot.String("p", payload, null), SocialManager.PortraitPriority.High);
			if (this.OnFriendRequestAcceptedUpdate != null)
			{
				this.OnFriendRequestAcceptedUpdate(friendInfoData, false);
			}
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x0015927C File Offset: 0x0015747C
		public void OnRejectedFriendRequest(object payload)
		{
			FriendInfoData obj = new FriendInfoData((Hashtable)payload);
			this.OnFriendRequestRejectedUpdate(obj, false);
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x001592A4 File Offset: 0x001574A4
		public void OnCancelledFriendRequest(object payload)
		{
			FriendInfoData obj = new FriendInfoData((Hashtable)payload);
			if (this.OnFriendRequestCancelledUpdate != null)
			{
				this.OnFriendRequestCancelledUpdate(obj, false);
			}
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x001592D8 File Offset: 0x001574D8
		public void OnRemovedFriend(object payload)
		{
			FriendInfoData obj = new FriendInfoData((Hashtable)payload);
			if (this.OnFriendRemovedUpdate != null)
			{
				this.OnFriendRemovedUpdate(obj, false);
			}
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x0015930C File Offset: 0x0015750C
		public void Update()
		{
		}

		// Token: 0x04004892 RID: 18578
		private const string kMessageAcceptedFriendRequestV2 = "1";

		// Token: 0x04004893 RID: 18579
		private const string kMessageRemovedFriendV2 = "2";

		// Token: 0x04004894 RID: 18580
		private Hashtable _allFriendsData;

		// Token: 0x04004895 RID: 18581
		public Action<FriendInfoData, string> OnFriendRequestReceivedUpdate;

		// Token: 0x04004896 RID: 18582
		public Action<FriendInfoData, bool> OnFriendRequestAcceptedUpdate;

		// Token: 0x04004897 RID: 18583
		public Action<FriendInfoData, bool> OnFriendRequestRejectedUpdate;

		// Token: 0x04004898 RID: 18584
		public Action<FriendInfoData, bool> OnFriendRequestCancelledUpdate;

		// Token: 0x04004899 RID: 18585
		public Action<FriendInfoData, bool> OnFriendRemovedUpdate;

		// Token: 0x0400489A RID: 18586
		public Action<Dictionary<Id, FriendInfoData>> OnMutualFriendsListUpdate;

		// Token: 0x0400489B RID: 18587
		public Action<Dictionary<Id, FriendInfoData>> OnSentFriendsListUpdate;

		// Token: 0x0400489C RID: 18588
		public Action<Dictionary<Id, FriendInfoData>> OnReceivedFriendsListUpdate;

		// Token: 0x0400489D RID: 18589
		public Action<string> OnError;

		// Token: 0x0400489E RID: 18590
		public Action OnRequestSuccess;

		// Token: 0x0400489F RID: 18591
		public Action<FriendInvitationData> OnInvited;

		// Token: 0x040048A0 RID: 18592
		private FriendsAPI _api;
	}
}
