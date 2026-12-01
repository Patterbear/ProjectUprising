using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006B1 RID: 1713
	internal class AndroidRtmpClient : IRealTimeMultiplayerClient
	{
		// Token: 0x06002F75 RID: 12149 RVA: 0x000C82C8 File Offset: 0x000C64C8
		public AndroidRtmpClient(AndroidClient client)
		{
			this.mClient = client;
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000C8304 File Offset: 0x000C6504
		public void CreateQuickGame(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidRtmpClient.CreateQuickGame, opponents={0}-{1}, variant={2}", minOpponents, maxOpponents, variant));
			if (!this.PrepareToCreateRoom("CreateQuickGame", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mVariant = variant;
			this.mClient.CallClientApi("rtmp create quick game", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("createQuickGame", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					minOpponents,
					maxOpponents,
					variant,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to create game because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000C83B4 File Offset: 0x000C65B4
		public void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidRtmpClient.CreateWithInvitationScreen, opponents={0}-{1}, variant={2}", minOpponents, maxOpponents, variant));
			if (!this.PrepareToCreateRoom("CreateWithInvitationScreen", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mVariant = variant;
			this.mClient.CallClientApi("rtmp create with invitation screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity");
				this.mLaunchedExternalActivity = true;
				@class.CallStatic("launch", new object[]
				{
					true,
					this.mClient.GetActivity(),
					new AndroidRtmpClient.SelectOpponentsProxy(this),
					GooglePlayGames.OurUtils.Logger.DebugLogEnabled,
					minOpponents,
					maxOpponents
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to create game because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000C8454 File Offset: 0x000C6654
		public void AcceptFromInbox(RealTimeMultiplayerListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.AcceptFromInbox.");
			if (!this.PrepareToCreateRoom("AcceptFromInbox", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mClient.CallClientApi("rtmp accept with inbox screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.InvitationInboxHelperActivity");
				this.mLaunchedExternalActivity = true;
				@class.CallStatic("launch", new object[]
				{
					true,
					this.mClient.GetActivity(),
					new AndroidRtmpClient.InvitationInboxProxy(this),
					GooglePlayGames.OurUtils.Logger.DebugLogEnabled
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to accept from inbox because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000C84AC File Offset: 0x000C66AC
		public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.AcceptInvitation " + invitationId);
			if (!this.PrepareToCreateRoom("AcceptInvitation", listener))
			{
				return;
			}
			this.mRtmpListener = listener;
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("rtmp accept invitation", delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Accepting invite via support lib.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("accept", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					invitationId,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					this.FailRoomSetup("Failed to accept invitation because GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000C8534 File Offset: 0x000C6734
		public void SendMessage(bool reliable, string participantId, byte[] data)
		{
			this.SendMessage(reliable, participantId, data, 0, data.Length);
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000C8544 File Offset: 0x000C6744
		public void SendMessageToAll(bool reliable, byte[] data)
		{
			this.SendMessage(reliable, null, data, 0, data.Length);
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000C8554 File Offset: 0x000C6754
		public void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
		{
			this.SendMessage(reliable, null, data, offset, length);
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000C8564 File Offset: 0x000C6764
		public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidRtmpClient.SendMessage, reliable={0}, participantId={1}, data[]={2} bytes, offset={3}, length={4}", new object[]
			{
				reliable,
				participantId,
				data.Length,
				offset,
				length
			}));
			if (!this.CheckConnectedRoom("SendMessage"))
			{
				return;
			}
			if (this.mSelf != null && this.mSelf.ParticipantId.Equals(participantId))
			{
				GooglePlayGames.OurUtils.Logger.d("Ignoring request to send message to self, " + participantId);
				return;
			}
			byte[] dataToSend = GooglePlayGames.OurUtils.Misc.GetSubsetBytes(data, offset, length);
			if (participantId == null)
			{
				List<Participant> connectedParticipants = this.GetConnectedParticipants();
				foreach (Participant participant in connectedParticipants)
				{
					if (participant.ParticipantId != null && !participant.Equals(this.mSelf))
					{
						this.SendMessage(reliable, participant.ParticipantId, dataToSend, 0, dataToSend.Length);
					}
				}
				return;
			}
			this.mClient.CallClientApi("send message to " + participantId, delegate
			{
				if (this.mRoom != null)
				{
					string text = this.mRoom.Call<string>("getRoomId", new object[0]);
					if (reliable)
					{
						this.mClient.GHManager.CallGmsApi<int>("games.Games", "RealTimeMultiplayer", "sendReliableMessage", new object[]
						{
							null,
							dataToSend,
							text,
							participantId
						});
					}
					else
					{
						this.mClient.GHManager.CallGmsApi<int>("games.Games", "RealTimeMultiplayer", "sendUnreliableMessage", new object[]
						{
							dataToSend,
							text,
							participantId
						});
					}
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w("Not sending message because real-time room was torn down.");
				}
			}, null);
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000C86FC File Offset: 0x000C68FC
		public List<Participant> GetConnectedParticipants()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.GetConnectedParticipants");
			if (!this.CheckConnectedRoom("GetConnectedParticipants"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			List<Participant> result;
			lock (obj)
			{
				result = this.mConnectedParticipants;
			}
			return result;
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000C8764 File Offset: 0x000C6964
		public Participant GetParticipant(string id)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.GetParticipant: " + id);
			if (!this.CheckConnectedRoom("GetParticipant"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			List<Participant> list;
			lock (obj)
			{
				list = this.mAllParticipants;
			}
			if (list == null)
			{
				GooglePlayGames.OurUtils.Logger.e("RtmpGetParticipant called without a valid room!");
				return null;
			}
			foreach (Participant participant in list)
			{
				if (participant.ParticipantId.Equals(id))
				{
					return participant;
				}
			}
			GooglePlayGames.OurUtils.Logger.e("Participant not found in room! id: " + id);
			return null;
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000C8858 File Offset: 0x000C6A58
		public Participant GetSelf()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.GetSelf");
			if (!this.CheckConnectedRoom("GetSelf"))
			{
				return null;
			}
			object obj = this.mParticipantListsLock;
			Participant participant;
			lock (obj)
			{
				participant = this.mSelf;
			}
			if (participant == null)
			{
				GooglePlayGames.OurUtils.Logger.e("Call to RtmpGetSelf() can only be made when in a room. Returning null.");
			}
			return participant;
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000C88D0 File Offset: 0x000C6AD0
		public void LeaveRoom()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.LeaveRoom");
			if (this.mRtmpActive && this.mRoom == null)
			{
				GooglePlayGames.OurUtils.Logger.w("AndroidRtmpClient.LeaveRoom: waiting for room; deferring leave request.");
				this.mLeaveRoomRequested = true;
			}
			else
			{
				this.mClient.CallClientApi("leave room", delegate
				{
					this.Clear("LeaveRoom called");
				}, null);
			}
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000C8930 File Offset: 0x000C6B30
		public void OnStop()
		{
			if (this.mLaunchedExternalActivity)
			{
				GooglePlayGames.OurUtils.Logger.d("OnStop: EXTERNAL ACTIVITY is pending, so not clearing RTMP.");
			}
			else
			{
				this.Clear("leaving room because game is stopping.");
			}
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000C8958 File Offset: 0x000C6B58
		public bool IsRoomConnected()
		{
			return this.mRoom != null && this.mDeliveredRoomConnected;
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000C8970 File Offset: 0x000C6B70
		public void DeclineInvitation(string invitationId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.DeclineInvitation " + invitationId);
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("rtmp decline invitation", delegate
			{
				this.mClient.GHManager.CallGmsApi("games.Games", "RealTimeMultiplayer", "declineInvitation", new object[]
				{
					invitationId
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to decline invitation. GoogleApiClient was disconnected");
				}
			});
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000C89F0 File Offset: 0x000C6BF0
		private bool PrepareToCreateRoom(string method, RealTimeMultiplayerListener listener)
		{
			if (this.mRtmpActive)
			{
				GooglePlayGames.OurUtils.Logger.e("Cannot call " + method + " while a real-time game is active.");
				if (listener != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Notifying listener of failure to create room.");
					listener.OnRoomConnected(false);
				}
				return false;
			}
			this.mAccumulatedProgress = 0f;
			this.mLastReportedProgress = 0f;
			this.mRtmpListener = listener;
			this.mRtmpActive = true;
			return true;
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000C8A5C File Offset: 0x000C6C5C
		private bool CheckConnectedRoom(string method)
		{
			if (this.mRoom == null || !this.mDeliveredRoomConnected)
			{
				GooglePlayGames.OurUtils.Logger.e("Method " + method + " called without a connected room. You must create or join a room AND wait until you get the OnRoomConnected(true) callback.");
				return false;
			}
			return true;
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x000C8A98 File Offset: 0x000C6C98
		private void Clear(string reason)
		{
			GooglePlayGames.OurUtils.Logger.d("RtmpClear: clearing RTMP (reason: " + reason + ").");
			if (this.mRoom != null)
			{
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: Room still active, so leaving room.");
				string text = this.mRoom.Call<string>("getRoomId", new object[0]);
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: room id to leave is " + text);
				this.mClient.GHManager.CallGmsApi("games.Games", "RealTimeMultiplayer", "leave", new object[]
				{
					new NoopProxy("com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener"),
					text
				});
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: left room.");
				this.mRoom = null;
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: no room active.");
			}
			if (this.mDeliveredRoomConnected)
			{
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: looks like we must call the OnLeftRoom() callback.");
				RealTimeMultiplayerListener listener = this.mRtmpListener;
				if (listener != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Calling OnLeftRoom() callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						listener.OnLeftRoom();
					});
				}
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("RtmpClear: no need to call OnLeftRoom() callback.");
			}
			this.mLeaveRoomRequested = false;
			this.mDeliveredRoomConnected = false;
			this.mRoom = null;
			this.mConnectedParticipants = null;
			this.mAllParticipants = null;
			this.mSelf = null;
			this.mRtmpListener = null;
			this.mVariant = 0;
			this.mRtmpActive = false;
			this.mAccumulatedProgress = 0f;
			this.mLastReportedProgress = 0f;
			this.mLaunchedExternalActivity = false;
			GooglePlayGames.OurUtils.Logger.d("RtmpClear: RTMP cleared.");
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x000C8C10 File Offset: 0x000C6E10
		private string[] SubtractParticipants(List<Participant> a, List<Participant> b)
		{
			List<string> list = new List<string>();
			if (a != null)
			{
				foreach (Participant participant in a)
				{
					list.Add(participant.ParticipantId);
				}
			}
			if (b != null)
			{
				foreach (Participant participant2 in b)
				{
					if (list.Contains(participant2.ParticipantId))
					{
						list.Remove(participant2.ParticipantId);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x000C8CF8 File Offset: 0x000C6EF8
		private void UpdateRoom()
		{
			List<AndroidJavaObject> list = new List<AndroidJavaObject>();
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: Updating our cached data about the room.");
			string str = this.mRoom.Call<string>("getRoomId", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: room id: " + str);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: querying for my player ID.");
			string text = this.mClient.GHManager.CallGmsApi<string>("games.Games", "Players", "getCurrentPlayerId", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: my player ID is: " + text);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: querying for my participant ID in the room.");
			string text2 = this.mRoom.Call<string>("getParticipantId", new object[]
			{
				text
			});
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: my participant ID is: " + text2);
			AndroidJavaObject androidJavaObject = this.mRoom.Call<AndroidJavaObject>("getParticipantIds", new object[0]);
			list.Add(androidJavaObject);
			int num = androidJavaObject.Call<int>("size", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: # participants: " + num);
			List<Participant> list2 = new List<Participant>();
			List<Participant> list3 = new List<Participant>();
			this.mSelf = null;
			for (int i = 0; i < num; i++)
			{
				GooglePlayGames.OurUtils.Logger.d("UpdateRoom: querying participant #" + i);
				string text3 = androidJavaObject.Call<string>("get", new object[]
				{
					i
				});
				GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
				{
					"UpdateRoom: participant #",
					i,
					" has id: ",
					text3
				}));
				AndroidJavaObject androidJavaObject2 = this.mRoom.Call<AndroidJavaObject>("getParticipant", new object[]
				{
					text3
				});
				list.Add(androidJavaObject2);
				Participant participant = JavaUtil.ConvertParticipant(androidJavaObject2);
				list3.Add(participant);
				if (participant.ParticipantId.Equals(text2))
				{
					GooglePlayGames.OurUtils.Logger.d("Participant is SELF.");
					this.mSelf = participant;
				}
				if (participant.IsConnectedToRoom)
				{
					list2.Add(participant);
				}
			}
			if (this.mSelf == null)
			{
				GooglePlayGames.OurUtils.Logger.e("List of room participants did not include self,  participant id: " + text2 + ", player id: " + text);
				this.mSelf = new Participant("?", text2, Participant.ParticipantStatus.Unknown, new Player("?", text), false);
			}
			list2.Sort();
			list3.Sort();
			object obj = this.mParticipantListsLock;
			string[] array;
			string[] array2;
			lock (obj)
			{
				array = this.SubtractParticipants(list2, this.mConnectedParticipants);
				array2 = this.SubtractParticipants(this.mConnectedParticipants, list2);
				this.mConnectedParticipants = list2;
				this.mAllParticipants = list3;
				GooglePlayGames.OurUtils.Logger.d("UpdateRoom: participant list now has " + this.mConnectedParticipants.Count + " participants.");
			}
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: cleanup.");
			foreach (AndroidJavaObject androidJavaObject3 in list)
			{
				androidJavaObject3.Dispose();
			}
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: newly connected participants: " + array.Length);
			GooglePlayGames.OurUtils.Logger.d("UpdateRoom: newly disconnected participants: " + array2.Length);
			if (this.mDeliveredRoomConnected)
			{
				if (array.Length > 0 && this.mRtmpListener != null)
				{
					GooglePlayGames.OurUtils.Logger.d("UpdateRoom: calling OnPeersConnected callback");
					this.mRtmpListener.OnPeersConnected(array);
				}
				if (array2.Length > 0 && this.mRtmpListener != null)
				{
					GooglePlayGames.OurUtils.Logger.d("UpdateRoom: calling OnPeersDisconnected callback");
					this.mRtmpListener.OnPeersDisconnected(array2);
				}
			}
			if (this.mLeaveRoomRequested)
			{
				this.Clear("deferred leave-room request");
			}
			if (!this.mDeliveredRoomConnected)
			{
				this.DeliverRoomSetupProgressUpdate();
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x000C90EC File Offset: 0x000C72EC
		private void FailRoomSetup(string reason)
		{
			GooglePlayGames.OurUtils.Logger.d("Failing room setup: " + reason);
			RealTimeMultiplayerListener listener = this.mRtmpListener;
			this.Clear("Room setup failed: " + reason);
			if (listener != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Invoking callback OnRoomConnected(false) to signal failure.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					listener.OnRoomConnected(false);
				});
			}
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000C9154 File Offset: 0x000C7354
		private bool CheckRtmpActive(string method)
		{
			if (!this.mRtmpActive)
			{
				GooglePlayGames.OurUtils.Logger.d("Got call to " + method + " with RTMP inactive. Ignoring.");
				return false;
			}
			return true;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000C917C File Offset: 0x000C737C
		private void OnJoinedRoom(int statusCode, AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnJoinedRoom, status " + statusCode);
			if (!this.CheckRtmpActive("OnJoinedRoom"))
			{
				return;
			}
			this.mRoom = room;
			this.mAccumulatedProgress += 20f;
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnJoinedRoom error code " + statusCode);
			}
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000C91E4 File Offset: 0x000C73E4
		private void OnLeftRoom(int statusCode, AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnLeftRoom, status " + statusCode);
			if (!this.CheckRtmpActive("OnLeftRoom"))
			{
				return;
			}
			this.Clear("Got OnLeftRoom " + statusCode);
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000C9230 File Offset: 0x000C7430
		private void OnRoomConnected(int statusCode, AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRoomConnected, status " + statusCode);
			if (!this.CheckRtmpActive("OnRoomConnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnRoomConnected error code " + statusCode);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRoomConnected: room setup succeeded!");
				RealTimeMultiplayerListener listener = this.mRtmpListener;
				if (listener != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Invoking callback OnRoomConnected(true) to report success.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mDeliveredRoomConnected = true;
						listener.OnRoomConnected(true);
					});
				}
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000C92DC File Offset: 0x000C74DC
		private void OnRoomCreated(int statusCode, AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRoomCreated, status " + statusCode);
			if (!this.CheckRtmpActive("OnRoomCreated"))
			{
				return;
			}
			this.mRoom = room;
			this.mAccumulatedProgress += 20f;
			if (statusCode != 0)
			{
				this.FailRoomSetup("OnRoomCreated error code " + statusCode);
			}
			this.UpdateRoom();
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000C934C File Offset: 0x000C754C
		private void OnConnectedToRoom(AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnConnectedToRoom");
			if (!this.CheckRtmpActive("OnConnectedToRoom"))
			{
				return;
			}
			this.mAccumulatedProgress += 10f;
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000C9394 File Offset: 0x000C7594
		private void OnDisconnectedFromRoom(AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnDisconnectedFromRoom");
			if (!this.CheckRtmpActive("OnDisconnectedFromRoom"))
			{
				return;
			}
			this.Clear("Got OnDisconnectedFromRoom");
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000C93C8 File Offset: 0x000C75C8
		private void OnP2PConnected(string participantId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnP2PConnected: " + participantId);
			if (!this.CheckRtmpActive("OnP2PConnected"))
			{
				return;
			}
			this.UpdateRoom();
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000C93F4 File Offset: 0x000C75F4
		private void OnP2PDisconnected(string participantId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnP2PDisconnected: " + participantId);
			if (!this.CheckRtmpActive("OnP2PDisconnected"))
			{
				return;
			}
			this.UpdateRoom();
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x000C9420 File Offset: 0x000C7620
		private void OnPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeerDeclined");
			if (!this.CheckRtmpActive("OnPeerDeclined"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (!this.mDeliveredRoomConnected)
			{
				this.FailRoomSetup("OnPeerDeclined received during setup");
			}
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x000C946C File Offset: 0x000C766C
		private void OnPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeerInvitedToRoom");
			if (!this.CheckRtmpActive("OnPeerInvitedToRoom"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x000C94A4 File Offset: 0x000C76A4
		private void OnPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeerJoined");
			if (!this.CheckRtmpActive("OnPeerJoined"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000C94DC File Offset: 0x000C76DC
		private void OnPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeerLeft");
			if (!this.CheckRtmpActive("OnPeerLeft"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
			if (!this.mDeliveredRoomConnected)
			{
				this.FailRoomSetup("OnPeerLeft received during setup");
			}
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x000C9528 File Offset: 0x000C7728
		private void OnPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeersConnected");
			if (!this.CheckRtmpActive("OnPeersConnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000C9560 File Offset: 0x000C7760
		private void OnPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnPeersDisconnected.");
			if (!this.CheckRtmpActive("OnPeersDisconnected"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000C9598 File Offset: 0x000C7798
		private void OnRoomAutoMatching(AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRoomAutoMatching");
			if (!this.CheckRtmpActive("OnRoomAutomatching"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000C95D0 File Offset: 0x000C77D0
		private void OnRoomConnecting(AndroidJavaObject room)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRoomConnecting.");
			if (!this.CheckRtmpActive("OnRoomConnecting"))
			{
				return;
			}
			this.mRoom = room;
			this.UpdateRoom();
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000C9608 File Offset: 0x000C7808
		private void OnRealTimeMessageReceived(AndroidJavaObject message)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnRealTimeMessageReceived.");
			if (!this.CheckRtmpActive("OnRealTimeMessageReceived"))
			{
				return;
			}
			RealTimeMultiplayerListener listener = this.mRtmpListener;
			if (listener != null)
			{
				byte[] messageData;
				using (AndroidJavaObject androidJavaObject = message.Call<AndroidJavaObject>("getMessageData", new object[0]))
				{
					messageData = JavaUtil.ConvertByteArray(androidJavaObject);
				}
				bool isReliable = message.Call<bool>("isReliable", new object[0]);
				string senderId = message.Call<string>("getSenderParticipantId", new object[0]);
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					listener.OnRealTimeMessageReceived(isReliable, senderId, messageData);
				});
			}
			message.Dispose();
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x000C96EC File Offset: 0x000C78EC
		private void OnSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient.OnSelectOpponentsResult, success=" + success);
			if (!this.CheckRtmpActive("OnSelectOpponentsResult"))
			{
				return;
			}
			this.mLaunchedExternalActivity = false;
			if (!success)
			{
				GooglePlayGames.OurUtils.Logger.w("Room setup failed because select-opponents UI failed.");
				this.FailRoomSetup("Select opponents UI failed.");
				return;
			}
			this.mClient.CallClientApi("creating room w/ select-opponents result", delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Creating room via support lib's RtmpUtil.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("create", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					opponents,
					this.mVariant,
					(!hasAutoMatch) ? null : autoMatchCriteria,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool ok)
			{
				if (!ok)
				{
					this.FailRoomSetup("GoogleApiClient lost connection");
				}
			});
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000C9790 File Offset: 0x000C7990
		private void OnInvitationInboxResult(bool success, string invitationId)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidRtmpClient.OnInvitationInboxResult, success=",
				success,
				", invitationId=",
				invitationId
			}));
			if (!this.CheckRtmpActive("OnInvitationInboxResult"))
			{
				return;
			}
			this.mLaunchedExternalActivity = false;
			if (!success || invitationId == null || invitationId.Length == 0)
			{
				GooglePlayGames.OurUtils.Logger.w("Failed to setup room because invitation inbox UI failed.");
				this.FailRoomSetup("Invitation inbox UI failed.");
				return;
			}
			this.mClient.ClearInvitationIfFromNotification(invitationId);
			this.mClient.CallClientApi("accept invite from inbox", delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Accepting invite from inbox via support lib.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.RtmpUtils");
				@class.CallStatic("accept", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					invitationId,
					new AndroidRtmpClient.RoomUpdateProxy(this),
					new AndroidRtmpClient.RoomStatusUpdateProxy(this),
					new AndroidRtmpClient.RealTimeMessageReceivedProxy(this)
				});
			}, delegate(bool ok)
			{
				if (!ok)
				{
					this.FailRoomSetup("GoogleApiClient lost connection.");
				}
			});
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000C986C File Offset: 0x000C7A6C
		private void DeliverRoomSetupProgressUpdate()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidRtmpClient: DeliverRoomSetupProgressUpdate");
			if (!this.mRtmpActive || this.mRoom == null || this.mDeliveredRoomConnected)
			{
				return;
			}
			float progress = this.CalcRoomSetupPercentage();
			if (progress < this.mLastReportedProgress)
			{
				progress = this.mLastReportedProgress;
			}
			else
			{
				this.mLastReportedProgress = progress;
			}
			GooglePlayGames.OurUtils.Logger.d("room setup progress: " + progress + "%");
			if (this.mRtmpListener != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Delivering progress to callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mRtmpListener.OnRoomSetupProgress(progress);
				});
			}
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000C9934 File Offset: 0x000C7B34
		private float CalcRoomSetupPercentage()
		{
			if (!this.mRtmpActive || this.mRoom == null)
			{
				return 0f;
			}
			if (this.mDeliveredRoomConnected)
			{
				return 100f;
			}
			float num = this.mAccumulatedProgress;
			if (num > 50f)
			{
				num = 50f;
			}
			float num2 = 100f - num;
			int num3 = (this.mAllParticipants != null) ? this.mAllParticipants.Count : 0;
			int num4 = (this.mConnectedParticipants != null) ? this.mConnectedParticipants.Count : 0;
			if (num3 == 0)
			{
				return num;
			}
			return num + num2 * ((float)num4 / (float)num3);
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000C99DC File Offset: 0x000C7BDC
		internal void OnSignInSucceeded()
		{
		}

		// Token: 0x04001E30 RID: 7728
		private AndroidClient mClient;

		// Token: 0x04001E31 RID: 7729
		private AndroidJavaObject mRoom;

		// Token: 0x04001E32 RID: 7730
		private RealTimeMultiplayerListener mRtmpListener;

		// Token: 0x04001E33 RID: 7731
		private bool mRtmpActive;

		// Token: 0x04001E34 RID: 7732
		private bool mLaunchedExternalActivity;

		// Token: 0x04001E35 RID: 7733
		private bool mDeliveredRoomConnected;

		// Token: 0x04001E36 RID: 7734
		private bool mLeaveRoomRequested;

		// Token: 0x04001E37 RID: 7735
		private int mVariant;

		// Token: 0x04001E38 RID: 7736
		private object mParticipantListsLock = new object();

		// Token: 0x04001E39 RID: 7737
		private List<Participant> mConnectedParticipants = new List<Participant>();

		// Token: 0x04001E3A RID: 7738
		private List<Participant> mAllParticipants = new List<Participant>();

		// Token: 0x04001E3B RID: 7739
		private Participant mSelf;

		// Token: 0x04001E3C RID: 7740
		private float mAccumulatedProgress;

		// Token: 0x04001E3D RID: 7741
		private float mLastReportedProgress;

		// Token: 0x020006B2 RID: 1714
		private class RoomUpdateProxy : AndroidJavaProxy
		{
			// Token: 0x06002FA6 RID: 12198 RVA: 0x000C9A78 File Offset: 0x000C7C78
			internal RoomUpdateProxy(AndroidRtmpClient owner) : base("com.google.android.gms.games.multiplayer.realtime.RoomUpdateListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002FA7 RID: 12199 RVA: 0x000C9A8C File Offset: 0x000C7C8C
			public void onJoinedRoom(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnJoinedRoom(statusCode, room);
			}

			// Token: 0x06002FA8 RID: 12200 RVA: 0x000C9A9C File Offset: 0x000C7C9C
			public void onLeftRoom(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnLeftRoom(statusCode, room);
			}

			// Token: 0x06002FA9 RID: 12201 RVA: 0x000C9AAC File Offset: 0x000C7CAC
			public void onRoomConnected(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnRoomConnected(statusCode, room);
			}

			// Token: 0x06002FAA RID: 12202 RVA: 0x000C9ABC File Offset: 0x000C7CBC
			public void onRoomCreated(int statusCode, AndroidJavaObject room)
			{
				this.mOwner.OnRoomCreated(statusCode, room);
			}

			// Token: 0x04001E3F RID: 7743
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x020006B3 RID: 1715
		private class RoomStatusUpdateProxy : AndroidJavaProxy
		{
			// Token: 0x06002FAB RID: 12203 RVA: 0x000C9ACC File Offset: 0x000C7CCC
			internal RoomStatusUpdateProxy(AndroidRtmpClient owner) : base("com.google.android.gms.games.multiplayer.realtime.RoomStatusUpdateListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002FAC RID: 12204 RVA: 0x000C9AE0 File Offset: 0x000C7CE0
			public void onConnectedToRoom(AndroidJavaObject room)
			{
				this.mOwner.OnConnectedToRoom(room);
			}

			// Token: 0x06002FAD RID: 12205 RVA: 0x000C9AF0 File Offset: 0x000C7CF0
			public void onDisconnectedFromRoom(AndroidJavaObject room)
			{
				this.mOwner.OnDisconnectedFromRoom(room);
			}

			// Token: 0x06002FAE RID: 12206 RVA: 0x000C9B00 File Offset: 0x000C7D00
			public void onP2PConnected(string participantId)
			{
				this.mOwner.OnP2PConnected(participantId);
			}

			// Token: 0x06002FAF RID: 12207 RVA: 0x000C9B10 File Offset: 0x000C7D10
			public void onP2PDisconnected(string participantId)
			{
				this.mOwner.OnP2PDisconnected(participantId);
			}

			// Token: 0x06002FB0 RID: 12208 RVA: 0x000C9B20 File Offset: 0x000C7D20
			public void onPeerDeclined(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerDeclined(room, participantIds);
			}

			// Token: 0x06002FB1 RID: 12209 RVA: 0x000C9B30 File Offset: 0x000C7D30
			public void onPeerInvitedToRoom(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerInvitedToRoom(room, participantIds);
			}

			// Token: 0x06002FB2 RID: 12210 RVA: 0x000C9B40 File Offset: 0x000C7D40
			public void onPeerJoined(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerJoined(room, participantIds);
			}

			// Token: 0x06002FB3 RID: 12211 RVA: 0x000C9B50 File Offset: 0x000C7D50
			public void onPeerLeft(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeerLeft(room, participantIds);
			}

			// Token: 0x06002FB4 RID: 12212 RVA: 0x000C9B60 File Offset: 0x000C7D60
			public void onPeersConnected(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeersConnected(room, participantIds);
			}

			// Token: 0x06002FB5 RID: 12213 RVA: 0x000C9B70 File Offset: 0x000C7D70
			public void onPeersDisconnected(AndroidJavaObject room, AndroidJavaObject participantIds)
			{
				this.mOwner.OnPeersDisconnected(room, participantIds);
			}

			// Token: 0x06002FB6 RID: 12214 RVA: 0x000C9B80 File Offset: 0x000C7D80
			public void onRoomAutoMatching(AndroidJavaObject room)
			{
				this.mOwner.OnRoomAutoMatching(room);
			}

			// Token: 0x06002FB7 RID: 12215 RVA: 0x000C9B90 File Offset: 0x000C7D90
			public void onRoomConnecting(AndroidJavaObject room)
			{
				this.mOwner.OnRoomConnecting(room);
			}

			// Token: 0x04001E40 RID: 7744
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x020006B4 RID: 1716
		private class RealTimeMessageReceivedProxy : AndroidJavaProxy
		{
			// Token: 0x06002FB8 RID: 12216 RVA: 0x000C9BA0 File Offset: 0x000C7DA0
			internal RealTimeMessageReceivedProxy(AndroidRtmpClient owner) : base("com.google.android.gms.games.multiplayer.realtime.RealTimeMessageReceivedListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002FB9 RID: 12217 RVA: 0x000C9BB4 File Offset: 0x000C7DB4
			public void onRealTimeMessageReceived(AndroidJavaObject message)
			{
				this.mOwner.OnRealTimeMessageReceived(message);
			}

			// Token: 0x04001E41 RID: 7745
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x020006B5 RID: 1717
		private class SelectOpponentsProxy : AndroidJavaProxy
		{
			// Token: 0x06002FBA RID: 12218 RVA: 0x000C9BC4 File Offset: 0x000C7DC4
			internal SelectOpponentsProxy(AndroidRtmpClient owner) : base("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity$Listener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002FBB RID: 12219 RVA: 0x000C9BD8 File Offset: 0x000C7DD8
			public void onSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
			{
				this.mOwner.OnSelectOpponentsResult(success, opponents, hasAutoMatch, autoMatchCriteria);
			}

			// Token: 0x04001E42 RID: 7746
			private AndroidRtmpClient mOwner;
		}

		// Token: 0x020006B6 RID: 1718
		private class InvitationInboxProxy : AndroidJavaProxy
		{
			// Token: 0x06002FBC RID: 12220 RVA: 0x000C9BEC File Offset: 0x000C7DEC
			internal InvitationInboxProxy(AndroidRtmpClient owner) : base("com.google.example.games.pluginsupport.InvitationInboxHelperActivity$Listener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002FBD RID: 12221 RVA: 0x000C9C00 File Offset: 0x000C7E00
			public void onInvitationInboxResult(bool success, string invitationId)
			{
				this.mOwner.OnInvitationInboxResult(success, invitationId);
			}

			// Token: 0x06002FBE RID: 12222 RVA: 0x000C9C10 File Offset: 0x000C7E10
			public void onTurnBasedMatch(AndroidJavaObject match)
			{
				GooglePlayGames.OurUtils.Logger.e("Bug: RTMP proxy got onTurnBasedMatch(). Shouldn't happen. Ignoring.");
			}

			// Token: 0x04001E43 RID: 7747
			private AndroidRtmpClient mOwner;
		}
	}
}
