using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020008BC RID: 2236
	public class PartyManager : SubSystem
	{
		// Token: 0x060042C0 RID: 17088 RVA: 0x0015EABC File Offset: 0x0015CCBC
		public override void Initialize(Config config)
		{
			this._api = new PartyAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x060042C1 RID: 17089 RVA: 0x0015EAD4 File Offset: 0x0015CCD4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
			this._fusionChatManager = base.Hub.GetManager<FusionChatManager>();
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x0015EAF0 File Offset: 0x0015CCF0
		public override void Disconnect(bool isLogout)
		{
			this.CurrentParty = null;
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x0015EAFC File Offset: 0x0015CCFC
		public void AcceptInvitation(string partyId)
		{
			this._api.AcceptInvitation(partyId, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x0015EB18 File Offset: 0x0015CD18
		public void AddInvitationByName(string inviteeName, string gameKey)
		{
			this._api.AddInvitationByName(inviteeName, gameKey, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x0015EB34 File Offset: 0x0015CD34
		public void AddInvitationByUid(Id inviteeId, string gameKey)
		{
			this._api.AddInvitationByUid(inviteeId.Value, gameKey, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x0015EB54 File Offset: 0x0015CD54
		public void AssignLeader(Id newLeaderId)
		{
			this._api.AssignLeader(newLeaderId.Value, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x0015EB74 File Offset: 0x0015CD74
		public void Create()
		{
			this._api.Create(new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x0015EB90 File Offset: 0x0015CD90
		public void FindInvitation()
		{
			this._api.FindInvitation(new Action<string, ArrayList>(this.OnReceiveInvitationList));
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x0015EBAC File Offset: 0x0015CDAC
		public void GetInfo()
		{
			this._api.GetInfo(new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x0015EBC8 File Offset: 0x0015CDC8
		public void Kick(Id memberId)
		{
			this._api.Kick(memberId.Value, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x0015EBE8 File Offset: 0x0015CDE8
		public void Leave()
		{
			PartyInfoData partyToLeave = this.CurrentParty;
			this.CurrentParty = null;
			if (LoginListenerFusion.IsLoggedIn)
			{
				this._api.Leave(delegate(string err)
				{
					this.OnLeaveRequestFinish(err, partyToLeave);
				});
			}
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x0015EC38 File Offset: 0x0015CE38
		public void RejectInvitation(string partyId, string reason, Action<bool> callback)
		{
			this._api.RejectInvitation(partyId, reason, callback);
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x0015EC48 File Offset: 0x0015CE48
		public void CancelInvitation(Id inviteeId)
		{
			this._api.CancelInvitation(inviteeId.Value, new Action<string, Hashtable>(this.OnReceivePartyInfo));
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x0015EC68 File Offset: 0x0015CE68
		public void StartGame(DungeonModel dungeon, bool forceLocal, string masterHostname, int masterPort, string privateKey)
		{
			this._api.StartGame(CharacterManager.Instance.CurrentCharacter.Id, dungeon.id, forceLocal, masterHostname, masterPort, privateKey, new Action<eResponseCode, Hashtable>(this.OnReceiveStartGame));
		}

		// Token: 0x060042CF RID: 17103 RVA: 0x0015ECA8 File Offset: 0x0015CEA8
		public void StartGame(DungeonModel dungeon, bool forceLocal)
		{
			this._api.StartGame(CharacterManager.Instance.CurrentCharacter.Id, dungeon.id, forceLocal, new Action<eResponseCode, Hashtable>(this.OnReceiveStartGame));
		}

		// Token: 0x060042D0 RID: 17104 RVA: 0x0015ECE4 File Offset: 0x0015CEE4
		public void OnReceiveStartGame(eResponseCode response, Hashtable result)
		{
			if (response != eResponseCode.Success)
			{
				DebugSystem.Log("Start game failed." + response, "Party", LogType.Log);
				return;
			}
			if (Dot.Bool("localGame", result, false))
			{
				this.OnStartGame(new PartyGameData());
			}
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x0015ED34 File Offset: 0x0015CF34
		public override void Async(string message, object payload)
		{
			switch (message)
			{
			case "3":
			case "invitation":
				this.OnReceiveMessageInvitation(payload);
				break;
			case "4":
			case "partyInfo":
				this.OnReceiveMessagePartyInfo(payload);
				break;
			case "1":
				this.OnReceiveMessageInvitationCanceled(payload);
				break;
			case "2":
			case "startGame":
				this.OnReceiveMessageStartGame(payload);
				break;
			}
		}

		// Token: 0x060042D2 RID: 17106 RVA: 0x0015EE14 File Offset: 0x0015D014
		private void OnLeaveRequestFinish(string err, PartyInfoData oldParty)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
			}
			if (this._fusionChatManager != null)
			{
				this._fusionChatManager.UnsubscribePartyRoom(oldParty);
			}
			if (this.OnPartyInfoUpdate != null)
			{
				this.OnPartyInfoUpdate(null);
			}
		}

		// Token: 0x060042D3 RID: 17107 RVA: 0x0015EE64 File Offset: 0x0015D064
		private void OnReceiveInvitationList(string err, ArrayList data)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
			}
			if (this.OnInvitationListUpdate == null || data == null)
			{
				return;
			}
			List<PartyInvitationData> list = new List<PartyInvitationData>(data.Count);
			foreach (object obj in data)
			{
				Hashtable data2 = (Hashtable)obj;
				list.Add(new PartyInvitationData(data2));
			}
			this.OnInvitationListUpdate(list);
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x0015EF10 File Offset: 0x0015D110
		private void OnReceivePartyInfo(string err, Hashtable result)
		{
			if (err != null)
			{
				Debug.Log(err, new object[0]);
				if (this.OnPartyNoInfo != null)
				{
					this.OnPartyNoInfo(null);
				}
				return;
			}
			this.OnReceiveMessagePartyInfo(result);
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x0015EF44 File Offset: 0x0015D144
		private void OnReceiveMessageInvitationCanceled(object payload)
		{
			if (this.OnInvitationCanceled == null)
			{
				return;
			}
			string obj = Dot.String("partyId", payload, string.Empty);
			this.OnInvitationCanceled(obj);
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x0015EF7C File Offset: 0x0015D17C
		private void OnReceiveMessagePartyInfo(object payload)
		{
			PartyInfoData partyInfoData = new PartyInfoData((Hashtable)payload);
			if (this._fusionChatManager != null && (this.CurrentParty == null || this.CurrentParty.PartyId != partyInfoData.PartyId))
			{
				this._fusionChatManager.SubscribePartyRoom(partyInfoData);
			}
			this.CurrentParty = partyInfoData;
			if (this.OnPartyInfoUpdate != null)
			{
				this.OnPartyInfoUpdate(partyInfoData);
			}
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x0015EFF0 File Offset: 0x0015D1F0
		private void OnReceiveMessageInvitation(object payload)
		{
			if (this.OnInvited == null)
			{
				return;
			}
			PartyInvitationData obj = new PartyInvitationData((Hashtable)payload);
			this.OnInvited(obj);
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x0015F024 File Offset: 0x0015D224
		private void OnReceiveMessageStartGame(object payload)
		{
			if (this.OnStartGame == null)
			{
				return;
			}
			DebugSystem.Log("Received Start Game", LogType.Log);
			DebugSystem.Log("Received start game", LogType.Log);
			PartyGameData obj = new PartyGameData(payload);
			this.OnStartGame(obj);
		}

		// Token: 0x04004944 RID: 18756
		private const string kMessageInvitationCanceled = "1";

		// Token: 0x04004945 RID: 18757
		private const string kMessageStartGameV2 = "2";

		// Token: 0x04004946 RID: 18758
		private const string kMessageInvitationV2 = "3";

		// Token: 0x04004947 RID: 18759
		private const string kMessagePartyInfoV2 = "4";

		// Token: 0x04004948 RID: 18760
		public Action<List<PartyInvitationData>> OnInvitationListUpdate;

		// Token: 0x04004949 RID: 18761
		public Action<PartyInfoData> OnPartyNoInfo;

		// Token: 0x0400494A RID: 18762
		public Action<PartyInfoData> OnPartyInfoUpdate;

		// Token: 0x0400494B RID: 18763
		public Action<PartyGameData> OnStartGame;

		// Token: 0x0400494C RID: 18764
		public Action<PartyInvitationData> OnInvited;

		// Token: 0x0400494D RID: 18765
		public Action<string> OnInvitationCanceled;

		// Token: 0x0400494E RID: 18766
		public PartyInfoData CurrentParty;

		// Token: 0x0400494F RID: 18767
		private PartyAPI _api;

		// Token: 0x04004950 RID: 18768
		private FusionChatManager _fusionChatManager;
	}
}
