using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006B7 RID: 1719
	internal class AndroidTbmpClient : ITurnBasedMultiplayerClient
	{
		// Token: 0x06002FBF RID: 12223 RVA: 0x000C9C1C File Offset: 0x000C7E1C
		internal AndroidTbmpClient(AndroidClient client)
		{
			this.mClient = client;
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000C9C2C File Offset: 0x000C7E2C
		public void OnSignInSucceeded()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.OnSignInSucceeded");
			GooglePlayGames.OurUtils.Logger.d("Querying for max match data size...");
			this.mMaxMatchDataSize = this.mClient.GHManager.CallGmsApi<int>("games.Games", "TurnBasedMultiplayer", "getMaxMatchDataSize", new object[0]);
			GooglePlayGames.OurUtils.Logger.d("Max match data size: " + this.mMaxMatchDataSize);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000C9C94 File Offset: 0x000C7E94
		public void CreateQuickMatch(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidTbmpClient.CreateQuickMatch, opponents {0}-{1}, var {2}", minOpponents, maxOpponents, variant));
			this.mClient.CallClientApi("tbmp create quick game", delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, "createMatch");
				resultProxy.SetMatchCallback(callback);
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.TbmpUtils");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("createQuickMatch", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					minOpponents,
					maxOpponents,
					variant
				}))
				{
					androidJavaObject.Call("setResultCallback", new object[]
					{
						resultProxy
					});
				}
			}, delegate(bool success)
			{
				if (!success)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to create tbmp quick match: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000C9D24 File Offset: 0x000C7F24
		public void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidTbmpClient.CreateWithInvitationScreen, opponents {0}-{1}, variant {2}", minOpponents, maxOpponents, variant));
			this.mClient.CallClientApi("tbmp launch invitation screen", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity");
				@class.CallStatic("launch", new object[]
				{
					false,
					this.mClient.GetActivity(),
					new AndroidTbmpClient.SelectOpponentsProxy(this, callback, variant),
					GooglePlayGames.OurUtils.Logger.DebugLogEnabled,
					minOpponents,
					maxOpponents
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to create tbmp w/ invite screen: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x000C9DB4 File Offset: 0x000C7FB4
		public void AcceptFromInbox(Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidTbmpClient.AcceptFromInbox", new object[0]));
			this.mClient.CallClientApi("tbmp launch inbox", delegate
			{
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.InvitationInboxHelperActivity");
				@class.CallStatic("launch", new object[]
				{
					false,
					this.mClient.GetActivity(),
					new AndroidTbmpClient.InvitationInboxProxy(this, callback),
					GooglePlayGames.OurUtils.Logger.DebugLogEnabled
				});
			}, delegate(bool success)
			{
				if (!success)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to accept tbmp w/ inbox: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x000C9E14 File Offset: 0x000C8014
		public void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.AcceptInvitation invitationId=" + invitationId);
			this.TbmpApiCall("accept invitation", "acceptInvitation", null, callback, new object[]
			{
				invitationId
			});
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x000C9E50 File Offset: 0x000C8050
		public void DeclineInvitation(string invitationId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.DeclineInvitation, invitationId=" + invitationId);
			this.TbmpApiCall("decline invitation", "declineInvitation", null, null, new object[]
			{
				invitationId
			});
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x000C9E8C File Offset: 0x000C808C
		private void TbmpApiCall(string simpleDesc, string methodName, Action<bool> callback, Action<bool, TurnBasedMatch> tbmpCallback, params object[] args)
		{
			this.mClient.CallClientApi(simpleDesc, delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, methodName);
				if (callback != null)
				{
					resultProxy.SetSuccessCallback(callback);
				}
				if (tbmpCallback != null)
				{
					resultProxy.SetMatchCallback(tbmpCallback);
				}
				this.mClient.GHManager.CallGmsApiWithResult("games.Games", "TurnBasedMultiplayer", methodName, resultProxy, args);
			}, delegate(bool success)
			{
				if (!success)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to " + simpleDesc + ": client disconnected.");
					if (callback != null)
					{
						callback(false);
					}
				}
			});
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x000C9EF4 File Offset: 0x000C80F4
		public void TakeTurn(string matchId, byte[] data, string pendingParticipantId, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidTbmpClient.TakeTurn matchId={0}, data={1}, pending={2}", matchId, (data != null) ? ("[" + data.Length + "bytes]") : "(null)", pendingParticipantId));
			this.TbmpApiCall("tbmp take turn", "takeTurn", callback, null, new object[]
			{
				matchId,
				data,
				pendingParticipantId
			});
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x000C9F60 File Offset: 0x000C8160
		public int GetMaxMatchDataSize()
		{
			return this.mMaxMatchDataSize;
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x000C9F68 File Offset: 0x000C8168
		public void Finish(string matchId, byte[] data, MatchOutcome outcome, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidTbmpClient.Finish matchId={0}, data={1} outcome={2}", matchId, (data != null) ? (data.Length + " bytes") : "(null)", outcome));
			GooglePlayGames.OurUtils.Logger.d("Preparing list of participant results as Android ArrayList.");
			AndroidJavaObject androidJavaObject = new AndroidJavaObject("java.util.ArrayList", new object[0]);
			if (outcome != null)
			{
				foreach (string text in outcome.ParticipantIds)
				{
					GooglePlayGames.OurUtils.Logger.d("Converting participant result to Android object: " + text);
					AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("com.google.android.gms.games.multiplayer.ParticipantResult", new object[]
					{
						text,
						JavaUtil.GetAndroidParticipantResult(outcome.GetResultFor(text)),
						outcome.GetPlacementFor(text)
					});
					GooglePlayGames.OurUtils.Logger.d("Adding participant result to Android ArrayList.");
					androidJavaObject.Call<bool>("add", new object[]
					{
						androidJavaObject2
					});
					androidJavaObject2.Dispose();
				}
			}
			this.TbmpApiCall("tbmp finish w/ outcome", "finishMatch", callback, null, new object[]
			{
				matchId,
				data,
				androidJavaObject
			});
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000CA0B0 File Offset: 0x000C82B0
		public void AcknowledgeFinished(string matchId, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.AcknowledgeFinished, matchId=" + matchId);
			this.TbmpApiCall("tbmp ack finish", "finishMatch", callback, null, new object[]
			{
				matchId
			});
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000CA0EC File Offset: 0x000C82EC
		public void Leave(string matchId, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.Leave, matchId=" + matchId);
			this.TbmpApiCall("tbmp leave", "leaveMatch", callback, null, new object[]
			{
				matchId
			});
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000CA128 File Offset: 0x000C8328
		public void LeaveDuringTurn(string matchId, string pendingParticipantId, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.LeaveDuringTurn, matchId=" + matchId + ", pending=" + pendingParticipantId);
			this.TbmpApiCall("tbmp leave during turn", "leaveMatchDuringTurn", callback, null, new object[]
			{
				matchId,
				pendingParticipantId
			});
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x000CA16C File Offset: 0x000C836C
		public void Cancel(string matchId, Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.Cancel, matchId=" + matchId);
			this.TbmpApiCall("tbmp cancel", "cancelMatch", callback, null, new object[]
			{
				matchId
			});
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000CA1A8 File Offset: 0x000C83A8
		public void Rematch(string matchId, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.Rematch, matchId=" + matchId);
			this.TbmpApiCall("tbmp rematch", "rematch", null, callback, new object[]
			{
				matchId
			});
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x000CA1E4 File Offset: 0x000C83E4
		public void RegisterMatchDelegate(MatchDelegate deleg)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.RegisterMatchDelegate");
			if (deleg == null)
			{
				GooglePlayGames.OurUtils.Logger.w("Can't register a null match delegate.");
				return;
			}
			this.mMatchDelegate = deleg;
			if (this.mMatchFromNotification != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Delivering pending match to the newly registered delegate.");
				TurnBasedMatch match = this.mMatchFromNotification;
				this.mMatchFromNotification = null;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					deleg(match, true);
				});
			}
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000CA270 File Offset: 0x000C8470
		private void OnSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria, Action<bool, TurnBasedMatch> callback, int variant)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidTbmpClient.OnSelectOpponentsResult, success=",
				success,
				", hasAutoMatch=",
				hasAutoMatch
			}));
			if (!success)
			{
				GooglePlayGames.OurUtils.Logger.w("Tbmp select opponents dialog terminated with failure.");
				if (callback != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Reporting select-opponents dialog failure to callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						callback(false, null);
					});
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("Creating TBMP match from opponents received from dialog.");
			this.mClient.CallClientApi("create match w/ opponents from dialog", delegate
			{
				AndroidTbmpClient.ResultProxy resultProxy = new AndroidTbmpClient.ResultProxy(this, "createMatch");
				resultProxy.SetMatchCallback(callback);
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.TbmpUtils");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("create", new object[]
				{
					this.mClient.GHManager.GetApiClient(),
					opponents,
					variant,
					(!hasAutoMatch) ? null : autoMatchCriteria
				}))
				{
					androidJavaObject.Call("setResultCallback", new object[]
					{
						resultProxy
					});
				}
			}, delegate(bool ok)
			{
				if (!ok)
				{
					GooglePlayGames.OurUtils.Logger.w("Failed to create match w/ opponents from dialog: client disconnected.");
					if (callback != null)
					{
						callback(false, null);
					}
				}
			});
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000CA350 File Offset: 0x000C8550
		private void OnInvitationInboxResult(bool success, string invitationId, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidTbmpClient.OnInvitationInboxResult, success=",
				success,
				", invitationId=",
				invitationId
			}));
			if (!success)
			{
				GooglePlayGames.OurUtils.Logger.w("Tbmp invitation inbox returned failure result.");
				if (callback != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Reporting tbmp invitation inbox failure to callback.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						callback(false, null);
					});
				}
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("Accepting invite received from inbox: " + invitationId);
			this.TbmpApiCall("accept invite returned from inbox", "acceptInvitation", null, callback, new object[]
			{
				invitationId
			});
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000CA400 File Offset: 0x000C8600
		private void OnInvitationInboxTurnBasedMatch(AndroidJavaObject matchObj, Action<bool, TurnBasedMatch> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.OnInvitationTurnBasedMatch");
			GooglePlayGames.OurUtils.Logger.d("Converting received match to our format...");
			TurnBasedMatch match = JavaUtil.ConvertMatch(this.mClient.PlayerId, matchObj);
			GooglePlayGames.OurUtils.Logger.d("Resulting match: " + match);
			if (callback != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Invoking match callback w/ success.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					callback(true, match);
				});
			}
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000CA480 File Offset: 0x000C8680
		internal void HandleMatchFromNotification(TurnBasedMatch match)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidTbmpClient.HandleMatchFromNotification");
			GooglePlayGames.OurUtils.Logger.d("Got match from notification: " + match);
			if (this.mMatchDelegate != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Delivering match directly to match delegate.");
				MatchDelegate del = this.mMatchDelegate;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					del(match, true);
				});
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("Since we have no match delegate, holding on to the match until we have one.");
				this.mMatchFromNotification = match;
			}
		}

		// Token: 0x04001E44 RID: 7748
		private AndroidClient mClient;

		// Token: 0x04001E45 RID: 7749
		private int mMaxMatchDataSize;

		// Token: 0x04001E46 RID: 7750
		private TurnBasedMatch mMatchFromNotification;

		// Token: 0x04001E47 RID: 7751
		private MatchDelegate mMatchDelegate;

		// Token: 0x020006B8 RID: 1720
		private class ResultProxy : AndroidJavaProxy
		{
			// Token: 0x06002FD4 RID: 12244 RVA: 0x000CA514 File Offset: 0x000C8714
			internal ResultProxy(AndroidTbmpClient owner, string method) : base("com.google.android.gms.common.api.ResultCallback")
			{
				this.mOwner = owner;
				this.mSuccessCodes.Add(0);
				this.mSuccessCodes.Add(5);
				this.mSuccessCodes.Add(3);
				this.mMethod = method;
			}

			// Token: 0x06002FD5 RID: 12245 RVA: 0x000CA574 File Offset: 0x000C8774
			public void SetSuccessCallback(Action<bool> callback)
			{
				this.mSuccessCallback = callback;
			}

			// Token: 0x06002FD6 RID: 12246 RVA: 0x000CA580 File Offset: 0x000C8780
			public void SetMatchCallback(Action<bool, TurnBasedMatch> callback)
			{
				this.mMatchCallback = callback;
			}

			// Token: 0x06002FD7 RID: 12247 RVA: 0x000CA58C File Offset: 0x000C878C
			public void AddSuccessCodes(params int[] codes)
			{
				foreach (int item in codes)
				{
					this.mSuccessCodes.Add(item);
				}
			}

			// Token: 0x06002FD8 RID: 12248 RVA: 0x000CA5C0 File Offset: 0x000C87C0
			public void onResult(AndroidJavaObject result)
			{
				GooglePlayGames.OurUtils.Logger.d("ResultProxy got result for method: " + this.mMethod);
				int statusCode = JavaUtil.GetStatusCode(result);
				bool isSuccess = this.mSuccessCodes.Contains(statusCode);
				TurnBasedMatch match = null;
				if (isSuccess)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"SUCCESS result from method ",
						this.mMethod,
						": ",
						statusCode
					}));
					if (this.mMatchCallback != null)
					{
						GooglePlayGames.OurUtils.Logger.d("Attempting to get match from result of " + this.mMethod);
						AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getMatch", new object[0]);
						if (androidJavaObject != null)
						{
							GooglePlayGames.OurUtils.Logger.d("Successfully got match from result of " + this.mMethod);
							match = JavaUtil.ConvertMatch(this.mOwner.mClient.PlayerId, androidJavaObject);
							androidJavaObject.Dispose();
						}
						else
						{
							GooglePlayGames.OurUtils.Logger.w("Got a NULL match from result of " + this.mMethod);
						}
					}
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w(string.Concat(new object[]
					{
						"ERROR result from ",
						this.mMethod,
						": ",
						statusCode
					}));
				}
				if (this.mSuccessCallback != null)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"Invoking success callback (success=",
						isSuccess,
						") for result of method ",
						this.mMethod
					}));
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mSuccessCallback(isSuccess);
					});
				}
				if (this.mMatchCallback != null)
				{
					GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
					{
						"Invoking match callback for result of method ",
						this.mMethod,
						": (success=",
						isSuccess,
						", match=",
						(match != null) ? match.ToString() : "(null)"
					}));
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						this.mMatchCallback(isSuccess, match);
					});
				}
			}

			// Token: 0x04001E48 RID: 7752
			private AndroidTbmpClient mOwner;

			// Token: 0x04001E49 RID: 7753
			private string mMethod = "?";

			// Token: 0x04001E4A RID: 7754
			private Action<bool> mSuccessCallback;

			// Token: 0x04001E4B RID: 7755
			private Action<bool, TurnBasedMatch> mMatchCallback;

			// Token: 0x04001E4C RID: 7756
			private List<int> mSuccessCodes = new List<int>();
		}

		// Token: 0x020006B9 RID: 1721
		private class SelectOpponentsProxy : AndroidJavaProxy
		{
			// Token: 0x06002FD9 RID: 12249 RVA: 0x000CA7E0 File Offset: 0x000C89E0
			internal SelectOpponentsProxy(AndroidTbmpClient owner, Action<bool, TurnBasedMatch> callback, int variant) : base("com.google.example.games.pluginsupport.SelectOpponentsHelperActivity$Listener")
			{
				this.mOwner = owner;
				this.mCallback = callback;
				this.mVariant = variant;
			}

			// Token: 0x06002FDA RID: 12250 RVA: 0x000CA810 File Offset: 0x000C8A10
			public void onSelectOpponentsResult(bool success, AndroidJavaObject opponents, bool hasAutoMatch, AndroidJavaObject autoMatchCriteria)
			{
				this.mOwner.OnSelectOpponentsResult(success, opponents, hasAutoMatch, autoMatchCriteria, this.mCallback, this.mVariant);
			}

			// Token: 0x04001E4D RID: 7757
			private AndroidTbmpClient mOwner;

			// Token: 0x04001E4E RID: 7758
			private Action<bool, TurnBasedMatch> mCallback;

			// Token: 0x04001E4F RID: 7759
			private int mVariant;
		}

		// Token: 0x020006BA RID: 1722
		private class InvitationInboxProxy : AndroidJavaProxy
		{
			// Token: 0x06002FDB RID: 12251 RVA: 0x000CA830 File Offset: 0x000C8A30
			internal InvitationInboxProxy(AndroidTbmpClient owner, Action<bool, TurnBasedMatch> callback) : base("com.google.example.games.pluginsupport.InvitationInboxHelperActivity$Listener")
			{
				this.mOwner = owner;
				this.mCallback = callback;
			}

			// Token: 0x06002FDC RID: 12252 RVA: 0x000CA84C File Offset: 0x000C8A4C
			public void onInvitationInboxResult(bool success, string invitationId)
			{
				this.mOwner.OnInvitationInboxResult(success, invitationId, this.mCallback);
			}

			// Token: 0x06002FDD RID: 12253 RVA: 0x000CA864 File Offset: 0x000C8A64
			public void onTurnBasedMatch(AndroidJavaObject match)
			{
				this.mOwner.OnInvitationInboxTurnBasedMatch(match, this.mCallback);
			}

			// Token: 0x04001E50 RID: 7760
			private AndroidTbmpClient mOwner;

			// Token: 0x04001E51 RID: 7761
			private Action<bool, TurnBasedMatch> mCallback;
		}
	}
}
