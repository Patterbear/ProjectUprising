using System;
using System.Collections.Generic;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x020006BB RID: 1723
	internal class GameHelperManager
	{
		// Token: 0x06002FDE RID: 12254 RVA: 0x000CA878 File Offset: 0x000C8A78
		internal GameHelperManager(AndroidClient client)
		{
			this.mAndroidClient = client;
			GooglePlayGames.OurUtils.Logger.d("Setting up GameHelperManager.");
			GooglePlayGames.OurUtils.Logger.d("GHM creating GameHelper.");
			int num = -1;
			GooglePlayGames.OurUtils.Logger.d("GHM calling GameHelper constructor with flags=" + num);
			this.mGameHelper = new AndroidJavaObject("com.google.example.games.basegameutils.GameHelper", new object[]
			{
				this.mAndroidClient.GetActivity(),
				num
			});
			if (this.mGameHelper == null)
			{
				throw new Exception("Failed to create GameHelper.");
			}
			GooglePlayGames.OurUtils.Logger.d("GHM setting up GameHelper.");
			this.mGameHelper.Call("enableDebugLog", new object[]
			{
				GooglePlayGames.OurUtils.Logger.DebugLogEnabled
			});
			GameHelperManager.GameHelperListener gameHelperListener = new GameHelperManager.GameHelperListener(this, 1000);
			GooglePlayGames.OurUtils.Logger.d("GHM Setting GameHelper options.");
			this.mGameHelper.Call("setMaxAutoSignInAttempts", new object[]
			{
				0
			});
			AndroidJavaClass gmsClass = JavaUtil.GetGmsClass("games.Games$GamesOptions");
			AndroidJavaObject androidJavaObject = gmsClass.CallStatic<AndroidJavaObject>("builder", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("setSdkVariant", new object[]
			{
				37143
			});
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("build", new object[0]);
			this.mGameHelper.Call("setGamesApiOptions", new object[]
			{
				androidJavaObject3
			});
			androidJavaObject3.Dispose();
			androidJavaObject2.Dispose();
			androidJavaObject.Dispose();
			GooglePlayGames.OurUtils.Logger.d("GHM calling GameHelper.setup");
			this.mGameHelper.Call("setup", new object[]
			{
				gameHelperListener
			});
			GooglePlayGames.OurUtils.Logger.d("GHM: GameHelper setup done.");
			GooglePlayGames.OurUtils.Logger.d("GHM Setting up lifecycle.");
			PlayGamesHelperObject.SetPauseCallback(delegate(bool paused)
			{
				if (paused)
				{
					this.OnPause();
				}
				else
				{
					this.OnResume();
				}
			});
			GooglePlayGames.OurUtils.Logger.d("GHM calling GameHelper.onStart to try initial auth.");
			this.mGameHelper.Call("onStart", new object[]
			{
				this.mAndroidClient.GetActivity()
			});
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x000CAA6C File Offset: 0x000C8C6C
		internal GameHelperManager.ConnectionState State
		{
			get
			{
				if (this.mGameHelper.Call<bool>("isSignedIn", new object[0]))
				{
					return GameHelperManager.ConnectionState.Connected;
				}
				if (this.mGameHelper.Call<bool>("isConnecting", new object[0]))
				{
					return GameHelperManager.ConnectionState.Connecting;
				}
				return GameHelperManager.ConnectionState.Disconnected;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x000CAAAC File Offset: 0x000C8CAC
		internal bool Connecting
		{
			get
			{
				return this.mGameHelper.Call<bool>("isConnecting", new object[0]);
			}
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000CAAC4 File Offset: 0x000C8CC4
		private void OnResume()
		{
			this.mPaused = false;
			GooglePlayGames.OurUtils.Logger.d("GHM got OnResume, relaying to GameHelper");
			this.mGameHelper.Call("onStart", new object[]
			{
				this.mAndroidClient.GetActivity()
			});
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x000CAB08 File Offset: 0x000C8D08
		private void OnPause()
		{
			GooglePlayGames.OurUtils.Logger.d("GHM got OnPause, relaying to GameHelper");
			this.mPaused = true;
			foreach (GameHelperManager.OnStopDelegate onStopDelegate in this.mOnStopDelegates)
			{
				onStopDelegate();
			}
			this.mGameHelper.Call("onStop", new object[0]);
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x000CAB94 File Offset: 0x000C8D94
		private void OnSignInFailed(int origin)
		{
			GooglePlayGames.OurUtils.Logger.d("GHM got onSignInFailed, origin " + origin + ", notifying AndroidClient.");
			if (origin == 1001)
			{
				GooglePlayGames.OurUtils.Logger.d("GHM got onSignInFailed from Sign In Helper. Showing error message.");
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.example.games.pluginsupport.SignInHelperManager"))
				{
					androidJavaClass.CallStatic("showErrorDialog", new object[]
					{
						this.mAndroidClient.GetActivity()
					});
				}
				GooglePlayGames.OurUtils.Logger.d("Error message shown.");
			}
			this.mAndroidClient.OnSignInFailed();
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000CAC40 File Offset: 0x000C8E40
		private void OnSignInSucceeded(int origin)
		{
			GooglePlayGames.OurUtils.Logger.d("GHM got onSignInSucceeded, origin " + origin + ", notifying AndroidClient.");
			if (origin == 1000)
			{
				this.mAndroidClient.OnSignInSucceeded();
			}
			else if (origin == 1001)
			{
				GooglePlayGames.OurUtils.Logger.d("GHM got helper's OnSignInSucceeded.");
			}
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000CAC98 File Offset: 0x000C8E98
		internal void BeginUserInitiatedSignIn()
		{
			GooglePlayGames.OurUtils.Logger.d("GHM Starting user-initiated sign in.");
			GooglePlayGames.OurUtils.Logger.d("Forcing GameHelper's connect-on-start flag to true.");
			this.mGameHelper.Call("setConnectOnStart", new object[]
			{
				true
			});
			GooglePlayGames.OurUtils.Logger.d("GHM launching sign-in Activity via SignInHelperManager.launchSignIn");
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.example.games.pluginsupport.SignInHelperManager");
			androidJavaClass.CallStatic("launchSignIn", new object[]
			{
				this.mAndroidClient.GetActivity(),
				new GameHelperManager.GameHelperListener(this, 1001),
				GooglePlayGames.OurUtils.Logger.DebugLogEnabled
			});
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000CAD28 File Offset: 0x000C8F28
		public AndroidJavaObject GetApiClient()
		{
			return this.mGameHelper.Call<AndroidJavaObject>("getApiClient", new object[0]);
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000CAD40 File Offset: 0x000C8F40
		public AndroidJavaObject GetInvitation()
		{
			bool flag = this.mGameHelper.Call<bool>("hasInvitation", new object[0]);
			if (flag)
			{
				return this.mGameHelper.Call<AndroidJavaObject>("getInvitation", new object[0]);
			}
			return null;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000CAD84 File Offset: 0x000C8F84
		public AndroidJavaObject GetTurnBasedMatch()
		{
			bool flag = this.mGameHelper.Call<bool>("hasTurnBasedMatch", new object[0]);
			if (flag)
			{
				return this.mGameHelper.Call<AndroidJavaObject>("getTurnBasedMatch", new object[0]);
			}
			return null;
		}

		// Token: 0x06002FE9 RID: 12265 RVA: 0x000CADC8 File Offset: 0x000C8FC8
		public void ClearInvitationAndTurnBasedMatch()
		{
			GooglePlayGames.OurUtils.Logger.d("GHM clearing invitation and turn-based match on GameHelper.");
			this.mGameHelper.Call("clearInvitation", new object[0]);
			this.mGameHelper.Call("clearTurnBasedMatch", new object[0]);
		}

		// Token: 0x06002FEA RID: 12266 RVA: 0x000CAE0C File Offset: 0x000C900C
		public bool IsConnected()
		{
			return this.mGameHelper.Call<bool>("isSignedIn", new object[0]);
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x000CAE24 File Offset: 0x000C9024
		public bool Paused
		{
			get
			{
				return this.mPaused;
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x000CAE2C File Offset: 0x000C902C
		public void SignOut()
		{
			GooglePlayGames.OurUtils.Logger.d("GHM SignOut");
			this.mGameHelper.Call("signOut", new object[0]);
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x000CAE5C File Offset: 0x000C905C
		public void AddOnStopDelegate(GameHelperManager.OnStopDelegate del)
		{
			this.mOnStopDelegates.Add(del);
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x000CAE6C File Offset: 0x000C906C
		private object[] makeGmsCallArgs(object[] args)
		{
			object[] array = new object[args.Length + 1];
			array[0] = this.GetApiClient();
			for (int i = 1; i < array.Length; i++)
			{
				array[i] = args[i - 1];
			}
			return array;
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x000CAEAC File Offset: 0x000C90AC
		public ReturnType CallGmsApi<ReturnType>(string className, string fieldName, string methodName, params object[] args)
		{
			object[] args2 = this.makeGmsCallArgs(args);
			if (fieldName != null)
			{
				return JavaUtil.GetGmsField(className, fieldName).Call<ReturnType>(methodName, args2);
			}
			return JavaUtil.GetGmsClass(className).CallStatic<ReturnType>(methodName, args2);
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x000CAEE4 File Offset: 0x000C90E4
		public void CallGmsApi(string className, string fieldName, string methodName, params object[] args)
		{
			object[] args2 = this.makeGmsCallArgs(args);
			if (fieldName != null)
			{
				JavaUtil.GetGmsField(className, fieldName).Call(methodName, args2);
			}
			else
			{
				JavaUtil.GetGmsClass(className).CallStatic(methodName, args2);
			}
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x000CAF20 File Offset: 0x000C9120
		public void CallGmsApiWithResult(string className, string fieldName, string methodName, AndroidJavaProxy callbackProxy, params object[] args)
		{
			using (AndroidJavaObject androidJavaObject = this.CallGmsApi<AndroidJavaObject>(className, fieldName, methodName, args))
			{
				androidJavaObject.Call("setResultCallback", new object[]
				{
					callbackProxy
				});
			}
		}

		// Token: 0x04001E52 RID: 7762
		private const string SignInHelperManagerClass = "com.google.example.games.pluginsupport.SignInHelperManager";

		// Token: 0x04001E53 RID: 7763
		private const string BaseGameUtilsPkg = "com.google.example.games.basegameutils";

		// Token: 0x04001E54 RID: 7764
		private const string GameHelperClass = "com.google.example.games.basegameutils.GameHelper";

		// Token: 0x04001E55 RID: 7765
		private const string GameHelperListenerClass = "com.google.example.games.basegameutils.GameHelper$GameHelperListener";

		// Token: 0x04001E56 RID: 7766
		private const int ORIGIN_MAIN_ACTIVITY = 1000;

		// Token: 0x04001E57 RID: 7767
		private const int ORIGIN_SIGN_IN_HELPER_ACTIVITY = 1001;

		// Token: 0x04001E58 RID: 7768
		private AndroidJavaObject mGameHelper;

		// Token: 0x04001E59 RID: 7769
		private AndroidClient mAndroidClient;

		// Token: 0x04001E5A RID: 7770
		private bool mPaused;

		// Token: 0x04001E5B RID: 7771
		private List<GameHelperManager.OnStopDelegate> mOnStopDelegates = new List<GameHelperManager.OnStopDelegate>();

		// Token: 0x020006BC RID: 1724
		internal enum ConnectionState
		{
			// Token: 0x04001E5D RID: 7773
			Disconnected,
			// Token: 0x04001E5E RID: 7774
			Connecting,
			// Token: 0x04001E5F RID: 7775
			Connected
		}

		// Token: 0x020006BD RID: 1725
		private class GameHelperListener : AndroidJavaProxy
		{
			// Token: 0x06002FF3 RID: 12275 RVA: 0x000CAF9C File Offset: 0x000C919C
			internal GameHelperListener(GameHelperManager mgr, int origin) : base("com.google.example.games.basegameutils.GameHelper$GameHelperListener")
			{
				this.mContainer = mgr;
				this.mOrigin = origin;
			}

			// Token: 0x06002FF4 RID: 12276 RVA: 0x000CAFB8 File Offset: 0x000C91B8
			private void onSignInFailed()
			{
				GooglePlayGames.OurUtils.Logger.d("GHM/GameHelperListener got onSignInFailed, origin " + this.mOrigin + ", notifying GHM.");
				this.mContainer.OnSignInFailed(this.mOrigin);
			}

			// Token: 0x06002FF5 RID: 12277 RVA: 0x000CAFF8 File Offset: 0x000C91F8
			private void onSignInSucceeded()
			{
				GooglePlayGames.OurUtils.Logger.d("GHM/GameHelperListener got onSignInSucceeded, origin " + this.mOrigin + ", notifying GHM.");
				this.mContainer.OnSignInSucceeded(this.mOrigin);
			}

			// Token: 0x04001E60 RID: 7776
			private GameHelperManager mContainer;

			// Token: 0x04001E61 RID: 7777
			private int mOrigin;
		}

		// Token: 0x02000946 RID: 2374
		// (Invoke) Token: 0x06003CE9 RID: 15593
		public delegate void OnStopDelegate();
	}
}
