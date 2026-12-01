using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006AC RID: 1708
	public class AndroidClient : IPlayGamesClient
	{
		// Token: 0x06002F3D RID: 12093 RVA: 0x000C6BBC File Offset: 0x000C4DBC
		public AndroidClient()
		{
			this.mRtmpClient = new AndroidRtmpClient(this);
			this.mTbmpClient = new AndroidTbmpClient(this);
			this.RunOnUiThread(delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Initializing Android Client.");
				GooglePlayGames.OurUtils.Logger.d("Creating GameHelperManager to manage GameHelper.");
				this.mGHManager = new GameHelperManager(this);
				this.mGHManager.AddOnStopDelegate(new GameHelperManager.OnStopDelegate(this.mRtmpClient.OnStop));
			});
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000C6C14 File Offset: 0x000C4E14
		public static bool SkipPlayServicesInitialization()
		{
			return Device.MobilePlatform != "android" && !AndroidClient.IsPlayServicesAvailable();
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000C6C38 File Offset: 0x000C4E38
		public static bool IsPlayServicesAvailable()
		{
			if (AndroidClient.playServicesAvailable == AndroidClient.PlayServicesAvailableStatus.UNCHECKED)
			{
				AndroidClient.playServicesAvailable = AndroidClient.PlayServicesAvailableStatus.NOTAVAILABLE;
				try
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
					AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
					AndroidJavaClass androidJavaClass2 = null;
					int num = -1;
					try
					{
						try
						{
							androidJavaClass2 = JavaUtil.GetClass("com.google.android.gms.common.GooglePlayServicesUtil");
							if (androidJavaClass2 != null)
							{
								num = androidJavaClass2.CallStatic<int>("isGooglePlayServicesAvailable", new object[]
								{
									@static
								});
							}
						}
						catch (Exception ex)
						{
							EB.Debug.Log("Exception during IsPlayServicesAvailable (will retry w/ new class) Class:com.google.android.gms.common.GooglePlayServicesUtil exception:" + ex.ToString(), new object[0]);
						}
						if (androidJavaClass2 == null)
						{
							try
							{
								androidJavaClass2 = JavaUtil.GetClass("com.google.android.gms.common.GoogleApiAvailability");
								if (androidJavaClass2 != null)
								{
									AndroidJavaObject androidJavaObject = androidJavaClass2.CallStatic<AndroidJavaObject>("getInstance", new object[0]);
									num = androidJavaObject.Call<int>("isGooglePlayServicesAvailable", new object[]
									{
										@static
									});
								}
							}
							catch (Exception ex2)
							{
								EB.Debug.Log("Exception during IsPlayServicesAvailable Class:com.google.android.gms.common.GoogleApiAvailability exception:" + ex2.ToString(), new object[0]);
							}
						}
						AndroidClient.playServicesAvailable = ((num != 0) ? AndroidClient.PlayServicesAvailableStatus.NOTAVAILABLE : AndroidClient.PlayServicesAvailableStatus.AVAILABLE);
					}
					finally
					{
						if (androidJavaClass2 != null)
						{
							((IDisposable)androidJavaClass2).Dispose();
						}
					}
				}
				catch (Exception ex3)
				{
					EB.Debug.LogError("Error during IsPlayServicesAvailable " + ex3.ToString(), new object[0]);
				}
			}
			return AndroidClient.playServicesAvailable == AndroidClient.PlayServicesAvailableStatus.AVAILABLE;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000C6DF0 File Offset: 0x000C4FF0
		public void Authenticate(System.Action<bool> callback, bool silent)
		{
			if (this.mAuthState != AndroidClient.AuthState.NoAuth)
			{
				GooglePlayGames.OurUtils.Logger.w("Authenticate() called while an authentication process was active. " + this.mAuthState);
				this.mAuthCallback = callback;
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("Making sure PlayGamesHelperObject is ready.");
			PlayGamesHelperObject.CreateObject();
			GooglePlayGames.OurUtils.Logger.d("PlayGamesHelperObject created.");
			this.mSilentAuth = silent;
			GooglePlayGames.OurUtils.Logger.d("AUTH: starting auth process, silent=" + this.mSilentAuth);
			this.RunOnUiThread(delegate
			{
				GameHelperManager.ConnectionState state = this.mGHManager.State;
				if (state != GameHelperManager.ConnectionState.Connecting)
				{
					if (state != GameHelperManager.ConnectionState.Connected)
					{
						this.mAuthCallback = callback;
						if (this.mSilentAuth)
						{
							GooglePlayGames.OurUtils.Logger.d("AUTH: not connected and silent=true, so failing.");
							this.mAuthState = AndroidClient.AuthState.NoAuth;
							this.InvokeAuthCallback(false);
						}
						else
						{
							GooglePlayGames.OurUtils.Logger.d("AUTH: not connected and silent=false, so starting flow.");
							this.mAuthState = AndroidClient.AuthState.InProgress;
							this.mGHManager.BeginUserInitiatedSignIn();
						}
					}
					else
					{
						GooglePlayGames.OurUtils.Logger.d("AUTH: already connected! Proceeding to achievement load phase.");
						this.mAuthCallback = callback;
						this.DoInitialAchievementLoad();
					}
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.d("AUTH: connection in progress; auth now pending.");
					this.mAuthCallback = callback;
					this.mAuthState = AndroidClient.AuthState.AuthPending;
				}
			});
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000C6E90 File Offset: 0x000C5090
		private void DoInitialAchievementLoad()
		{
			GooglePlayGames.OurUtils.Logger.d("AUTH: Now performing initial achievement load...");
			this.mAuthState = AndroidClient.AuthState.LoadingAchs;
			this.mGHManager.CallGmsApiWithResult("games.Games", "Achievements", "load", new AndroidClient.OnAchievementsLoadedResultProxy(this), new object[]
			{
				false
			});
			GooglePlayGames.OurUtils.Logger.d("AUTH: Initial achievement load call made.");
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000C6EE8 File Offset: 0x000C50E8
		private void OnAchievementsLoaded(int statusCode, AndroidJavaObject buffer)
		{
			if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				GooglePlayGames.OurUtils.Logger.d("AUTH: Initial achievement load finished.");
				if (statusCode == 0 || statusCode == 3 || statusCode == 5)
				{
					GooglePlayGames.OurUtils.Logger.d("Processing achievement buffer.");
					this.mAchievementBank.ProcessBuffer(buffer);
					GooglePlayGames.OurUtils.Logger.d("Closing achievement buffer.");
					buffer.Call("close", new object[0]);
					GooglePlayGames.OurUtils.Logger.d("AUTH: Auth process complete!");
					this.mAuthState = AndroidClient.AuthState.Done;
					this.InvokeAuthCallback(true);
					this.CheckForConnectionExtras();
					this.mRtmpClient.OnSignInSucceeded();
					this.mTbmpClient.OnSignInSucceeded();
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w("AUTH: Failed to load achievements, status code " + statusCode);
					this.mAuthState = AndroidClient.AuthState.NoAuth;
					this.InvokeAuthCallback(false);
				}
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.w("OnAchievementsLoaded called unexpectedly in auth state " + this.mAuthState);
			}
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000C6FCC File Offset: 0x000C51CC
		private void InvokeAuthCallback(bool success)
		{
			if (this.mAuthCallback == null)
			{
				return;
			}
			GooglePlayGames.OurUtils.Logger.d("AUTH: Calling auth callback: success=" + success);
			System.Action<bool> cb = this.mAuthCallback;
			this.mAuthCallback = null;
			PlayGamesHelperObject.RunOnGameThread(delegate
			{
				cb(success);
			});
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000C7030 File Offset: 0x000C5230
		private void RetrieveUserInfo()
		{
			GooglePlayGames.OurUtils.Logger.d("Attempting to retrieve player info.");
			using (AndroidJavaObject androidJavaObject = this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Players", "getCurrentPlayer", new object[0]))
			{
				if (this.mUserId == null)
				{
					this.mUserId = androidJavaObject.Call<string>("getPlayerId", new object[0]);
					GooglePlayGames.OurUtils.Logger.d("Player ID: " + this.mUserId);
				}
				if (this.mUserDisplayName == null)
				{
					this.mUserDisplayName = androidJavaObject.Call<string>("getDisplayName", new object[0]);
					GooglePlayGames.OurUtils.Logger.d("Player display name: " + this.mUserDisplayName);
				}
			}
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000C7104 File Offset: 0x000C5304
		internal void OnSignInSucceeded()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient got OnSignInSucceeded.");
			this.RetrieveUserInfo();
			if (this.mAuthState == AndroidClient.AuthState.AuthPending || this.mAuthState == AndroidClient.AuthState.InProgress)
			{
				GooglePlayGames.OurUtils.Logger.d("AUTH: Auth succeeded. Proceeding to achievement loading.");
				this.DoInitialAchievementLoad();
			}
			else if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				GooglePlayGames.OurUtils.Logger.w("AUTH: Got OnSignInSucceeded() while in achievement loading phase (unexpected).");
				GooglePlayGames.OurUtils.Logger.w("AUTH: Trying to fix by issuing a new achievement load call.");
				this.DoInitialAchievementLoad();
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("Normal lifecycle OnSignInSucceeded received.");
				this.RunPendingActions();
				this.CheckForConnectionExtras();
				this.mRtmpClient.OnSignInSucceeded();
				this.mTbmpClient.OnSignInSucceeded();
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000C71A8 File Offset: 0x000C53A8
		internal void OnSignInFailed()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient got OnSignInFailed.");
			if (this.mAuthState == AndroidClient.AuthState.AuthPending)
			{
				if (this.mSilentAuth)
				{
					GooglePlayGames.OurUtils.Logger.d("AUTH: Auth flow was pending, but silent=true, so failing.");
					this.mAuthState = AndroidClient.AuthState.NoAuth;
					this.InvokeAuthCallback(false);
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.d("AUTH: Auth flow was pending and silent=false, so doing noisy auth.");
					this.mAuthState = AndroidClient.AuthState.InProgress;
					this.mGHManager.BeginUserInitiatedSignIn();
				}
			}
			else if (this.mAuthState == AndroidClient.AuthState.InProgress)
			{
				GooglePlayGames.OurUtils.Logger.d("AUTH: FAILED!");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.InvokeAuthCallback(false);
			}
			else if (this.mAuthState == AndroidClient.AuthState.LoadingAchs)
			{
				GooglePlayGames.OurUtils.Logger.d("AUTH: FAILED (while loading achievements).");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.InvokeAuthCallback(false);
			}
			else if (this.mAuthState == AndroidClient.AuthState.NoAuth)
			{
				GooglePlayGames.OurUtils.Logger.d("Normal OnSignInFailed received.");
			}
			else if (this.mAuthState == AndroidClient.AuthState.Done)
			{
				GooglePlayGames.OurUtils.Logger.e("Authentication has been lost!");
				this.mAuthState = AndroidClient.AuthState.NoAuth;
			}
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000C72A0 File Offset: 0x000C54A0
		private void RunPendingActions()
		{
			if (this.mActionsPendingSignIn.Count > 0)
			{
				GooglePlayGames.OurUtils.Logger.d("Running pending actions on the UI thread.");
				while (this.mActionsPendingSignIn.Count > 0)
				{
					System.Action action = this.mActionsPendingSignIn[0];
					this.mActionsPendingSignIn.RemoveAt(0);
					action();
				}
				GooglePlayGames.OurUtils.Logger.d("Done running pending actions on the UI thread.");
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("No pending actions to run on UI thread.");
			}
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000C7318 File Offset: 0x000C5518
		public bool IsAuthenticated()
		{
			return this.mAuthState == AndroidClient.AuthState.Done && !this.mSignOutInProgress;
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000C7334 File Offset: 0x000C5534
		public void SignOut()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.SignOut");
			this.mSignOutInProgress = true;
			this.RunWhenConnectionStable(delegate
			{
				GooglePlayGames.OurUtils.Logger.d("Calling GHM.SignOut");
				this.mGHManager.SignOut();
				this.mAuthState = AndroidClient.AuthState.NoAuth;
				this.mUserId = null;
				this.mUserDisplayName = null;
				this.mSignOutInProgress = false;
				GooglePlayGames.OurUtils.Logger.d("Now signed out.");
			});
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000C735C File Offset: 0x000C555C
		internal AndroidJavaObject GetActivity()
		{
			AndroidJavaObject @static;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				@static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			}
			return @static;
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000C73B4 File Offset: 0x000C55B4
		internal void RunOnUiThread(System.Action action)
		{
			using (AndroidJavaObject activity = this.GetActivity())
			{
				activity.Call("runOnUiThread", new object[]
				{
					new AndroidJavaRunnable(action.Invoke)
				});
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000C7418 File Offset: 0x000C5618
		private void RunWhenConnectionStable(System.Action a)
		{
			this.RunOnUiThread(delegate
			{
				if (this.mGHManager.Paused || this.mGHManager.Connecting)
				{
					GooglePlayGames.OurUtils.Logger.d("Action scheduled for later (connection currently in progress).");
					this.mActionsPendingSignIn.Add(a);
				}
				else
				{
					a();
				}
			});
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000C744C File Offset: 0x000C564C
		internal void CallClientApi(string desc, System.Action call, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("Requesting API call: " + desc);
			this.RunWhenConnectionStable(delegate
			{
				if (this.mGHManager.IsConnected())
				{
					GooglePlayGames.OurUtils.Logger.d("Connected! Calling API: " + desc);
					call();
					if (callback != null)
					{
						PlayGamesHelperObject.RunOnGameThread(delegate
						{
							callback(true);
						});
					}
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.w("Not connected! Failed to call API :" + desc);
					if (callback != null)
					{
						PlayGamesHelperObject.RunOnGameThread(delegate
						{
							callback(false);
						});
					}
				}
			});
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000C74A4 File Offset: 0x000C56A4
		public string GetUserId()
		{
			return this.mUserId;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000C74AC File Offset: 0x000C56AC
		public string GetUserDisplayName()
		{
			return this.mUserDisplayName;
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000C74B4 File Offset: 0x000C56B4
		public void UnlockAchievement(string achId, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.UnlockAchievement: " + achId);
			Achievement achievement = this.GetAchievement(achId);
			if (achievement != null && achievement.IsUnlocked)
			{
				GooglePlayGames.OurUtils.Logger.d("...was already unlocked, so no-op.");
				if (callback != null)
				{
					callback(true);
				}
				return;
			}
			this.CallClientApi("unlock ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "unlock", new object[]
				{
					achId
				});
			}, callback);
			achievement = this.GetAchievement(achId);
			if (achievement != null)
			{
				achievement.IsUnlocked = (achievement.IsRevealed = true);
			}
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000C7568 File Offset: 0x000C5768
		public void RevealAchievement(string achId, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.RevealAchievement: " + achId);
			Achievement achievement = this.GetAchievement(achId);
			if (achievement != null && achievement.IsRevealed)
			{
				GooglePlayGames.OurUtils.Logger.d("...was already revealed, so no-op.");
				if (callback != null)
				{
					callback(true);
				}
				return;
			}
			this.CallClientApi("reveal ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "reveal", new object[]
				{
					achId
				});
			}, callback);
			achievement = this.GetAchievement(achId);
			if (achievement != null)
			{
				achievement.IsRevealed = true;
			}
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000C7614 File Offset: 0x000C5814
		public void IncrementAchievement(string achId, int steps, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidClient.IncrementAchievement: ",
				achId,
				", steps ",
				steps
			}));
			this.CallClientApi("increment ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "increment", new object[]
				{
					achId,
					steps
				});
			}, delegate(bool result)
			{
				if (result)
				{
					Achievement achievement = this.GetAchievement(achId);
					if (achievement != null)
					{
						achievement.CurrentSteps += steps;
						if (achievement.CurrentSteps >= achievement.TotalSteps)
						{
							achievement.CurrentSteps = achievement.TotalSteps;
						}
					}
				}
				if (callback != null)
				{
					callback(result);
				}
			});
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000C76A8 File Offset: 0x000C58A8
		public void SetStepsAchievement(string achId, int steps, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidClient.SetStepsAchievement: ",
				achId,
				", steps ",
				steps
			}));
			this.CallClientApi("setSteps ach " + achId, delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Achievements", "setSteps", new object[]
				{
					achId,
					steps
				});
			}, delegate(bool result)
			{
				if (result)
				{
					Achievement achievement = this.GetAchievement(achId);
					if (achievement != null)
					{
						achievement.CurrentSteps = Math.Max(achievement.CurrentSteps, steps);
						if (achievement.CurrentSteps >= achievement.TotalSteps)
						{
							achievement.CurrentSteps = achievement.TotalSteps;
						}
					}
				}
				if (callback != null)
				{
					callback(result);
				}
			});
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000C773C File Offset: 0x000C593C
		public List<Achievement> GetAchievements()
		{
			return this.mAchievementBank.GetAchievements();
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000C774C File Offset: 0x000C594C
		public Achievement GetAchievement(string achId)
		{
			return this.mAchievementBank.GetAchievement(achId);
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x000C775C File Offset: 0x000C595C
		public void ShowAchievementsUI()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.ShowAchievementsUI.");
			this.CallClientApi("show achievements ui", delegate
			{
				using (AndroidJavaObject androidJavaObject = this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Achievements", "getAchievementsIntent", new object[0]))
				{
					using (AndroidJavaObject activity = this.GetActivity())
					{
						GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
						{
							"About to show achievements UI with intent ",
							androidJavaObject,
							", activity ",
							activity
						}));
						if (androidJavaObject != null && activity != null)
						{
							activity.Call("startActivityForResult", new object[]
							{
								androidJavaObject,
								9999
							});
						}
					}
				}
			}, null);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000C778C File Offset: 0x000C598C
		private AndroidJavaObject GetLeaderboardIntent(string lbId)
		{
			return (lbId != null) ? this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Leaderboards", "getLeaderboardIntent", new object[]
			{
				lbId
			}) : this.mGHManager.CallGmsApi<AndroidJavaObject>("games.Games", "Leaderboards", "getAllLeaderboardsIntent", new object[0]);
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000C77E8 File Offset: 0x000C59E8
		public void ShowLeaderboardUI(string lbId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.ShowLeaderboardUI, lb=" + ((lbId != null) ? lbId : "(all)"));
			this.CallClientApi("show LB ui", delegate
			{
				using (AndroidJavaObject leaderboardIntent = this.GetLeaderboardIntent(lbId))
				{
					using (AndroidJavaObject activity = this.GetActivity())
					{
						GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
						{
							"About to show LB UI with intent ",
							leaderboardIntent,
							", activity ",
							activity
						}));
						if (leaderboardIntent != null && activity != null)
						{
							activity.Call("startActivityForResult", new object[]
							{
								leaderboardIntent,
								9999
							});
						}
					}
				}
			}, null);
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000C784C File Offset: 0x000C5A4C
		public void SubmitScore(string lbId, long score, System.Action<bool> callback)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Concat(new object[]
			{
				"AndroidClient.SubmitScore, lb=",
				lbId,
				", score=",
				score
			}));
			this.CallClientApi(string.Concat(new object[]
			{
				"submit score ",
				score,
				", lb ",
				lbId
			}), delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Leaderboards", "submitScore", new object[]
				{
					lbId,
					score
				});
			}, callback);
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000C78F0 File Offset: 0x000C5AF0
		public void LoadState(int slot, OnStateLoadedListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.LoadState, slot=" + slot);
			this.CallClientApi("load state slot=" + slot, delegate
			{
				OnStateResultProxy callbackProxy = new OnStateResultProxy(this, listener);
				this.mGHManager.CallGmsApiWithResult("appstate.AppStateManager", null, "load", callbackProxy, new object[]
				{
					slot
				});
			}, null);
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x000C795C File Offset: 0x000C5B5C
		internal void ResolveState(int slot, string resolvedVersion, byte[] resolvedData, OnStateLoadedListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidClient.ResolveState, slot={0}, ver={1}, data={2}", slot, resolvedVersion, resolvedData));
			this.CallClientApi("resolve state slot=" + slot, delegate
			{
				this.mGHManager.CallGmsApiWithResult("appstate.AppStateManager", null, "resolve", new OnStateResultProxy(this, listener), new object[]
				{
					slot,
					resolvedVersion,
					resolvedData
				});
			}, null);
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x000C79E4 File Offset: 0x000C5BE4
		public void UpdateState(int slot, byte[] data, OnStateLoadedListener listener)
		{
			GooglePlayGames.OurUtils.Logger.d(string.Format("AndroidClient.UpdateState, slot={0}, data={1}", slot, GooglePlayGames.OurUtils.Logger.describe(data)));
			this.CallClientApi("update state, slot=" + slot, delegate
			{
				this.mGHManager.CallGmsApi("appstate.AppStateManager", null, "update", new object[]
				{
					slot,
					data
				});
			}, null);
			listener.OnStateSaved(true, slot);
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x000C7A68 File Offset: 0x000C5C68
		public void SetCloudCacheEncrypter(BufferEncrypter encrypter)
		{
			GooglePlayGames.OurUtils.Logger.d("Ignoring cloud cache encrypter (not used in Android)");
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x000C7A74 File Offset: 0x000C5C74
		public void RegisterInvitationDelegate(InvitationReceivedDelegate deleg)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.RegisterInvitationDelegate");
			if (deleg == null)
			{
				GooglePlayGames.OurUtils.Logger.w("AndroidClient.RegisterInvitationDelegate called w/ null argument.");
				return;
			}
			this.mInvitationDelegate = deleg;
			if (!this.mRegisteredInvitationListener)
			{
				GooglePlayGames.OurUtils.Logger.d("Registering an invitation listener.");
				this.RegisterInvitationListener();
			}
			if (this.mInvitationFromNotification != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Delivering pending invitation from notification now.");
				Invitation inv = this.mInvitationFromNotification;
				this.mInvitationFromNotification = null;
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					if (this.mInvitationDelegate != null)
					{
						this.mInvitationDelegate(inv, true);
					}
				});
			}
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000C7B04 File Offset: 0x000C5D04
		public Invitation GetInvitationFromNotification()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.GetInvitationFromNotification");
			GooglePlayGames.OurUtils.Logger.d("Returning invitation: " + ((this.mInvitationFromNotification != null) ? this.mInvitationFromNotification.ToString() : "(null)"));
			return this.mInvitationFromNotification;
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000C7B50 File Offset: 0x000C5D50
		public bool HasInvitationFromNotification()
		{
			bool flag = this.mInvitationFromNotification != null;
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.HasInvitationFromNotification, returning " + flag);
			return flag;
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000C7B80 File Offset: 0x000C5D80
		private void RegisterInvitationListener()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.RegisterInvitationListener");
			this.CallClientApi("register invitation listener", delegate
			{
				this.mGHManager.CallGmsApi("games.Games", "Invitations", "registerInvitationListener", new object[]
				{
					new AndroidClient.OnInvitationReceivedProxy(this)
				});
			}, null);
			this.mRegisteredInvitationListener = true;
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x000C7BAC File Offset: 0x000C5DAC
		public IRealTimeMultiplayerClient GetRtmpClient()
		{
			return this.mRtmpClient;
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000C7BB4 File Offset: 0x000C5DB4
		public ITurnBasedMultiplayerClient GetTbmpClient()
		{
			return this.mTbmpClient;
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002F65 RID: 12133 RVA: 0x000C7BBC File Offset: 0x000C5DBC
		internal GameHelperManager GHManager
		{
			get
			{
				return this.mGHManager;
			}
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000C7BC4 File Offset: 0x000C5DC4
		internal void ClearInvitationIfFromNotification(string invitationId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.ClearInvitationIfFromNotification: " + invitationId);
			if (this.mInvitationFromNotification != null && this.mInvitationFromNotification.InvitationId.Equals(invitationId))
			{
				GooglePlayGames.OurUtils.Logger.d("Clearing invitation from notification: " + invitationId);
				this.mInvitationFromNotification = null;
			}
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000C7C1C File Offset: 0x000C5E1C
		private void CheckForConnectionExtras()
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient: CheckInvitationFromNotification.");
			GooglePlayGames.OurUtils.Logger.d("AndroidClient: looking for invitation in our GameHelper.");
			Invitation invFromNotif = null;
			AndroidJavaObject invitation = this.mGHManager.GetInvitation();
			AndroidJavaObject turnBasedMatch = this.mGHManager.GetTurnBasedMatch();
			this.mGHManager.ClearInvitationAndTurnBasedMatch();
			if (invitation != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Found invitation in GameHelper. Converting.");
				invFromNotif = this.ConvertInvitation(invitation);
				GooglePlayGames.OurUtils.Logger.d("Found invitation in our GameHelper: " + invFromNotif);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("No invitation in our GameHelper. Trying SignInHelperManager.");
				AndroidJavaClass @class = JavaUtil.GetClass("com.google.example.games.pluginsupport.SignInHelperManager");
				using (AndroidJavaObject androidJavaObject = @class.CallStatic<AndroidJavaObject>("getInstance", new object[0]))
				{
					if (androidJavaObject.Call<bool>("hasInvitation", new object[0]))
					{
						invFromNotif = this.ConvertInvitation(androidJavaObject.Call<AndroidJavaObject>("getInvitation", new object[0]));
						GooglePlayGames.OurUtils.Logger.d("Found invitation in SignInHelperManager: " + invFromNotif);
						androidJavaObject.Call("forgetInvitation", new object[0]);
					}
					else
					{
						GooglePlayGames.OurUtils.Logger.d("No invitation in SignInHelperManager either.");
					}
				}
			}
			TurnBasedMatch turnBasedMatch2 = null;
			if (turnBasedMatch != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Found match in GameHelper. Converting.");
				turnBasedMatch2 = JavaUtil.ConvertMatch(this.mUserId, turnBasedMatch);
				GooglePlayGames.OurUtils.Logger.d("Match from GameHelper: " + turnBasedMatch2);
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.d("No match in our GameHelper. Trying SignInHelperManager.");
				AndroidJavaClass class2 = JavaUtil.GetClass("com.google.example.games.pluginsupport.SignInHelperManager");
				using (AndroidJavaObject androidJavaObject2 = class2.CallStatic<AndroidJavaObject>("getInstance", new object[0]))
				{
					if (androidJavaObject2.Call<bool>("hasTurnBasedMatch", new object[0]))
					{
						turnBasedMatch2 = JavaUtil.ConvertMatch(this.mUserId, androidJavaObject2.Call<AndroidJavaObject>("getTurnBasedMatch", new object[0]));
						GooglePlayGames.OurUtils.Logger.d("Found match in SignInHelperManager: " + turnBasedMatch2);
						androidJavaObject2.Call("forgetTurnBasedMatch", new object[0]);
					}
					else
					{
						GooglePlayGames.OurUtils.Logger.d("No match in SignInHelperManager either.");
					}
				}
			}
			if (invFromNotif != null)
			{
				if (this.mInvitationDelegate != null)
				{
					GooglePlayGames.OurUtils.Logger.d("Invoking invitation received delegate to deal with invitation  from notification.");
					PlayGamesHelperObject.RunOnGameThread(delegate
					{
						if (this.mInvitationDelegate != null)
						{
							this.mInvitationDelegate(invFromNotif, true);
						}
					});
				}
				else
				{
					GooglePlayGames.OurUtils.Logger.d("No delegate to handle invitation from notification; queueing.");
					this.mInvitationFromNotification = invFromNotif;
				}
			}
			if (turnBasedMatch2 != null)
			{
				this.mTbmpClient.HandleMatchFromNotification(turnBasedMatch2);
			}
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000C7EC8 File Offset: 0x000C60C8
		private Invitation ConvertInvitation(AndroidJavaObject invObj)
		{
			GooglePlayGames.OurUtils.Logger.d("Converting Android invitation to our Invitation object.");
			string invId = invObj.Call<string>("getInvitationId", new object[0]);
			int num = invObj.Call<int>("getInvitationType", new object[0]);
			Participant inviter;
			using (AndroidJavaObject androidJavaObject = invObj.Call<AndroidJavaObject>("getInviter", new object[0]))
			{
				inviter = JavaUtil.ConvertParticipant(androidJavaObject);
			}
			int variant = invObj.Call<int>("getVariant", new object[0]);
			int num2 = num;
			Invitation.InvType invType;
			if (num2 != 0)
			{
				if (num2 != 1)
				{
					GooglePlayGames.OurUtils.Logger.e("Unknown invitation type " + num);
					invType = Invitation.InvType.Unknown;
				}
				else
				{
					invType = Invitation.InvType.TurnBased;
				}
			}
			else
			{
				invType = Invitation.InvType.RealTime;
			}
			Invitation invitation = new Invitation(invType, invId, inviter, variant);
			GooglePlayGames.OurUtils.Logger.d("Converted invitation: " + invitation.ToString());
			return invitation;
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x000C7FC8 File Offset: 0x000C61C8
		private void OnInvitationReceived(AndroidJavaObject invitationObj)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnInvitationReceived. Converting invitation...");
			Invitation inv = this.ConvertInvitation(invitationObj);
			GooglePlayGames.OurUtils.Logger.d("Invitation: " + inv.ToString());
			if (this.mInvitationDelegate != null)
			{
				GooglePlayGames.OurUtils.Logger.d("Delivering invitation to invitation received delegate.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					if (this.mInvitationDelegate != null)
					{
						this.mInvitationDelegate(inv, false);
					}
				});
			}
			else
			{
				GooglePlayGames.OurUtils.Logger.w("AndroidClient.OnInvitationReceived discarding invitation because  delegate is null.");
			}
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x000C8048 File Offset: 0x000C6248
		private void OnInvitationRemoved(string invitationId)
		{
			GooglePlayGames.OurUtils.Logger.d("AndroidClient.OnInvitationRemoved: " + invitationId);
			this.ClearInvitationIfFromNotification(invitationId);
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000C8064 File Offset: 0x000C6264
		public string PlayerId
		{
			get
			{
				return this.mUserId;
			}
		}

		// Token: 0x04001E14 RID: 7700
		private const int RC_UNUSED = 9999;

		// Token: 0x04001E15 RID: 7701
		private static AndroidClient.PlayServicesAvailableStatus playServicesAvailable;

		// Token: 0x04001E16 RID: 7702
		private GameHelperManager mGHManager;

		// Token: 0x04001E17 RID: 7703
		private AndroidClient.AuthState mAuthState;

		// Token: 0x04001E18 RID: 7704
		private bool mSilentAuth;

		// Token: 0x04001E19 RID: 7705
		private string mUserId;

		// Token: 0x04001E1A RID: 7706
		private string mUserDisplayName;

		// Token: 0x04001E1B RID: 7707
		private System.Action<bool> mAuthCallback;

		// Token: 0x04001E1C RID: 7708
		private AchievementBank mAchievementBank = new AchievementBank();

		// Token: 0x04001E1D RID: 7709
		private List<System.Action> mActionsPendingSignIn = new List<System.Action>();

		// Token: 0x04001E1E RID: 7710
		private bool mSignOutInProgress;

		// Token: 0x04001E1F RID: 7711
		private AndroidRtmpClient mRtmpClient;

		// Token: 0x04001E20 RID: 7712
		private AndroidTbmpClient mTbmpClient;

		// Token: 0x04001E21 RID: 7713
		private InvitationReceivedDelegate mInvitationDelegate;

		// Token: 0x04001E22 RID: 7714
		private bool mRegisteredInvitationListener;

		// Token: 0x04001E23 RID: 7715
		private Invitation mInvitationFromNotification;

		// Token: 0x020006AD RID: 1709
		private enum PlayServicesAvailableStatus
		{
			// Token: 0x04001E25 RID: 7717
			UNCHECKED,
			// Token: 0x04001E26 RID: 7718
			AVAILABLE,
			// Token: 0x04001E27 RID: 7719
			NOTAVAILABLE
		}

		// Token: 0x020006AE RID: 1710
		private enum AuthState
		{
			// Token: 0x04001E29 RID: 7721
			NoAuth,
			// Token: 0x04001E2A RID: 7722
			AuthPending,
			// Token: 0x04001E2B RID: 7723
			InProgress,
			// Token: 0x04001E2C RID: 7724
			LoadingAchs,
			// Token: 0x04001E2D RID: 7725
			Done
		}

		// Token: 0x020006AF RID: 1711
		private class OnAchievementsLoadedResultProxy : AndroidJavaProxy
		{
			// Token: 0x06002F70 RID: 12144 RVA: 0x000C8214 File Offset: 0x000C6414
			internal OnAchievementsLoadedResultProxy(AndroidClient c) : base("com.google.android.gms.common.api.ResultCallback")
			{
				this.mOwner = c;
			}

			// Token: 0x06002F71 RID: 12145 RVA: 0x000C8228 File Offset: 0x000C6428
			public void onResult(AndroidJavaObject result)
			{
				GooglePlayGames.OurUtils.Logger.d("OnAchievementsLoadedResultProxy invoked");
				GooglePlayGames.OurUtils.Logger.d("    result=" + result);
				int statusCode = JavaUtil.GetStatusCode(result);
				AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getAchievements", new object[0]);
				this.mOwner.OnAchievementsLoaded(statusCode, androidJavaObject);
				if (androidJavaObject != null)
				{
					androidJavaObject.Dispose();
				}
			}

			// Token: 0x04001E2E RID: 7726
			private AndroidClient mOwner;
		}

		// Token: 0x020006B0 RID: 1712
		private class OnInvitationReceivedProxy : AndroidJavaProxy
		{
			// Token: 0x06002F72 RID: 12146 RVA: 0x000C8284 File Offset: 0x000C6484
			internal OnInvitationReceivedProxy(AndroidClient owner) : base("com.google.android.gms.games.multiplayer.OnInvitationReceivedListener")
			{
				this.mOwner = owner;
			}

			// Token: 0x06002F73 RID: 12147 RVA: 0x000C8298 File Offset: 0x000C6498
			public void onInvitationReceived(AndroidJavaObject invitationObj)
			{
				GooglePlayGames.OurUtils.Logger.d("OnInvitationReceivedProxy.onInvitationReceived");
				this.mOwner.OnInvitationReceived(invitationObj);
			}

			// Token: 0x06002F74 RID: 12148 RVA: 0x000C82B0 File Offset: 0x000C64B0
			public void onInvitationRemoved(string invitationId)
			{
				GooglePlayGames.OurUtils.Logger.d("OnInvitationReceivedProxy.onInvitationRemoved");
				this.mOwner.OnInvitationRemoved(invitationId);
			}

			// Token: 0x04001E2F RID: 7727
			private AndroidClient mOwner;
		}
	}
}
